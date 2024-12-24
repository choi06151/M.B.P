using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshLeftPunchCheck : MonoBehaviour
{
    public cshLeftController boxingController; // BoxingController 연결
    public cshScoreManager scoreManager;
    public cshPunchPad punchpad;
    public cshComboText combotext;
    public Transform hiteffect;
    public AudioSource sharedAudioSource; // 기존 AudioSource를 연결
    public AudioClip punchSound;
    private void OnTriggerEnter(Collider other)
    {
       

        if (other.gameObject.tag == "PUNCHPAD" && boxingController.isFistActive)
        {
            cshPunchButton punchButton = other.gameObject.GetComponent<cshPunchButton>();

            if (punchButton != null)
            {
                // isOut 변수가 true인지 확인
                if (punchButton.isOut)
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
                        sharedAudioSource.time = 0.6f;       // 0.1초 부분부터 재생
                        sharedAudioSource.Play();
                    }
                    else
                    {
                        Debug.LogWarning("AudioSource 또는 AudioClip이 설정되지 않았습니다!");
                    }
                    // OnButtonIn 함수 호출
                    punchButton.OnButtonIn();
                    Debug.Log("OnButtonIn 함수가 호출되었습니다!");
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
}
