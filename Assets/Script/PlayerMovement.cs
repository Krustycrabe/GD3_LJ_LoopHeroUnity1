using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour

{
    public int DiceResult;
    private Vector3 PlayerPos;
    private Vector3 NextPosition;
    private int LoopNumber;
    private int CurrIndex = 0;
    [SerializeField] private float LerpTime = 0.5f;
    private float t;
    [SerializeField] public Transform[] TilePos;

    private void Start()
    {
        GetComponent<DiceLogic>();
    }
    void OnEnable()
    {
        DiceLogic.OnDiceLaunched += CallMovingSequence;
    }

    void CallMovingSequence(int Result)
    {
        LoopNumber = Result;
        StartCoroutine(MovingSequence(LoopNumber));
    }

    IEnumerator MovingSequence(int LoopNumber)
    {
        for (int i = 0; i < LoopNumber; i++)
        {
            CurrIndex = CurrIndex + 1;
            NextPosition = TilePos[CurrIndex].position;
            yield return StartCoroutine(Moving(NextPosition, LerpTime));
        }
    }

    IEnumerator Moving(Vector3 NextPosition, float LerpTime)
    {
        PlayerPos = transform.position;
        t = 0f;
        while (t < LerpTime)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(PlayerPos, NextPosition, t / LerpTime);
            yield return null;
        }
        transform.position = NextPosition;
    }
}