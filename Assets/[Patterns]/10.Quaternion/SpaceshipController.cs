using UnityEngine;

public class SpaceshipController : MonoBehaviour
{
    public float rotSpeed = 60f;  // 도/초

    void Update()
    {
        // 입력받기
        float roll = Input.GetAxis("Horizontal") * rotSpeed * Time.deltaTime;   // Z축
        float pitch = Input.GetAxis("Vertical") * rotSpeed * Time.deltaTime;    // X축
        float yaw = Input.GetKey(KeyCode.Q) ? -rotSpeed * Time.deltaTime : 0f;  // Y축
        if (Input.GetKey(KeyCode.E)) yaw = rotSpeed * Time.deltaTime;

        // 각 축 회전을 개별 쿼터니언으로 표현
        Quaternion rollQuat = Quaternion.AngleAxis(roll, Vector3.forward);
        Quaternion pitchQuat = Quaternion.AngleAxis(pitch, Vector3.right);
        Quaternion yawQuat = Quaternion.AngleAxis(yaw, Vector3.up);

        // 합성: roll → pitch → yaw 순서로 회전 적용 (오른쪽부터)
        // (또는 원하는 순서로 변경 가능)
        Quaternion deltaRotation = yawQuat * pitchQuat * rollQuat;

        // 우주선 회전에 합성 회전 적용
        transform.rotation *= deltaRotation;
    }
}