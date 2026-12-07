using UnityEngine;
using UnityEngine.InputSystem;

public class LookRotationTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform target;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.lKey.isPressed)
        {
            //각도
            //회전
            //적용?
            Vector3 dir = target.position - transform.position;
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = look;
        }
    }
}
