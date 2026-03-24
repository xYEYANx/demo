//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;

//public class BattleResultPanel : UIBase
//{
//    // Start is called before the first frame update
//    public GameObject[] headItems;
//    void Start()
//    {
//        this.RefreshHead();
//    }

//    void RefreshHead() 
//    {
//        List<BattleRoleModule> heroList = BattleModule.Instance.heroList;
//        for (int i = 0; i < headItems.Length; i++) 
//        {
//            BattleRoleModule data = Until.GetValueOrNull(heroList,i);
//            GameObject headItem = headItems[i];
//            headItem.SetActive(true);
//            if (data == null) 
//            {
//                headItem.SetActive(false);
//                continue;
//            }
            
//            TextMeshProUGUI nameText = headItem.transform.Find("name").GetComponent<TextMeshProUGUI>();
//            Slider sliderHp =  headItem.transform.Find("SliderHp").GetComponent<Slider>();
//            //todo Ë¢ÐÂÍ·Ïñ
//            nameText.text = data.name;
//            sliderHp.value = data.hp / data.maxHp;
//        }
//    }

//    public void OnClickConfirmBtn() 
//    {
//        EventCenter.Instance.EventTrigger(EventConfig.OVERBATTLERESULT);
//        UIManager.Instance.ClosePanel(PathName.battlePanel);
//        UIManager.Instance.ClosePanel(PathName.battleResultPanel);
//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
