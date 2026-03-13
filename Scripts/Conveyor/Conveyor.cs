using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Conveyor : ColorSelectable
{
    [SerializeField] private CoffeeCup coffeePrefab;
    [SerializeField] private Tray tray;
    public List<CoffeeCup> coffeeCupsInConveyor = new List<CoffeeCup>();

    // Tránh chạy code trong OnValidate khi chuyển đổi Play <-> Stop
#if UNITY_EDITOR
    private static bool isChangingPlayMode;

    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            isChangingPlayMode =
                state == PlayModeStateChange.ExitingEditMode ||
                state == PlayModeStateChange.ExitingPlayMode;
        };
    }
#endif

    void Awake()
    {
        GetCofffeeCup();
    }

    protected override void OnValidate()
    {
#if UNITY_EDITOR
        if (isChangingPlayMode) return;
#endif

        base.OnValidate();
        SetUpInEditorMode();
    }

    protected override void AddColor(ColorType color)
    {
        base.AddColor(color);
        if (selectedColors.Count > tray.slots.Length) return;
    }

    void SetUpInEditorMode()
    {
        if (Application.isPlaying) return;
        if (tray == null || tray.slots == null) return;
        if (selectedColors == null) selectedColors = new System.Collections.Generic.List<ColorWait>();

        MaterialManager materialManager = FindObjectOfType<MaterialManager>();

        for (int i = 0; i < tray.slots.Length; i++)
        {
            var slot = tray.slots[i];

            if (i < selectedColors.Count)
            {
                // Tạo coffee nếu chưa có
                if (slot.Coffee == null && coffeePrefab != null)
                {
#if UNITY_EDITOR
                    ObjectPooling objectPool = FindObjectOfType<ObjectPooling>();
                    //CoffeeCup newCup = objectPool.Spawn("CoffeeCup", slot.transform).GetComponent<CoffeeCup>();
                    CoffeeCup newCup = Instantiate(coffeePrefab);
                    newCup.transform.parent = slot.transform;
                    newCup.transform.localPosition = Vector3.zero;
                    newCup.transform.localRotation = Quaternion.identity;
                    slot.Coffee = newCup;
                    slot.isOccupied = true;
#endif
                }

                // Áp dụng màu
                if (slot.Coffee != null && materialManager != null)
                {
                    var mat = materialManager.GetMaterialCoffeeCup(selectedColors[i].colorType);
                    slot.Coffee.ChangeColor(mat);
                    slot.Coffee.colorType = selectedColors[i].colorType;
                }
            }
            else
            {
                // Xóa coffee nếu vượt quá số màu
                if (slot.Coffee != null)
                {
#if UNITY_EDITOR
                    UnityEngine.Object.DestroyImmediate(slot.Coffee.gameObject);
#else
                    Destroy(slot.Coffee.gameObject);
#endif
                    slot.Coffee = null;
                    slot.isOccupied = false;
                }
            }
        }
    }

    private void GetCofffeeCup()
    {
        coffeeCupsInConveyor.Clear();
        foreach (var slots in tray.slots)
        {
            if (slots.Coffee != null)
            {
                coffeeCupsInConveyor.Add(slots.Coffee);
            }
        }
    }

    public void UpdateConveyor(CoffeeCup cup)
    {
        coffeeCupsInConveyor.Remove(cup);
        selectedColors.RemoveAt(0);
        CoffeeCup coffeeCup = tray.slots[0].GetComponentInChildren<CoffeeCup>();
        if (coffeeCup == null)
        {
            tray.slots[0].isOccupied = false;
            tray.slots[0].Coffee = null;
        }
        
        for(int i = 0; i < coffeeCupsInConveyor.Count; i++)
        {
            var slot = tray.slots[i];
            slot.Coffee = coffeeCupsInConveyor[i];
            slot.isOccupied = true;
            coffeeCupsInConveyor[i].transform.SetParent(slot.transform);
            coffeeCupsInConveyor[i].transform.localPosition = Vector3.zero;
            coffeeCupsInConveyor[i].transform.localRotation = Quaternion.identity;
        }
        
    }

}
