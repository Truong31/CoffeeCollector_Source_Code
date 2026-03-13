using UnityEngine;

public enum ColorType
{
    Red,
    Green,
    Yellow,
    Blue,
    Black,
    White,
    Orange,
    Purple,
    Brown,
    BlueGlow,
    Cyan,
    DarkGreen,
    Grey,
    OrangeGlow,
    Pink
}

[System.Serializable]
public class ColorWait
{
    public ColorType colorType;

    public ColorWait clone()
    {
        return new ColorWait { colorType = this.colorType };
    }

}
