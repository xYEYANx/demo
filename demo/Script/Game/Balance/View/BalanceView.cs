//using Newtonsoft.Json.Linq;
//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;

//public class BalanceView : UIBase
//{
//    // Start is called before the first frame update
//    public TextMeshProUGUI[] optionTexts;

//    public TextMeshProUGUI[] optionAttrTexts;

//    private dynamic data;
//    void Start()
//    {
        
//    }
//    private void OnDestroy()
//    {
        
//    }

//    public override void SetData(dynamic data)
//    {
//        this.data = data;
//        this.refresh();
//    }
//    void refresh()
//    {
//        for (int i = 0; i < optionTexts.Length; i++)
//        {
//            TextMeshProUGUI optionText = optionTexts[i];
//            TextMeshProUGUI optionAttrText = optionAttrTexts[i];
//            dynamic itemData=  this.data.option[i];
//            optionText.text = data.text + itemData.text;
//            //Debug.Log(itemData);
//            optionAttrText.text = ChangeBalanceAttrText(itemData.action[0].ChangeBalanceAttr);
//        }


//    }

//    string ChangeBalanceAttrText(JArray array) {
//        string text = "";
//        for (int i = 0; i < array.Count; i++)
//        {
//            int num = (int)array[i];
//            string attr = BalanceMoudle.AttrMesLang[i];
//            if(num != 0){
//                text += attr + " " + num * BalanceMoudle.Instance.difficultyNum+ "\r\n";
//            }
//        }
//        return text;
//    }
//    public void OnClickOptionOne() {
//        BalanceMoudle.Instance.ChoseItem(0);
//        UIManager.Instance.ClosePanel(PathName.blanceView);
//    }

//    public void OnClickOptionTwo() {
//        BalanceMoudle.Instance.ChoseItem(1);
//        UIManager.Instance.ClosePanel(PathName.blanceView);
//    }
//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
