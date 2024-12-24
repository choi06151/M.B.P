using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshcamerashake : MonoBehaviour
{
    public Transform cameraTransform; // 흔들릴 카메라의 Transform
    public float shakeDuration = 0.02f; // 흔들림 지속 시간
    public float shakeMagnitude = 0.005f; // 흔들림 강도

    private Vector3 originalPosition; // 카메라의 원래 위치

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform; // 기본으로 메인 카메라 설정
        }

        originalPosition = cameraTransform.localPosition;
    }

    public void TriggerShake()
    {
        StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            // 랜덤 위치를 계산
            float offsetX = Random.Range(-1f, 1f) * shakeMagnitude;
            float offsetY = Random.Range(-1f, 1f) * shakeMagnitude;

            cameraTransform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0);

            elapsed += Time.deltaTime;
            yield return null; // 다음 프레임까지 대기
        }

        // 원래 위치로 복귀
        cameraTransform.localPosition = originalPosition;
    }
}
