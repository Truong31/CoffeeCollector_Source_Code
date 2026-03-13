using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInitiation : MonoBehaviour
{
    // [SerializeField] GameObject conveyorPrefab;
    // [SerializeField] GameObject coffeeCupPrefab;
    [SerializeField] GameObject levelTransitionPrefab;

    void Start()
    {
        // ObjectPooling.Instance.CreatePool("Conveyor", conveyorPrefab, 1, null);
        // ObjectPooling.Instance.CreatePool("CoffeeCup", coffeeCupPrefab, 1, null);
        ObjectPooling.Instance.CreatePool("LevelTransition", levelTransitionPrefab, 1, null);
    }
}
