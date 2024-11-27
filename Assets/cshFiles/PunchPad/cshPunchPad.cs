using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class cshPunchPad : MonoBehaviour
{
    private cshWall wall;
    public string filePath = "Assets/onset_data.csv"; // 온셋 데이터 파일 경로
    private List<OnsetData> onsetList = new List<OnsetData>(); // 온셋 데이터 리스트

    public Transform[] PadButtons; // PadButtons 배열

    private AudioSource audioSource; // AudioSource 컴포넌트
    private float startTime; // 음악 시작 시간

    public Transform Effect;
    public Transform EffectSpawnPoint;

    private bool isMusicStarted = false; // 음악이 시작되었는지 여부

    void Start()
    {
        ReadOnsetDataFromFile(); // 온셋 데이터 읽기
        wall = FindObjectOfType<cshWall>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // AudioSource가 없으면 추가
        }

        // Resources에서 오디오 클립 로드 (Music/boxrhythmfile.wav)
        AudioClip audioClip = Resources.Load<AudioClip>("Audio/metronome");

        if (audioClip != null)
        {
            audioSource.clip = audioClip; // AudioSource에 클립 할당
        }
        else
        {
            Debug.LogError("Failed to load audio file!");
        }
    }

    void Update()
    {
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

    public void MusicStart()
    {
        if (audioSource.clip == null)
        {
            Debug.LogError("No audio clip loaded! Cannot start music.");
            return;
        }

        if (!isMusicStarted)
        {
            isMusicStarted = true; // 음악 시작 플래그 설정
            startTime = Time.time; // 시작 시간 기록
            audioSource.Play(); // 음악 재생
            Debug.Log("Music started!");
        }
    }

    void SpawnEffect(OnsetData onset)
    {
        // 이펙트 생성
        Transform effect = Instantiate(Effect, EffectSpawnPoint.position, EffectSpawnPoint.rotation);

        // 버튼의 위치 가져오기
        Transform targetButton = PadButtons[onset.buttonIndex];
        Vector3 targetPosition = targetButton.position;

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

    private IEnumerator ResetStatusAfterDelay(cshPunchButton button, float delay)
    {
        yield return new WaitForSeconds(delay); // delay 초 만큼 대기
        button.OnButtonIn(); // 상태를 0으로 되돌림
    }

    // CSV 파일에서 온셋 데이터 읽기
    void ReadOnsetDataFromFile()
    {
        if (File.Exists(filePath))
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
        else
        {
            Debug.LogError("CSV file not found!");
        }
    }

    // OnsetData 구조체 수정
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

    public void OnSetLocationMode()
    {
        gameObject.SetActive(true);
        wall.gameObject.SetActive(false);
    }

    public void OnGameMode()
    {
        gameObject.SetActive(true);
        wall.gameObject.SetActive(true);
        MusicStart();
    }

    public void OnWaitMode()
    {
        gameObject.SetActive(false);
        wall.gameObject.SetActive(false);
    }
}
