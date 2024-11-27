using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshPadGrab : MonoBehaviour
{
    private Rigidbody rb;
    private OVRGrabbable grabbable;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<OVRGrabbable>();
    }

    void Update()
    {
        if (grabbable.isGrabbed)
        {
            // 손에 잡힌 상태에서는 Rigidbody를 손의 움직임에 따라 이동
            rb.isKinematic = false;

            // Grabber의 위치에 따라 이동
            Transform grabbingHand = grabbable.grabbedBy.transform;
            transform.position = grabbingHand.position;
        }
        else
        {
            // 손에서 놓이면 Rigidbody를 Kinematic으로 설정
            rb.isKinematic = true;
        }
    }
}
