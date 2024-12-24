using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class cshEndScoreText : MonoBehaviour
{
    
    public TextMeshProUGUI UI4_Pad2_Score;
    public TextMeshProUGUI UI4_Pad3_MaxCombo;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateScore(int score,int maxcombo)
    {
        
        UI4_Pad2_Score.text = "Score: " +score; // UI 텍스트 업데이트
        UI4_Pad3_MaxCombo.text = "maxcombo: " + maxcombo; // UI 텍스트 업데이트
    }
}
