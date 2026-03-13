using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "LevelData", menuName = "CoffeeCollector")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public AssetReferenceGameObject levelPrefab;
}
