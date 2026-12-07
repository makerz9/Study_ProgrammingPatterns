using UnityEngine;
using UnityEngine.InputSystem;

public class QuaternionTest : MonoBehaviour
{
    public float rotSpeed = 90f;


    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.rKey.isPressed)
        {
            Quaternion step = Quaternion.AngleAxis(rotSpeed * Time.deltaTime, Vector3.up);//축이랑 곱하는게 의미없어서 rotSpeed * Time.deltaTime
            transform.rotation = transform.rotation * step;
        }

        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Quaternion step = Quaternion.AngleAxis(45f, Vector3.right);
            transform.rotation = transform.rotation * step;
        }

        if(Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Quaternion step = Quaternion.AngleAxis(45f, Vector3.forward);
            transform.rotation = step;
        }

        if(Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            transform.rotation = Quaternion.identity;
        }


        
    }
}
