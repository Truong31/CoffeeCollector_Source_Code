using UnityEngine;

public enum LimitDirect {
    Vertical,
    Horizontal
}

public class LimitDirection : MonoBehaviour
{
    [SerializeField] private GameObject horizontalLimit;
    [SerializeField] private GameObject verticalLimit;
    [SerializeField] private LimitDirect direction;

    void OnValidate()
    {
        TurnOnVisual();
    }

    void TurnOnVisual()
    {
        if (direction == LimitDirect.Horizontal)
        {
            horizontalLimit.SetActive(true);
            verticalLimit.SetActive(false);
        }
        else
        {
            verticalLimit.SetActive(true);
            horizontalLimit.SetActive(false);
        }
    }

    public bool XLimit()
    {
        return direction != LimitDirect.Horizontal;
    }

    public bool ZLimit()
    {
        return direction != LimitDirect.Vertical;
    }
}
