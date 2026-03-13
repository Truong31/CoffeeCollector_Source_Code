using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LevelBuilder : MonoBehaviour
{
    public static LevelBuilder Instance { get; private set; }
    private AsyncOperationHandle<GameObject> currentLevelHandle;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void LoadCurrentLevel()
    {
        LevelData levelData = GameManager.Instance.GetCurrentLevelData();
        if(levelData == null)
        {
            return;
        }
        PlayerPrefs.SetString("LevelName", levelData.levelName);
        LoadLevel(levelData.levelPrefab, this.transform);
    }


    void LoadLevel(AssetReferenceGameObject levelRef, Transform parent)
    {
        UnLoadLevel();
        currentLevelHandle = levelRef.InstantiateAsync(parent);
        currentLevelHandle.Completed += OnLevelLoaded;
    }

    void OnLevelLoaded(AsyncOperationHandle<GameObject> obj)
    {
        if (obj.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Load level Successfully");
        }
        else
        {
            Debug.LogError("Failed to load level.");
        }
    }

    public void UnLoadLevel()
    {
        if (currentLevelHandle.IsValid())
        {
            Addressables.Release(currentLevelHandle);
        }
    }

}
