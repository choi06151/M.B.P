using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class cshScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText; // UI Text를 참조
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateScore(int points)
    {
        score += points; // 점수 추가
        scoreText.text = "Score: " + score; // UI 텍스트 업데이트
    }
}
