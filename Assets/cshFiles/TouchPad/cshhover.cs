using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class cshhover : MonoBehaviour
{

    public Image startimage;
    public Image slectmusicimage;
    public Image VRimage;
    public Image MRimage;
    public List<Sprite> startsprites = new List<Sprite>();
    public List<Sprite> slectsprites = new List<Sprite>();
    public List<Sprite> VRsprites = new List<Sprite>();
    public List<Sprite> MRsprites = new List<Sprite>();
    // Start is called before the first frame update
    void Start()
    {
        start_normalimage();
        select_normalimage();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start_hoverimage()
    {
        startimage.sprite = startsprites[1];
    }
    public void start_normalimage()
    {
        startimage.sprite = startsprites[0];
    }

    public void select_hoverimage()
    {
        slectmusicimage.sprite = slectsprites[1];
    }
    public void select_normalimage()
    {
        slectmusicimage.sprite = slectsprites[0];//평소엔 0번인덱스
    }
    public void VR_hoverimage()
    {
        VRimage.sprite = VRsprites[1];
    }
    public void VR_normalimage()
    {
        VRimage.sprite = VRsprites[0];//평소엔 0번인덱스
    }
    public void MR_hoverimage()
    {
        MRimage.sprite = MRsprites[1];
    }
    public void MR_normalimage()
    {
        MRimage.sprite = MRsprites[0];//평소엔 0번인덱스
    }
}
