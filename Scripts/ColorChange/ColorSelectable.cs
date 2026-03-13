using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public abstract class ColorSelectable : MonoBehaviour
{
    [PropertyOrder(100)]
    [Title("Color Selected")]
    [ListDrawerSettings(ShowIndexLabels = true,NumberOfItemsPerPage = 10,HideAddButton = true)]
    [SerializeField] protected List<ColorWait> selectedColors = new List<ColorWait>();

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(1, 0, 0)]
    [Button("")]
    protected void AddRed() => AddColor(ColorType.Red);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(0, 1, 0)]
    [Button("")]
    protected void AddGreen() => AddColor(ColorType.Green);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(1, 1, 0)]
    [Button("")]
    protected void AddYellow() => AddColor(ColorType.Yellow);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(0, 0, 1)]
    [Button("")]
    protected void AddBlue() => AddColor(ColorType.Blue);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(0, 0, 0)]
    [Button("")]
    protected void AddBlack() => AddColor(ColorType.Black);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_1", 0.15f), GUIColor(1, 1, 1)]
    [Button("")]
    protected void AddWhite() => AddColor(ColorType.White);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(1f, 0.5f, 0f)]
    [Button("")]
    protected void AddOrange() => AddColor(ColorType.Orange);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(0.5f, 0f, 0.5f)]
    [Button("")]
    protected void AddPurple() => AddColor(ColorType.Purple);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(0.54f, 0.27f, 0.13f)]
    [Button("")]
    protected void AddBrown() => AddColor(ColorType.Brown);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(0.2f, 0.8f, 1f)]
    [Button("")]
    protected void AddBlueGlow() => AddColor(ColorType.BlueGlow);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(0f, 0.8f, 0.6f)]
    [Button("")]
    protected void AddCyan() => AddColor(ColorType.Cyan);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_2", 0.15f), GUIColor(0f, 0.4f, 0f)]
    [Button("")]
    protected void AddDarkGreen() => AddColor(ColorType.DarkGreen);

    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_3", 0.15f), GUIColor(0.5f, 0.5f, 0.5f)]
    [Button("")]
    protected void AddGrey() => AddColor(ColorType.Grey);
    
    [PropertySpace(10)]
    [PropertyOrder(99)]
    [HorizontalGroup("ColorRow_3", 0.15f), GUIColor(1f, 0.4f, 0.8f)]
    [Button("")]
    protected void AddPink() => AddColor(ColorType.Pink);

    protected virtual void AddColor(ColorType color)
    {
        ColorWait colorWait = new ColorWait();
        colorWait.colorType = color;
        selectedColors.Add(colorWait);

        OnValidate();
    }
    protected virtual void OnValidate()
    {
        
    }

    [PropertySpace(10)]
    [PropertyOrder(90)]
    [Button(Name = "", Icon = SdfIconType.ArrowLeftRight, ButtonHeight = 20)]
    [BoxGroup("Flip & Rotate Controls")]
    [HorizontalGroup("Flip & Rotate Controls/Row")]
    private void FlipX()
    {
        transform.localScale = new Vector3(transform.localScale.x * -1, 1, transform.localScale.z);
        OnValidate();
    }
    [PropertySpace(10)]
    [PropertyOrder(90)]
    [Button(Name = "", Icon = SdfIconType.ArrowDownUp, ButtonHeight = 20)]
    [BoxGroup("Flip & Rotate Controls")]
    [HorizontalGroup("Flip & Rotate Controls/Row")]
    private void FlipZ()
    {
        transform.localScale = new Vector3(transform.localScale.x, 1, transform.localScale.z * -1);
        OnValidate();
    }
    [PropertySpace(10)]
    [PropertyOrder(90)]
    [Button(Name = "",Icon = SdfIconType.ArrowClockwise, ButtonHeight = 20)]
    [BoxGroup("Flip & Rotate Controls")]
    [HorizontalGroup("Flip & Rotate Controls/Row")]
    private void Rotate()
    {
        transform.localRotation = Quaternion.Euler(new Vector3(0, transform.localEulerAngles.y + 90, 0));
        OnValidate();
    }
}
