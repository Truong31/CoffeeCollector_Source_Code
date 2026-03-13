using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoffeeCup : MonoBehaviour
{
    public ColorType colorType;
    [SerializeField] private ChangeMeshRen[] coffeeMesh;

    public void ChangeColor(Material newMat)
    {
        foreach (var mesh in coffeeMesh)
        {
            mesh.ChangeMaterial(newMat);
        }
    }
}
