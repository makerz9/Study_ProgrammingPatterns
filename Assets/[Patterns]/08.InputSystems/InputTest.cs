using UnityEngine;
using UnityEngine.InputSystem;


public class InputTest : MonoBehaviour
{
    InputAction jumpAction; //시스템이 아니라 액션에 담는거같은데
    InputAction skill1Action; //시스템이 아니라 액션에 담는거같은데

    private void Awake()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");
        skill1Action = InputSystem.actions.FindAction("skill1");
    }

    private void Update()
    {
        if(jumpAction.WasPressedThisFrame())
        {
            Debug.Log("점푸!");
        }
        if(skill1Action.WasPressedThisFrame())
        {
            Debug.Log("찌르깃!");
        }
    }


}
