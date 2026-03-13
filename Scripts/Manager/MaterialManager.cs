using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class MaterialManager : MonoBehaviour
{
    public static MaterialManager Instance;
    [SerializeField] private MaterialData[] coffeeCupMaterials;
    [SerializeField] private MaterialData[] boxNormalMaterial;
    [SerializeField] private MaterialData[] boxLTXMaterial;

    void Awake()
    {
        Instance = this;
    }

#if UNITY_EDITOR
    [Button]
    public void Migrate()
    {
        MigrateColorType(coffeeCupMaterials);
        MigrateColorType(boxNormalMaterial);
        MigrateColorType(boxLTXMaterial);
    }

    private void MigrateColorType(MaterialData[] data)
    {
        foreach (var item in data)
        {
            if (item != null)
            {
                SwapColorType(item);
            }
        }
    }

    //Chuyen doi tu Material sang ColorType
    private void SwapColorType(MaterialData data)
    {
        if (data.mat != null)
        {
            string matName = data.mat.name.ToLower();
            switch (matName)
            {
                case "black":
                    data.colorType = ColorType.Black;
                    break;
                case "blue":
                    data.colorType = ColorType.Blue;
                    break;
                case "brown":
                    data.colorType = ColorType.Brown;
                    break;
                case "green":
                    data.colorType = ColorType.Green;
                    break;
                case "orange":
                    data.colorType = ColorType.Orange;
                    break;
                case "pink":
                    data.colorType = ColorType.Pink;
                    break;
                case "purple":
                    data.colorType = ColorType.Purple;
                    break;
                case "red":
                    data.colorType = ColorType.Red;
                    break;
                case "white":
                    data.colorType = ColorType.White;
                    break;
                case "yellow":
                    data.colorType = ColorType.Yellow;
                    break;
                case "blue_glow":
                    data.colorType = ColorType.BlueGlow;
                    break;
                case "cyan":
                    data.colorType = ColorType.Cyan;
                    break;
                case "dark_green":
                    data.colorType = ColorType.DarkGreen;
                    break;
                case "gray":
                    data.colorType = ColorType.Grey;
                    break;
                default:
                    Debug.LogWarning("No matching color type for material: " + matName);
                    break;
            }
        }
    }
#endif

    public Material GetMaterialCoffeeCup(ColorType color)
    {
        foreach (var item in coffeeCupMaterials)
        {
            if (item.colorType == color)
            {
                return item.mat;
            }
        }
        return null;
    }

    public Material GetMaterialBox(ColorType color, bool isLTX)
    {
        return isLTX ? GetMaterialBoxLTX(color) : GetMaterialBoxNormal(color);
    }

    public Material GetMaterialBoxNormal(ColorType color)
    {
        foreach (var item in boxNormalMaterial)
        {
            if (item.colorType == color)
            {
                return item.mat;
            }
        }
        return null;
    }

    public Material GetMaterialBoxLTX(ColorType color)
    {
        foreach (var item in boxLTXMaterial)
        {
            if (item.colorType == color)
            {
                return item.mat;
            }
        }
        return null;
    }
}

[System.Serializable]
public class MaterialData
{
    public Material mat;
    public ColorType colorType;
}