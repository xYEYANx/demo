using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapItem : MonoBehaviour
{
    public TextMeshProUGUI textEventName;
    public Image headImage;
    public TextMeshProUGUI countDown;
    public GameObject imageDoing;
    public TextMeshProUGUI textDoing;
    public GameObject imageCountDown;
    public GameObject imageNewTrigger;
    public Image mainImage;
    public Image iconImage;
    public Image handImage;

    private RectTransform rectTransform;
    [SerializeField] private StoryEventMoudle story;

    private int locateId = 0;

    private Transform canvas;
    // Start is called before the first frame update
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GameObject.Find("Canvas")?.GetComponent<Transform>();

        EventCenter.Instance.AddEventListener<int>(EventConfig.CHANGELOCATESTORY, RefreshEvent);
    }

    private void OnDestroy()
    {
        EventCenter.Instance.RemoveEventListener<int>(EventConfig.CHANGELOCATESTORY, RefreshEvent);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Refresh(int locateId)
    {

        this.locateId = locateId;
        RefreshItem();

    }

    void RefreshEvent(int locateId) {
        if (this.locateId != locateId) return;

        RefreshItem();
    }

    public void RefreshItem() {
        LocateMoudle locate = GameMoudle.Instance.GetLocateMoudle(locateId);

        textEventName.text = locate.story.tile.ToString();
        iconImage.sprite = Resources.Load<Sprite>(locate.iconUrl);
        rectTransform.localPosition = new Vector2(locate.positionX, locate.positionY);

        story = locate.story;
        mainImage.color = Color.white;
        transform.localScale = new Vector3(1.2f, 1.2f, 1);

        if(story.isNewTrigger)
            imageNewTrigger.gameObject.SetActive(true);
        else
            imageNewTrigger.gameObject.SetActive(false);

        //当事件状态为1且存在事件自动结束时间时展示
        if (story.eventType == EventType.NotTriggered && story.lifeTime <50 && story.isForcedEvent == false)
        {
            mainImage.color = Color.white;
            imageCountDown.SetActive(true);
            imageDoing.SetActive(false);
            countDown.text = story.lifeTime.ToString() + "日";
        }
        else if (story.eventType == EventType.NotTriggered && story.lifeTime < 50 && story.isForcedEvent == true)
        {
            mainImage.color = Color.blue;
            imageCountDown.SetActive(true);
            imageDoing.SetActive(false);
            countDown.text = story.lifeTime.ToString() + "日";
        }
        else if(story.eventType == EventType.Triggering || story.eventType == EventType.WillTrigger) 
        {
            imageCountDown.SetActive(false);
            imageDoing.SetActive(true);
            textDoing.text = story.countDown.ToString() + "日";
            #region 获取头像
            bool T = false;//判断是否有人物头像
            foreach(var cardSlotMoudle in story.cardSlots.Values)
            {
                //如果cardUUID不为空，检查是否是人物
                if(cardSlotMoudle.cardUUID!= "")
                {
                    CardMoudle cardMoudle = GameMoudle.Instance.GetCardMoudleByUUID(cardSlotMoudle.cardUUID);
                    if(cardMoudle != null)
                    {
                        if(cardMoudle.type == CardType.person)
                        {
                            //设置头像
                            handImage.sprite = Resources.Load<Sprite>(cardMoudle.handUrl);
                            T = true;
                            break;
                        }
                    }
                }
            }
            if(T == false)
            {
                handImage.sprite = Resources.Load<Sprite>("Sprite/CardHand/wenhao");
            }
            #endregion
        }
        else
        {
            imageCountDown.SetActive(false);
            imageDoing.SetActive(false);
        }
    }

    public void OnClick()
    {
        //播放音效
        SoundManager.instance.PlayButtonClick("MapItemClick");

        story.isNewTrigger = false;
        imageNewTrigger.gameObject.SetActive(false);
        OpenEventTriggerPanel();
    }

    public void OpenEventTriggerPanel()
    {
        Debug.Log("OpenEventTriggerPanel" + story.id);
        UIManager.Instance.ShowPanel(PathName.eventTriggerPanel,UILayer.panel,story);
    }
}
