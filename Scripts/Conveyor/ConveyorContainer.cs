using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class ConveyorContainer : MonoBehaviour
{
    [SerializeField] GameObject conveyorPrefab;
    [Button]
    void NewConveyor()
    {
#if UNITY_EDITOR
        Conveyor newConveyor = Instantiate(conveyorPrefab).GetComponent<Conveyor>();
        newConveyor.transform.parent = transform;
        newConveyor.transform.localPosition = Vector3.zero;
        newConveyor.transform.localRotation = Quaternion.identity;
#endif
    }
}
