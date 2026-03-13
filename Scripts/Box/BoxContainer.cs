using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using UnityEngine;

public class BoxContainer : MonoBehaviour
{
    [Header("----------------------ADD BOX----------------------")]
    [SerializeField] private Box[] boxPrefabs;

    [PropertySpace(20)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_1", 0.3f)]
    [Button("Box2x2", ButtonSizes.Large)]
    private void AddBox2x2() => AddBox(BoxType.Box2x2);

    [PropertySpace(20)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_1", 0.3f)]
    [Button("Box4x4", ButtonSizes.Large)]
    private void AddBox4x4() => AddBox(BoxType.Box4x4);

    [PropertySpace(20)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_1", 0.3f)]
    [Button("Box4x2", ButtonSizes.Large)]
    private void AddBox4x2() => AddBox(BoxType.Box4x2);

    [PropertySpace(10)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_2", 0.3f)]
    [Button("Box6x2", ButtonSizes.Large)]
    private void AddBox6x2() => AddBox(BoxType.Box6x2);

    [PropertySpace(10)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_2", 0.3f)]
    [Button("BoxT", ButtonSizes.Large)]
    private void AddBoxT() => AddBox(BoxType.BoxT);

    [PropertySpace(10)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_2", 0.3f)]
    [Button("BoxL", ButtonSizes.Large)]
    private void AddBoxL() => AddBox(BoxType.BoxL);

    [PropertySpace(10)]
    [PropertyOrder(10)]
    [HorizontalGroup("BoxRow_3", 0.3f)]
    [Button("BoxX", ButtonSizes.Large)]
    private void AddBoxX() => AddBox(BoxType.BoxX);

#if UNITY_EDITOR
    private Box AddBox(BoxType boxType)
    {
        foreach (var prefab in boxPrefabs)
        {
            if (prefab.boxType == boxType)
            {
                Box newBox = Instantiate(prefab);
                newBox.transform.SetParent(transform);
                newBox.transform.localPosition = new Vector3(-3, 0, 0);
                return newBox;
            }
        }
        return null;
    }
#endif
}
