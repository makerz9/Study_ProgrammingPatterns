using System;

public static class GameEvents
{
    // 명단 (받는 쪽이 여기에 자기 메서드를 등록함)
    public static event Action EnemyDied; //적 캐릭터 죽을때의 이벤트 선언
    public static event Action<float> EnemyExp; //적 캐릭터 죽을때의 이벤트 선언

    // 명단 실행 (보내는 쪽이 이걸 호출함)
    public static void RaiseEnemyDied() //적 개체가 죽으면 RaiseEnemyDied 라고 외칠거임
    {
        if(EnemyDied != null) //굳이 넣은게 없는 이벤트 예외처리 혹시몰라서때문인가?
        {
            EnemyDied.Invoke();
        }
    }

    public static void GetsEnemyEXP(float exps) //함수 단계에서 선언한다음
    {
        if(EnemyExp != null) 
        {
            EnemyExp.Invoke(exps);//인보크 부분에서 주는건가?
        }
    }

}
