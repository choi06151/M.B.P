using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class cshComboText : MonoBehaviour
{
    public int maxcombo=0;
    public int Combo = 0;
    private float comboTimer = 0f; // 콤보 활성화 시간
    private float comboDuration = 2f; // 콤보 유지 시간 (초 단위)
    private bool isComboActive = false; // 콤보 활성 상태
    public cshcamerashake wallshake;
    public cshScoreManager scoremanager;
    public cshPunchPad punchpad;
    public TextMeshProUGUI ComboText; // UI Text를 참조
    public AudioSource sharedAudioSource; // 기존 AudioSource를 연결
    public AudioClip punchSound;
    public Transform RightComboEffect;
    public Transform LeftComboEffect;
    public Transform RightComboEffectloc;
    public Transform LeftComboEffectloc;
    private bool iseffecttime = false;
    private Transform righteffect;
    private Transform lefteffect;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isComboActive)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                // 콤보 종료
                iseffecttime = false;
                Destroy(lefteffect.gameObject);
                Destroy(righteffect.gameObject);
               
                isComboActive = false;
                Combo= 0;
                Debug.Log("Combo ended.");
                UpdateComboText();
            }
        }

        if(iseffecttime)
        {
            if(righteffect!=null&&lefteffect!=null)
            {
                UpdateEffectLocation();
            }
        }
    }

    public void UpdateCombo(int points)
    {
        if (!isComboActive)
        {
            // 콤보 활성화 시작
            isComboActive = true;
        }

        // 콤보 갱신
        Combo += points; // 점수 추가
        if(maxcombo<Combo)
            maxcombo=Combo; 

        switch(Combo)
        {
            case 5:
                {
                    wallshake.TriggerShake();
                    scoremanager.UpdateScore(50);
                    punchpad.SpawnComboBonusEffect(1);
                    iseffecttime = true;
                    if (sharedAudioSource != null && punchSound != null)
                    {
                        sharedAudioSource.PlayOneShot(punchSound);
                        sharedAudioSource.time = 0.01f;       // 0.1초 부분부터 재생
                        sharedAudioSource.Play();
                        if (righteffect == null && lefteffect == null)
                            {
                                righteffect = Instantiate(RightComboEffect, RightComboEffectloc.position, RightComboEffectloc.rotation);
                                righteffect.localScale *= 0.1f;
                                lefteffect = Instantiate(LeftComboEffect, LeftComboEffectloc.position, LeftComboEffectloc.rotation);
                                lefteffect.localScale *= 0.1f;
                            }
                        }
                    else
                    {
                        Debug.LogWarning("AudioSource 또는 AudioClip이 설정되지 않았습니다!");
                    }
                    break;
                }
            case 50:
                {
                    wallshake.TriggerShake();
                    scoremanager.UpdateScore(500);
                    punchpad.SpawnComboBonusEffect(3);
                    iseffecttime = true;
                    if (sharedAudioSource != null && punchSound != null)
                    {
                        sharedAudioSource.PlayOneShot(punchSound);
                        sharedAudioSource.time = 0.01f;       // 0.1초 부분부터 재생
                        sharedAudioSource.Play();
                        if (righteffect == null && lefteffect == null)
                        {
                            righteffect = Instantiate(RightComboEffect, RightComboEffectloc.position, RightComboEffectloc.rotation);
                            righteffect.localScale *= 0.1f;
                            lefteffect = Instantiate(LeftComboEffect, LeftComboEffectloc.position, LeftComboEffectloc.rotation);
                            lefteffect.localScale *= 0.1f;
                        }
                    }
                    else
                    {
                        Debug.LogWarning("AudioSource 또는 AudioClip이 설정되지 않았습니다!");
                    }
                    break;
                }
            case 25:
                {
                    wallshake.TriggerShake();
                    scoremanager.UpdateScore(100);
                    punchpad.SpawnComboBonusEffect(2);
                    iseffecttime = true;
                    if (sharedAudioSource != null && punchSound != null)
                    {
                        sharedAudioSource.PlayOneShot(punchSound);
                        sharedAudioSource.time = 0.01f;       // 0.1초 부분부터 재생
                        sharedAudioSource.Play();
                        if (righteffect == null && lefteffect == null)
                        {
                            righteffect = Instantiate(RightComboEffect, RightComboEffectloc.position, RightComboEffectloc.rotation);
                            righteffect.localScale *= 0.1f;
                            lefteffect = Instantiate(LeftComboEffect, LeftComboEffectloc.position, LeftComboEffectloc.rotation);
                            lefteffect.localScale *= 0.1f;
                        }
                    }
                    else
                    {
                        Debug.LogWarning("AudioSource 또는 AudioClip이 설정되지 않았습니다!");
                    }
                    break;
                }
            case 20:
                {
                    break;
                }
        }
        comboTimer = comboDuration; // 콤보 지속 시간 리셋
        UpdateComboText(); // UI 텍스트 업데이트
    }
    private void UpdateComboText()
    {
        ComboText.text = Combo > 0 ? Combo + "x" : ""; // UI 텍스트 업데이트
    }

    private void UpdateEffectLocation()
    {
        righteffect.position = RightComboEffectloc.transform.position;
        righteffect.rotation = RightComboEffectloc.transform.rotation;
        lefteffect.position = LeftComboEffectloc.transform.position;
        lefteffect.rotation = LeftComboEffectloc.transform.rotation;
    }
    
}
