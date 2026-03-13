using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DynamicCanvasScaler : MonoBehaviour
{
    private float targetWidth = 1080f;
    private float targetHeight = 1920f;
    private CanvasScaler canvasScaler;

    void Start()
    {
        canvasScaler = GetComponent<CanvasScaler>();
        targetHeight = canvasScaler.referenceResolution.y;
        targetWidth = canvasScaler.referenceResolution.x;
        ChangeMatchValue();
    }

    private void ChangeMatchValue()
    {
        float targetRatio = targetHeight / targetWidth;
        float currentRatio = Screen.height / Screen.width;

        if(currentRatio >= targetRatio)
            canvasScaler.matchWidthOrHeight = 0;
        else
            canvasScaler.matchWidthOrHeight = 1;
    }
}
