using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.Input;

public class cshDetectRightTouch : MonoBehaviour
{
    private cshConstraintPad constraintpad;
    private OVRPassthroughLayer passthroughLayer;
    private cshPunchPad punchPad;
    private cshPad1 imagepad;
    private cshhover hover;
    private cshMainPad mainpad;
    public int imagecount = 0;
    public Transform background;
    public Transform handTransform;  // 손의 Transform
    public float detectionRadius = 0.1f; // 손의 충돌 감지 반경
    private GameObject effectMesh;
    public GameObject[] subCanvases;

    private bool isTouch = false; // 손의 충돌 상태
    private GameObject lastTouchedButton = null; // 마지막으로 터치한 버튼

    void Start()
    {
        mainpad = FindObjectOfType<cshMainPad>();
        hover = FindObjectOfType<cshhover>();
        passthroughLayer = FindObjectOfType<OVRPassthroughLayer>();
        imagepad = FindObjectOfType<cshPad1>();
        constraintpad = FindObjectOfType<cshConstraintPad>();
        punchPad = FindObjectOfType<cshPunchPad>();

        if (passthroughLayer == null)
        {
            Debug.LogError("OVRPassthroughLayer가 씬에 존재하지 않습니다. Passthrough 기능을 사용할 수 없습니다.");
        }

        effectMesh = GameObject.Find("[BuildingBlock] Effect Mesh");
        TogglePassthrough(false); // Passthrough와 Effect Mesh를 꺼둠
      
        ActivateCanvas(0);
        punchPad.OnWaitMode();
    }

    void Update()
    {
        if (punchPad.isMusicStarted == false)
        {
            DetectButtonTouch();
        }
    }

    void DetectButtonTouch()
    {
        Collider[] hitColliders = Physics.OverlapSphere(handTransform.position, detectionRadius);

        bool touchDetected = false;
        GameObject currentTouchedButton = null;

        foreach (Collider collider in hitColliders)
        {
            if (collider.CompareTag("UIPAD"))
            {
                touchDetected = true;
                
                currentTouchedButton = collider.gameObject;
                break;
            }
        }

        if (touchDetected && !isTouch)
        {
            // 손이 새로 충돌되었을 때 상태만 업데이트
          
            isTouch = true;
            lastTouchedButton = currentTouchedButton;
            switch (lastTouchedButton.name)
            {
                case "UI1_Pad1_VR"://start표시를 눌렀다면 
                    {
                        hover.VR_hoverimage();
                        break;
                    }
                case "Ui1_Pad2_MR":
                    {
                        hover.MR_hoverimage();
                        break;
                    }
                case "UI2_Pad5_Start"://start표시를 눌렀다면 
                    {
                        hover.start_hoverimage();
                        break;
                    }
                case "UI3_Pad3_SelectMusic":
                    {
                        hover.select_hoverimage();
                        break;
                    }
            }
            Debug.Log($"Touched: {currentTouchedButton.name}");
        }
        else if (!touchDetected && isTouch)
        {
            switch (lastTouchedButton.name)
            {
                case "UI1_Pad1_VR"://start표시를 눌렀다면 
                    {
                        hover.VR_normalimage();
                        break;
                    }
                case "Ui1_Pad2_MR":
                    {
                        hover.MR_normalimage();
                        break;
                    }
                case "UI2_Pad5_Start"://start표시를 눌렀다면 
                    {
                        hover.start_normalimage();
                        break;
                    }
                case "UI3_Pad3_SelectMusic":
                    {
                        hover.select_normalimage();
                        break;
                    }
            }
            //호버삭제
            // 손이 충돌 영역에서 나갈 때 HandleButtonAction 호출
            isTouch = false;
            if (lastTouchedButton != null)
            {
                HandleButtonAction(lastTouchedButton);
                lastTouchedButton = null; // 마지막 터치 초기화
            }
        }
    }

    void HandleButtonAction(GameObject button)
    {
        switch (button.name)
        {
            case "UI1_Pad1_VR":
                Debug.Log("Button1 Action Triggered!");
                mainpad.selectmusicset();
                ActivateCanvas(1);
                break;

            case "Ui1_Pad2_MR":
                Debug.Log("Button2 Action Triggered!");
                
                TogglePassthrough(true);
               
                constraintpad.bGrabbable = true;
                ActivateCanvas(2);
                AttachMainPadToWall();
                break;

            case "UI2_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
                TogglePassthrough(false);
                constraintpad.bGrabbable = false;
                ActivateCanvas(0);
                break;

            case "UI2_Pad1_Music":
                Debug.Log("Button3 Action Triggered!");
                break;

            case "UI2_Pad3_Leftidx":
                Debug.Log("Button3 Action Triggered!");
                if (imagecount > 0)
                {
                    imagecount--;
                    imagepad.SetCount(imagecount);
                }
                break;

            case "UI2_Pad4_Rightidx":
                Debug.Log("Button3 Action Triggered!");
                if (imagecount < 3)
                {
                    imagecount++;
                    imagepad.SetCount(imagecount);
                }
                else
                {
                    Debug.Log("PadSizeOver!");
                }
                break;

            case "UI2_Pad5_Start":
                Debug.Log("Button3 Action Triggered!");
                mainpad.startmusicset();
                punchPad.OnGameMode(imagecount);
                ActivateCanvas(5);
                break;

            case "UI3_Pad2_Exit":
                Debug.Log("Button3 Action Triggered!");
                
                ActivateCanvas(0);
                break;

            case "UI3_Pad1_Setting":
                Debug.Log("Button3 Action Triggered!");
                break;

            case "UI3_Pad3_SelectMusic":
                Debug.Log("Button3 Action Triggered!");
               
                constraintpad.bGrabbable = false;
                ActivateCanvas(1);
                break;

            default:
                Debug.Log("Unhandled Button Touched!");
                break;
        }
    }

    public void ActivateCanvas(int index)
    {
        for (int i = 0; i < subCanvases.Length; i++)
        {
            if (i != 4)
            {
                subCanvases[i].SetActive(false);
            }
            if (index == 3 && i == 4)
            {
                subCanvases[i].SetActive(true);
            }
            if (index == 5 && i == 4)
            {
                subCanvases[i].SetActive(false);
            }
        }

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
                passthroughLayer.hidden = false;
                Debug.Log("Passthrough가 활성화되었습니다.");
                background.gameObject.SetActive(false);

                if (effectMesh != null)
                {
                    effectMesh.SetActive(true); // Effect Mesh 활성화
                    Debug.Log("Effect Mesh가 활성화되었습니다.");
                }
            }
            else
            {
                passthroughLayer.hidden = true;
                Debug.Log("Passthrough가 비활성화되었습니다.");
                background.gameObject.SetActive(true);

                if (effectMesh != null)
                {
                    effectMesh.SetActive(false); // Effect Mesh 비활성화
                    Debug.Log("Effect Mesh가 비활성화되었습니다.");
                }
            }
        }
    }



    public void AttachMainPadToWall()
    {
        mainpad.AttachWall();
    }
}
