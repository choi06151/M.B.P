using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class cshPunchPad : MonoBehaviour
{
    private cshWall wall;

    [System.Serializable]
    public struct SongData
    {
        public string audioFilePath;
        public string csvFilePath;

        public SongData(string audioFilePath, string csvFilePath)
        {
            this.audioFilePath = audioFilePath;
            this.csvFilePath = csvFilePath;
        }
    }

    public List<SongData> songs = new List<SongData>(); // 여러 곡 데이터 저장
    private List<OnsetData> onsetList = new List<OnsetData>(); // 온셋 데이터 리스트

    public Transform[] PadButtons; // PadButtons 배열

    private AudioSource audioSource; // AudioSource 컴포넌트
    private float startTime; // 음악 시작 시간
    public Transform Effect;
    public Transform[] ComboEffect;
    public Transform EffectSpawnPoint;
    public bool isMusicStarted = false; // 음악이 시작되었는지 여부
    public cshScoreManager scoretext;
    public cshComboText combotext;
    public cshcamerashake camerashake;
    public cshEndScoreText endscoretext;
    public cshDetectRightTouch detectrighttouch;
    public bool isMusicEnded = false; // 음악 종료 여부
    void Start()
    {
        wall = FindObjectOfType<cshWall>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // AudioSource가 없으면 추가
        }
        
        // 샘플 데이터 추가
        songs.Add(new SongData("Audio/music1", "Assets/click_records.csv"));
        songs.Add(new SongData("Audio/music2", "Assets/click_records1.csv"));
        songs.Add(new SongData("Audio/music3", "Assets/click_records2.csv"));
        songs.Add(new SongData("Audio/music4", "Assets/click_records3.csv"));
    }

    void Update()
    {
        if (isMusicStarted && !audioSource.isPlaying && !isMusicEnded)
        {
            isMusicEnded = true;
            StartCoroutine(HandleMusicEnd()); // 노래가 끝난 후 처리
        }

        if (isMusicStarted && audioSource.isPlaying)
        {
            for (int i = 0; i < onsetList.Count; i++)
            {
                OnsetData onset = onsetList[i];
                if (onset.type == "strong")
                {
                    float elapsedTime = audioSource.time;

                    // 조건을 만족하고 아직 처리되지 않은 경우
                    if (!onset.isTriggered && Mathf.Abs(elapsedTime - onset.onsetTime - 1) < 0.1f)
                    {
                        SpawnEffect(onset);

                        // 이미 처리된 온셋으로 표시
                        onsetList[i] = new OnsetData(onset.onsetTime, onset.strength, onset.type, onset.buttonIndex, true);
                    }
                }
            }
        }


    }
    private IEnumerator HandleMusicEnd()
    {
        yield return new WaitForSeconds(3f); // 3초 대기
        MusicEnd();
    }
    public void MusicEnd()
    {
        Debug.Log("Music has ended. Transitioning to ending screen.");
        endscoretext.UpdateScore(scoretext.score, combotext.maxcombo);
        detectrighttouch.ActivateCanvas(3);
       // 대기 모드로 전환 (예시로 작성)
        // 엔딩 화면으로 전환하는 로직 추가
    }
    public void SpawnComboBonusEffect(int level)
    {

        Vector3 effectPosition = EffectSpawnPoint.transform.position;
        Quaternion effectRotation = Quaternion.Euler(-90f, 0f, 0f);

        switch(level)
        {
            case 1:
                {
                    Transform effect = Instantiate(ComboEffect[0], effectPosition, effectRotation);
                    effect.localScale *= 0.2f;
                    Destroy(effect.gameObject, 4f);
                    break;
                }
            case 2:
                {
                    Transform effect = Instantiate(ComboEffect[1], effectPosition, effectRotation);
                    effect.localScale *= 0.2f;
                    Destroy(effect.gameObject, 4f);
                    break;
                }
            case 3:
                {
                    Transform effect = Instantiate(ComboEffect[2], effectPosition, effectRotation);
                    effect.localScale *= 0.2f;
                    Destroy(effect.gameObject, 4f);
                    break;
                }
        }

        
    }
    public void MusicStart(int wantPlayIdx)
    {
        if (wantPlayIdx < 0 || wantPlayIdx >= songs.Count)
        {
            Debug.LogError("Invalid song index! Cannot start music.");
            return;
        }

        SongData selectedSong = songs[wantPlayIdx];

        // 오디오 파일 로드
        AudioClip audioClip = Resources.Load<AudioClip>(selectedSong.audioFilePath);
        if (audioClip != null)
        {
            audioSource.clip = audioClip;
        }
        else
        {
            Debug.LogError($"Failed to load audio file: {selectedSong.audioFilePath}");
            return;
        }

        // 온셋 데이터 로드
        if (File.Exists(selectedSong.csvFilePath))
        {
            onsetList.Clear(); // 기존 데이터 삭제
            ReadOnsetDataFromFile(selectedSong.csvFilePath);
        }
        else
        {
            Debug.LogError($"CSV file not found: {selectedSong.csvFilePath}");
            return;
        }

        // 음악 재생
        isMusicStarted = true;
        startTime = Time.time;
        audioSource.Play();
        Debug.Log($"Music started: {selectedSong.audioFilePath}");
    }

    void SpawnEffect(OnsetData onset)
    {
        // 이펙트 생성
        Transform effect = Instantiate(Effect, EffectSpawnPoint.position, EffectSpawnPoint.rotation);

        // 버튼의 위치 가져오기
        Transform targetButton = PadButtons[onset.buttonIndex];
        Vector3 targetPosition = targetButton.position;

        // 방향 계산
        Vector3 direction = (targetPosition - effect.position).normalized;

        // X축과 Z축 회전만 적용
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            effect.rotation = Quaternion.Euler(lookRotation.eulerAngles.x, lookRotation.eulerAngles.y, lookRotation.eulerAngles.z);
        }

        // 1초 동안 이동
        StartCoroutine(MoveEffectToButton(effect, targetPosition, onset));
    }

    private IEnumerator MoveEffectToButton(Transform effect, Vector3 targetPosition, OnsetData onset)
    {
        float duration = 1f; // 이동 시간 (1초)
        float elapsed = 0f;

        Vector3 startPosition = effect.position; // 시작 위치

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // 선형 보간으로 이펙트를 이동
            effect.position = Vector3.Lerp(startPosition, targetPosition, elapsed / duration);

            yield return null; // 다음 프레임까지 대기
        }

        // 정확히 버튼 위치에 도달하도록 위치를 설정
        effect.position = targetPosition;

        // 이펙트 파괴
        Destroy(effect.gameObject);

        // 버튼 활성화 및 OnButton 호출
        OnButton(onset);
    }

    void OnButton(OnsetData onset)
    {
        int index = onset.buttonIndex; // 미리 선택된 인덱스를 사용
        cshPunchButton ctrlButton = PadButtons[index].GetComponent<cshPunchButton>();
        if (ctrlButton != null)
        {
            ctrlButton.OnButtonOut();
            StartCoroutine(ResetStatusAfterDelay(ctrlButton, 5f));
        }
        
   
    }
    public void CheckButtonHit()
    {
       
            
            // 콤보 효과 활성화 조건
           
                Vector3 effectPosition = EffectSpawnPoint.transform.position;

                // X축 -90도 회전
                Quaternion effectRotation = Quaternion.Euler(-90f, 0f, 0f);

                // 이펙트 생성
                Transform effect = Instantiate(ComboEffect[0], effectPosition, effectRotation);
                effect.localScale *= 0.6f;

                // 4초 후 이펙트 파괴
                Destroy(effect.gameObject, 4f);
            
        camerashake.TriggerShake();
        
    }
    private IEnumerator ResetStatusAfterDelay(cshPunchButton button, float delay)
    {
        yield return new WaitForSeconds(delay); // delay 초 만큼 대기
        button.OnButtonIn(); // 상태를 0으로 되돌림
    }
   
    // CSV 파일에서 온셋 데이터 읽기
    void ReadOnsetDataFromFile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');

            float onsetTime = float.Parse(columns[0]);
            float strength = float.Parse(columns[1]);
            string type = columns[2];

            // 온셋과 함께 버튼 인덱스 추가
            int buttonIndex = Random.Range(0, PadButtons.Length); // 미리 버튼 선택
            onsetList.Add(new OnsetData(onsetTime, strength, type, buttonIndex));
        }

        Debug.Log("Onset data loaded!");
    }

    public struct OnsetData
    {
        public float onsetTime;
        public float strength;
        public string type;
        public int buttonIndex;
        public bool isTriggered; // 추가: 이미 트리거된 여부

        public OnsetData(float onsetTime, float strength, string type, int buttonIndex, bool isTriggered = false)
        {
            this.onsetTime = onsetTime;
            this.strength = strength;
            this.type = type;
            this.buttonIndex = buttonIndex;
            this.isTriggered = isTriggered;
        }
    }

  

    public void OnGameMode(int Musicidx)
    {
        SetRendererVisibility(true);
        wall.gameObject.SetActive(true);
        MusicStart(Musicidx); // 첫 번째 곡 실행
       
    }

    public void OnWaitMode()
    {
        SetRendererVisibility(false);
        wall.gameObject.SetActive(false);
     
    }
    private void SetRendererVisibility(bool isVisible)
    {
        // 모든 Renderer 끄기/켜기
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        foreach (var renderer in renderers)
        {
            renderer.enabled = isVisible;
        }
        Canvas canvas = GetComponentInChildren<Canvas>();
        if (canvas != null)
        {
            canvas.enabled = isVisible; // Canvas도 동기화
        }
    }

}