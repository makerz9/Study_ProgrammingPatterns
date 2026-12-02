using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float currentHP = 100;
    [SerializeField] float giveExp = 10;

    private float CurrentHP
    {
        get
        {
            return (currentHP);
        }

        set
        {
            currentHP = value;

            Debug.Log($"지금피: {currentHP}");
            if(currentHP > 0)
            {
                return;
            }
            else
            {
                Die();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
     if(Input.GetKeyDown(KeyCode.Q))
        {
            TakeDamage(20);
        }
        

    }

    private void TakeDamage(float amount)
    {
        CurrentHP -= amount;
    }

    public void Die()
    {
        //!@#이벤트에 매게변수도 넣을수있나?
        GameEvents.RaiseEnemyDied(); //죽을때 중앙 장치에게 외침
        GameEvents.GetsEnemyEXP(giveExp); //죽을때 중앙 장치에게 외침
        Debug.Log($"사망!!");
        gameObject.SetActive(false);
    }
}
