using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProcessorUI : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public Slider progressBar;
    
    public void SetTitle(string title)
    {
        if(titleText.text != title)
            titleText.text = title;
    }
    public void SetProgress(float progress)
    {
        if(progressBar!=null)
            progressBar.value = progress;
    }
}