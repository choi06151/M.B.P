using UnityEngine;

public class cshMainPad : MonoBehaviour
{
    private cshPunchPad punchPad;
    public Transform hand;
    public bool isAttachedTohand = true;
    public bool isAttachedToPunchPad = false;
    private Vector3 offset; // Offset between the mainpad and punchpad
    public cshLeftController cshleftcontroller;
    void Start()
    {
        // Find the punchPad in the scene
        punchPad = FindObjectOfType<cshPunchPad>();
        

        if (punchPad == null)
        {
            Debug.LogError("cshPunchPad가 씬에 존재하지 않습니다.");
        }
    }

    void Update()
    {
        

        // If attached, update the position and rotation to follow the punchPad
        if (isAttachedToPunchPad && punchPad != null&& gameObject != null)
        {
            FollowPunchPad();
        }
        if (isAttachedTohand && punchPad != null&&gameObject!=null)
        {
            Followhand();
        }
    }
    public void selectmusicset()//vr용세팅
    {
        isAttachedTohand = false;
        isAttachedToPunchPad = false;
    }
    public void startmusicset()
    {
        cshleftcontroller.ispistonoffmode = false;

    }
    public void AttachWall()//mr용 세팅
    {
        
        if (punchPad != null)
        {
            // PunchPad의 현재 위치를 기준으로 MainPad 위치 설정
            Vector3 forwardOffset = punchPad.transform.forward * -0.06f; // Z축 기준으로 10만큼 앞쪽
            transform.position = punchPad.transform.position + forwardOffset;

            // Offset 계산
            offset = transform.position - punchPad.transform.position;

            // 회전 정렬
            transform.rotation = punchPad.transform.rotation;

            // 연결 상태 활성화
            isAttachedTohand = false;
            isAttachedToPunchPad = true;
            cshleftcontroller.ispistonoffmode = false;

            Debug.Log("MainPad가 PunchPad에 부착되었습니다.");
        }
        else
        {
            Debug.LogError("PunchPad가 설정되지 않았습니다.");
        }
    }

    public void FollowPunchPad()
    {
        
        transform.position = punchPad.transform.position + offset;
        transform.rotation = punchPad.transform.rotation;
    }

    public void Followhand()
    {

        Vector3 offset = new Vector3(0f, 0.2f, 0f); // X축 +1, Y축 변화 없음, Z축 -2
        transform.position = hand.transform.position +offset;
        Vector3 additionalRotation = new Vector3(0f, 300f, 0f);
        transform.rotation = hand.transform.rotation * Quaternion.Euler(additionalRotation);
    }

    public void DetachWall()
    {

        // Detach from the punchPad
        isAttachedToPunchPad = false;
        Debug.Log("MainPad가 PunchPad로부터 분리되었습니다.");
    }
}
