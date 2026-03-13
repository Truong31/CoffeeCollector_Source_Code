using UnityEngine;

public class StatUIAnim : MonoBehaviour
{
    [SerializeField] protected GameObject parent;
    protected RectTransform[] childObjects;
    protected Vector2[] startPos;

    void Awake()
    {
        GetInitialPos();
    }

    void GetInitialPos()
    {
        int length = parent.transform.childCount;
        childObjects = new RectTransform[length];
        startPos = new Vector2[length];

        for(int i = 0; i < length; i++)
        {
            childObjects[i] = parent.transform.GetChild(i).GetComponent<RectTransform>();
            startPos[i] = childObjects[i].anchoredPosition;
        }
        parent.SetActive(false);
    }
    
    protected void Reset()
    {
        for(int i = 0; i < childObjects.Length; i++)
        {
            childObjects[i].anchoredPosition = startPos[i];
        }
        parent.SetActive(false);
    }

    protected virtual void PlayAnimation()
    {
        parent.SetActive(true);
    }
}
