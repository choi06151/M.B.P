using System.Collections;
using Oculus.Interaction;
using System.Collections.Generic;
using UnityEngine;

public class cshConstraintPad : MonoBehaviour
{
    // 초기 Position과 Rotation 값 저장
    private Vector3 fixedPosition;
    private Vector3 fixedRotation;
    public bool bGrabbable=false;
    void Start()
    {
        // 오브젝트의 Y 위치와 초기 회전값 고정
        fixedPosition = transform.position;
        fixedRotation = transform.eulerAngles;
    }
    
    void LateUpdate()
    {

        if (!bGrabbable)
        {
            transform.position = fixedPosition;
        }
        // 모든 회전을 고정
        transform.eulerAngles = fixedRotation;
    }
    
}
