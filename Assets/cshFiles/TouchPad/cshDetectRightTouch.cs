using UnityEngine;

public class cshDetectRightTouch : MonoBehaviour
{
    public Transform handTransform;  // 손의 Transform
    public float detectionRadius = 0.1f; // 손의 충돌 감지 반경

    // 메인 Canvas 아래에 있는 하위 Canvas들
    public GameObject[] subCanvases;

    void Start()
    {
        ActivateCanvas(0); 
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
                ActivateCanvas(3); // 두 번째 하위 Canvas 활성화
                break;

            case "UI2_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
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
                ActivateCanvas(0); // 세 번째 하위 Canvas 활성화
                break;
            case "UI3_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
                ActivateCanvas(0); // 세 번째 하위 Canvas 활성화
                break;
            case "UI3_Pad1_Setting":
                Debug.Log("Button3 Action Triggered!");
       
                break;
            case "UI3_Pad3_SelectMusic":
                Debug.Log("Button3 Action Triggered!");
                ActivateCanvas(2);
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
}
