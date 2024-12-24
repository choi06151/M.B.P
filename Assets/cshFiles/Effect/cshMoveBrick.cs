using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshMoveBrick : MonoBehaviour
{
    public Transform[] Bricks;
    public float speed = 0.00000000001f; // 이동 속도
    public float height = 0.0000000001f; // 이동 높이

    private float[] timers; // 각 브릭의 타이머
    private bool[] movingUps; // 각 브릭의 이동 방향
    private float duration = 0.2f; // 위아래 이동 지속 시간

    void Start()
    {
        // 각 브릭별 타이머와 방향 초기화
        timers = new float[Bricks.Length];
        movingUps = new bool[Bricks.Length];

        for (int i = 0; i < Bricks.Length; i++)
        {
            timers[i] = Random.Range(0f, duration); // 랜덤한 시작 타이머 설정
            movingUps[i] = Random.value > 0.5f; // 랜덤한 초기 방향 설정
        }
    }

    void Update()
    {
        for (int i = 0; i < Bricks.Length; i++)
        {
            if (Bricks[i] != null) // 브릭이 존재하는지 확인
            {
                timers[i] += Time.deltaTime;

                if (timers[i] >= duration)
                {
                    // 방향 전환 및 타이머 초기화
                    movingUps[i] = !movingUps[i];
                    timers[i] = 0f;
                }

                float yOffset = (movingUps[i] ? height : -height) * (Time.deltaTime / duration);
                Vector3 originalPosition = Bricks[i].position;
                Bricks[i].position = new Vector3(originalPosition.x, originalPosition.y + yOffset, originalPosition.z); // 새 위치 설정
            }
        }
    }
}

