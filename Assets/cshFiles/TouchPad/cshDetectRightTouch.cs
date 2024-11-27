using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Input;
public class cshDetectRightTouch : MonoBehaviour
{
    private cshConstraintPad constraintpad;// 제한 패드 제어할 객체
    private OVRPassthroughLayer passthroughLayer; // Passthrough Layer를 제어할 객체
    private cshPunchPad punchPad;


    public Transform handTransform;  // 손의 Transform
    public float detectionRadius = 0.1f; // 손의 충돌 감지 반경

    // 메인 Canvas 아래에 있는 하위 Canvas들
    public GameObject[] subCanvases;
    
    void Start()
    {
        passthroughLayer = FindObjectOfType<OVRPassthroughLayer>();
        constraintpad = FindObjectOfType<cshConstraintPad>();
        punchPad = FindObjectOfType<cshPunchPad>();
        if (passthroughLayer == null)
        {
            Debug.LogError("OVRPassthroughLayer가 씬에 존재하지 않습니다. Passthrough 기능을 사용할 수 없습니다.");
        }
        passthroughLayer.hidden = true;
        ActivateCanvas(0);
        punchPad.OnWaitMode();
        
    }
    void Update()
    {
        DetectButtonTouch();
    }

    void DetectButtonTouch()
    {
        // 손 위치 기준으로 충돌 감지
        Collider[] hitColliders = Physics.OverlapSphere(handTransform.position, detectionRadius);

        foreach (Collider collider in hitColliders)
        {
            if (collider.CompareTag("UIPAD")) // UIButton 태그가 있는 오브젝트만 처리
            {
                Debug.Log($"Touched: {collider.name}");
                HandleButtonAction(collider.gameObject);
                break; // 첫 번째 버튼만 처리
            }
        }
    }

    void HandleButtonAction(GameObject button)
    {
        // 버튼 이름에 따라 다른 행동 수행
        switch (button.name)
        {
            case "UI1_Pad1_VR":
                Debug.Log("Button1 Action Triggered!");
                
                ActivateCanvas(1); // 첫 번째 하위 Canvas 활성화
                break;

            case "Ui1_Pad2_MR":
                Debug.Log("Button2 Action Triggered!");
                TogglePassthrough(true);
                punchPad.OnSetLocationMode();
                
                constraintpad.bGrabbable = true;
                ActivateCanvas(2); // 두 번째 하위 Canvas 활성화

                break;

            case "UI2_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
                TogglePassthrough(false);
                constraintpad.bGrabbable = false;
                ActivateCanvas(0); // 세 번째 하위 Canvas 활성화
                break;
            case "UI2_Pad1_Music":
                Debug.Log("Button3 Action Triggered!");
                
                break;
            case "UI2_Pad3_Leftidx":
                Debug.Log("Button3 Action Triggered!");
                
                break;
            case "UI2_Pad4_Rightidx":
                Debug.Log("Button3 Action Triggered!");
           
                break;
            case "UI2_Pad5_Start":
                Debug.Log("Button3 Action Triggered!");
                punchPad.OnGameMode();
                ActivateCanvas(0); // 세 번째 하위 Canvas 활성화
                break;
            case "UI3_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
                punchPad.OnWaitMode();
                ActivateCanvas(0); // 세 번째 하위 Canvas 활성화
                break;
            case "UI3_Pad1_Setting":
                Debug.Log("Button3 Action Triggered!");
       
                break;
            case "UI3_Pad3_SelectMusic":
                Debug.Log("Button3 Action Triggered!");
                punchPad.OnWaitMode();
                ActivateCanvas(1);
                break;
            default:
                Debug.Log("Unhandled Button Touched!");
                break;
        }
    }

    void ActivateCanvas(int index)
    {
        // 모든 하위 Canvas 비활성화
        for (int i = 0; i < subCanvases.Length; i++)
        {
            subCanvases[i].SetActive(false);
        }

        // 특정 Canvas 활성화
        if (index >= 0 && index < subCanvases.Length)
        {
            subCanvases[index].SetActive(true);
            Debug.Log($"Activated Canvas {index}");
        }
    }


    public void TogglePassthrough(bool bModeOn)
    {
        if (passthroughLayer != null)
        {
            if (bModeOn)
            {
                // Passthrough 활성화
                passthroughLayer.hidden = false;
                Debug.Log("Passthrough가 활성화되었습니다.");
            }
            else
            {
                // Passthrough 비활성화
                passthroughLayer.hidden = true;
                Debug.Log("Passthrough가 비활성화되었습니다.");
            }


        }
       
    }

}
