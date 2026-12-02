using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] int killCount=0;
    [SerializeField] float totalExp=0;

    private void OnEnable()
    {
        GameEvents.EnemyDied += AddKill;//게임이벤트의 에너미 다이 이벤트에 함수등록
        GameEvents.EnemyExp += AddExp;
    }
    private void OnDisable()
    {
        GameEvents.EnemyDied -= AddKill;
        GameEvents.EnemyExp -= AddExp;
    }

    public void AddKill()
    {
        killCount++;
        Debug.Log("킬 수: " + killCount);
    }

    public void AddExp(float exps)           // float 받음
    {
        totalExp += exps;
        Debug.Log("경험치: " + totalExp);
    }
}
