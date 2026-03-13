using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMeshRen : MonoBehaviour
{
    [SerializeField] private new Renderer renderer;

    void OnValidate()
    {
        if (renderer == null)
        {
            renderer = GetComponent<Renderer>();
        }
    }

    public void ChangeMaterial(Material newMat)
    {
        renderer.material = newMat;
    }

}
