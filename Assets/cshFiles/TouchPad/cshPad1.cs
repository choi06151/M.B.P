using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cshPad1 : MonoBehaviour
{
    public Image image; // 스프라이트를 변경할 Image
    public List<Sprite> sprites = new List<Sprite>(); // 변경할 스프라이트 리스트
    public int currentSpriteIndex = 0; // 현재 스프라이트 인덱스

    void Start()
    {
        UpdateImage();
    }

    public void UpdateImage()
    {
        // 현재 스프라이트 인덱스가 유효한지 확인
        if (currentSpriteIndex >= 0 && currentSpriteIndex < sprites.Count)
        {
            image.sprite = sprites[currentSpriteIndex]; // 스프라이트 교체
        }
    }

    public void SetCount(int newIndex)
    {
        Debug.Log("SetCount!");
        currentSpriteIndex = newIndex; // 새로운 인덱스 설정
        UpdateImage(); // 이미지 갱신
    }
}
