using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverPanel : UIBase
{
    public TextMeshProUGUI dieResource;
    public override void SetData<T>(T data)
    {
        string str = data as string;    
            Refresh(str);
    }
    private void Refresh(string text)
    {
        dieResource.text = text;
    }
    public void ClickReturnTitle()
    {
        UIManager.Instance.CloseAllPanel();
        SceneManager.LoadScene("Start");
    }
}
