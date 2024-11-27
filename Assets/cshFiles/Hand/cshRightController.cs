using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshRightController : MonoBehaviour
{
    public OVRHand hand; // 손 추적을 위한 OVRHand
    public float fistThreshold = 0.1f; // 주먹 쥐기 판별 기준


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

}
