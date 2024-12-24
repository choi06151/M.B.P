using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshRightPunchCheck : MonoBehaviour
{
    public cshRightController boxingController; // BoxingController 연결
    public cshScoreManager scoreManager;
    public cshComboText combotext;
    public cshPunchPad punchpad;
    public Transform hiteffect;

    public Rigidbody handRigidbody; // 손의 Rigidbody
    private bool isButtonHitted=false; //버튼중첩 눌림방지
    private bool isStopped = false;
    public AudioSource sharedAudioSource; // 기존 AudioSource를 연결
    public AudioClip punchSound;

    private void StopHandForSeconds(float duration)
    {
        if (!isStopped)
        {
            StartCoroutine(StopHandCoroutine(duration));
        }
    }

    private IEnumerator StopHandCoroutine(float duration)
    {
        isStopped = true;

        // 손의 Rigidbody 정지
        if (handRigidbody != null)
        {
            handRigidbody.velocity = Vector3.zero;
            handRigidbody.angularVelocity = Vector3.zero;
            handRigidbody.isKinematic = true; // 물리 효과 일시적으로 비활성화
        }

        yield return new WaitForSeconds(duration);

        // 손의 Rigidbody 재활성화
        if (handRigidbody != null)
        {
            handRigidbody.isKinematic = false;
        }

        isStopped = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        


        // 주먹 쥐기 상태 확인
        if (other.gameObject.tag == "PUNCHPAD" && boxingController.isFistActive)
        {
            cshPunchButton punchButton = other.gameObject.GetComponent<cshPunchButton>();
   
            if (punchButton != null)
            {
                // isOut 변수가 true인지 확인
                if (punchButton.isOut&& !isButtonHitted)
                {

                    Vector3 effectPosition = other.transform.position;
                    Transform effect = Instantiate(hiteffect, effectPosition, Quaternion.identity);

                    // 파괴 타이머 설정 (예: 2초 후 파괴)
                    Destroy(effect.gameObject, 2f);


                    //punchpad.CheckButtonHit();
                    
                    scoreManager.UpdateScore(10);
                    combotext.UpdateCombo(1);
                    if (sharedAudioSource != null && punchSound != null)
                    {
                        sharedAudioSource.PlayOneShot(punchSound);
                        sharedAudioSource.time = 0.03f;       // 0.1초 부분부터 재생
                        sharedAudioSource.Play();
                    }
                    else
                    {
                        Debug.LogWarning("AudioSource 또는 AudioClip이 설정되지 않았습니다!");
                    }
                    // OnButtonIn 함수 호출
                    punchButton.OnButtonIn();
                    isButtonHitted = true;
                    StartCoroutine(ResetButtonHittedAfterDelay(0.5f));
                    Debug.Log("OnButtonIn 함수가 호출되었습니다!");
                    StopHandForSeconds(1f);
                }
                else
                {
                    Debug.Log("isOut 변수가 false입니다.");
                }
            }

            
        }
        else
        {
            
        }

    }
    private IEnumerator ResetButtonHittedAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isButtonHitted = false; // 버튼 활성화
    }
}
