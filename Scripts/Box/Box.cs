using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.EventSystems;

public class Box : ColorSelectable
{
    public BoxType boxType;
    public Tray tray;
    public ColorType colorType { get; private set; }

    [Header("--------------------Components--------------------")]
    [SerializeField] private Material defaultMat;
    [SerializeField] private BoxChild[] boxChild;
    [SerializeField] private ChangeMeshRen[] boxMesh;
    public bool isDragging { get; private set; } = false;

    void Start()
    {
        if (selectedColors.Count > 0)
        {
            colorType = selectedColors[0].colorType;
        }
    }

    protected override void AddColor(ColorType color)
    {
#if UNITY_EDITOR
        if (selectedColors.Count >= 1)
        {
            UnityEditor.EditorUtility.DisplayDialog("Warning", "Box can only have one color!", "OK");
            return;
        }
#endif
        base.AddColor(color);
    }

    protected override void OnValidate()
    {
        base.OnValidate();
        SetUpBoxInEditorMode();
    }

    private void SetUpBoxInEditorMode()
    {
        MaterialManager materialManager = Application.isPlaying ? MaterialManager.Instance : FindObjectOfType<MaterialManager>();
        if (materialManager != null && selectedColors.Count > 0)
        {
            Material newMat = materialManager.GetMaterialBox(selectedColors[0].colorType, isTLBox());
            SetColor(newMat);
        }
        else if (selectedColors.Count == 0)
        {
            SetColor(defaultMat);
        }
    }

    private void SetColor(Material newMat)
    {
        foreach (var mesh in boxMesh)
        {
            mesh.ChangeMaterial(newMat);
        }
    }

    public void StartDragging()
    {
        isDragging = true;
    }
    public void StopDragging()
    {
        isDragging = false;
    }

    public bool AllChildCanMoveInXZ(Vector3 targetPos, out bool canMoveX, out bool canMoveZ)
    {
        bool allCanMoveX = true;
        bool allCanMoveZ = true;

        foreach (var child in boxChild)
        {
            child.CanMoveInXZ(targetPos, transform.position, out bool childCanMoveX, out bool childCanMoveZ);
            allCanMoveX = allCanMoveX && childCanMoveX;
            allCanMoveZ = allCanMoveZ && childCanMoveZ;
        }

        canMoveX = allCanMoveX;
        canMoveZ = allCanMoveZ;

        return canMoveX && canMoveZ;
    }

    public bool isTLBox()
    {
        switch (boxType)
        {
            case BoxType.Box2x2:
            case BoxType.Box4x4:
            case BoxType.Box4x2:
            case BoxType.Box6x2:
                return false;
            case BoxType.BoxT:
            case BoxType.BoxL:
            case BoxType.BoxX:
                return true;
            default:
                return false;
        }
    }

    public void OnComplete()
    {
        SoundManager.Instance.FinishBoxSFX();
        GetComponent<BoxCollider>().enabled = false;
        foreach (var child in boxChild)
        {
            child.GetComponent<BoxCollider>().enabled = false;
        }
        Observer.Notify("OnBoxSolved");

        //Di chuyển Box ra ngoài
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOMoveY(2f, 1f).SetRelative());
        seq.Append(transform.DOMoveX(-0.1f, 0.5f).SetRelative());
        seq.AppendCallback(SoundManager.Instance.BoxMovingSFX);
        seq.Append(transform.DOMoveX(5f, 1.5f).SetRelative());
        seq.OnComplete(() => ObjectPooling.Instance.Despawn(gameObject, "Box"));
    }

}

public enum BoxType
{
    Box2x2,
    Box4x4,
    Box4x2,
    Box6x2,
    BoxT,
    BoxL,
    BoxX
}
