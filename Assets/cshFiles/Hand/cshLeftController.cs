using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshLeftController : MonoBehaviour
{
    public OVRHand hand; // 손 추적을 위한 OVRHand
    public float fistThreshold = 0.02f; // 주먹 쥐기 판별 기준
    public Transform effectPrefab; // 이펙트 프리팹
    public Transform effectSpawnPoint; // 이펙트 생성 위치
    public float fistHoldDuration = 1.5f; // 주먹 상태 유지 시간 (초)
    public bool isFistActive = false; // 현재 주먹 상태
    private Transform activeEffect; // 현재 활성화된 이펙트
    private float fistReleaseTimer = 0f; // 손이 펴진 후 경과 시간
    public bool ispistonoffmode=true;
    public cshMainPad mainpad;
    public cshPunchPad punchpad;
    void Update()
    {
        if (ispistonoffmode == true)
        {
            mainpad.gameObject.SetActive(isFistActive);
        }
        // 현재 주먹 상태
        bool isFistCurrentlyClosed = IsFistClosed();

        if (isFistCurrentlyClosed)
        {
            // 주먹이 쥐어진 상태
            isFistActive = true;
            fistReleaseTimer = 0f; // 손 펴진 시간 초기화
            if (activeEffect == null)
            {
                SpawnEffect(); // 이펙트 생성
            }
        }
        else if (isFistActive)
        {
           
            // 손이 펴진 후 상태 유지 타이머 작동
            fistReleaseTimer += Time.deltaTime;
            if (fistReleaseTimer >= fistHoldDuration)
            {
                // 유지 시간이 초과되면 주먹 상태 해제
                
                isFistActive = false;
                DestroyEffect(); // 이펙트 제거
            }
        }
    }

    public bool IsFistClosed()
    {
        // 주먹 쥐기 상태를 손가락 구부림 정도로 판별
        float indexFinger = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
        float middleFinger = hand.GetFingerPinchStrength(OVRHand.HandFinger.Middle);
        float ringFinger = hand.GetFingerPinchStrength(OVRHand.HandFinger.Ring);

        // 모든 손가락이 일정 수준 이상 구부러졌을 경우 주먹으로 간주
        return (indexFinger > fistThreshold &&
                middleFinger > fistThreshold &&
                ringFinger > fistThreshold);
    }

    private void SpawnEffect()
    {

        if (effectPrefab != null && effectSpawnPoint != null && punchpad.isMusicStarted == true && punchpad.isMusicEnded == false)
        {
            // 기존 이펙트가 있으면 먼저 파괴
            DestroyEffect();

            // 새로운 이펙트 생성
            activeEffect = Instantiate(effectPrefab, effectSpawnPoint.position, effectSpawnPoint.rotation);

            // 이펙트를 스폰 위치의 자식으로 설정
            activeEffect.SetParent(effectSpawnPoint);

            // 크기 조정
            activeEffect.localScale = Vector3.one * 0.07f;

            Debug.Log("Effect spawned and attached to spawn point.");
        }
        else
        {
            Debug.LogWarning("Effect prefab or spawn point is not assigned.");
        }
    }

    private void DestroyEffect()
    {
        if (activeEffect != null)
        {
            Destroy(activeEffect.gameObject); // 이펙트 파괴
            activeEffect = null; // 참조 초기화
            Debug.Log("Effect destroyed.");
        }
    }
}
