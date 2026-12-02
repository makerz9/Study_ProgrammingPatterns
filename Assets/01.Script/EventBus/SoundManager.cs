using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        GameEvents.EnemyDied += PlayDeathSound;
    }

    // Update is called once per frame
    void OnDisable()
    {
        GameEvents.EnemyDied -= PlayDeathSound;
    }

    void PlayDeathSound()               // 안 쓰더라도 형태는 맞춰야 함
    {
        Debug.Log("사망 사운드 재생");
    }
}
