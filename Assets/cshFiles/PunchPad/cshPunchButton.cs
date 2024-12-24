using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshPunchButton : MonoBehaviour
{
    public Transform outeffect;
    public Transform outeffectspawnpoint;
    public Transform button; // 버튼의 Transform
    public Transform caseTransform; // 버튼 케이스의 Transform (옵션)
    public float pressHeight = 4000f; // 버튼이 나오는 높이
    public float pressSpeed = 5000f; // 버튼이 움직이는 속도
    public float initialPressOffset = -1f; // 초기 버튼의 눌림 오프셋 (음수 값으로 설정)

    private Vector3 initialPosition; // 버튼의 초기 위치
    public bool isOut = false; // 버튼이 나와 있는지 확인

    public Material defaultMaterial; // 기본 Material
    public Material pressedMaterial; // 버튼이 나와 있는 상태의 Material
    private Renderer buttonRenderer; // 버튼의 Renderer
    private Transform activeEffect; // 현재 활성화된 이펙트

    void Start()
    {
        // 버튼의 초기 위치 저장
        if (button != null)
        {
            initialPosition = button.localPosition;

            // 버튼을 처음에 들어간 상태로 시작
            button.localPosition = new Vector3(
                initialPosition.x,
                initialPosition.y + initialPressOffset,
                initialPosition.z
            );

            buttonRenderer = button.GetComponent<Renderer>();
        }

        // 기본 Material 설정
        if (buttonRenderer != null && defaultMaterial != null)
        {
            // buttonRenderer.material = defaultMaterial;
        }
    }

    void Update()
    {
        // 버튼의 상태에 따라 위치를 조정
        if (isOut)
        {
            // 버튼이 나오는 상태로 Y축 상승
            button.localPosition = Vector3.Lerp(
                button.localPosition,
                new Vector3(initialPosition.x, initialPosition.y + pressHeight, initialPosition.z),
                Time.deltaTime * pressSpeed
            );
        }
        else
        {
            // 버튼이 들어간 상태로 Y축 하강
            button.localPosition = Vector3.Lerp(
                button.localPosition,
                new Vector3(initialPosition.x, initialPosition.y + initialPressOffset, initialPosition.z),
                Time.deltaTime * pressSpeed
            );
        }
    }

    // 버튼을 밖으로 나오게 하는 함수
    public void OnButtonOut()
    {
        isOut = true;
        makeouteffect();
        // 나왔을 때의 Material 적용
        if (buttonRenderer != null && pressedMaterial != null)
        {
            // buttonRenderer.material = pressedMaterial;
        }
    }

    // 버튼을 안으로 들어가게 하는 함수
    public void OnButtonIn()
    {
        isOut = false;

        // 들어간 상태의 Material로 변경
        if (buttonRenderer != null && defaultMaterial != null)
        {
            // buttonRenderer.material = defaultMaterial;
        }

        // 이펙트 제거
        DestroyActiveEffect();
    }

    void makeouteffect()
    {
        // 기존 이펙트 제거
        DestroyActiveEffect();

        Vector3 effectPosition = outeffectspawnpoint.transform.position;

        // X축 -90도 회전
        Quaternion effectRotation = Quaternion.Euler(0f, 0f, 0f);

        // 새로운 이펙트 생성
        activeEffect = Instantiate(outeffect, effectPosition, effectRotation);
        activeEffect.localScale *= 0.1f;

        // 이펙트의 부모를 현재 버튼으로 설정하여 독립성 유지
        activeEffect.SetParent(this.transform);
    }

    void DestroyActiveEffect()
    {
        if (activeEffect != null)
        {
            Destroy(activeEffect.gameObject); // 기존 이펙트 제거
            activeEffect = null; // 참조 초기화
        }
    }
}
