using UnityEngine;
using System;
using Unity.Mathematics;

public class DiceLogic : MonoBehaviour
{
    public int DiceResult;

    public static event Action<int> OnDiceLaunched;
    public void StartDice()
    {
        DiceResult = UnityEngine.Random.Range(1, 7);
        Debug.Log(DiceResult);
        OnDiceLaunched?.Invoke(DiceResult);
    }
}