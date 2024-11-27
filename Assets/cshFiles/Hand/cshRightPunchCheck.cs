using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshRightPunchCheck : MonoBehaviour
{
    public cshRightController boxingController; // BoxingController 연결

    private void OnTriggerEnter(Collider other)
    {
        


        // 주먹 쥐기 상태 확인
        if (other.gameObject.tag == "PUNCHPAD" && boxingController.IsFistClosed())
        {
            cshPunchButton punchButton = other.gameObject.GetComponent<cshPunchButton>();

            if (punchButton != null)
            {
                // isOut 변수가 true인지 확인
                if (punchButton.isOut)
                {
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
