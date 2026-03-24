using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class LocateMoudle
{
    public int id;
    public string name;
    public string iconUrl;
    public float positionX;
    public float positionY;
    public DayOrNight triggerTime = DayOrNight.dayTime;
    //生效的事件id
    public StoryEventMoudle story;

    public LocateMoudle(int locateID) {
        JObject config= ConfigManager.Instance.GetJsonByID("Locates", locateID);
        
        id = (int)config["id"];
        name = (string)config["name"];
        iconUrl = (string)config["iconUrl"];
        positionX = (float)config["positionX"];
        positionY = (float)config["positionY"];
        if((string)config["triggerTime"] == "dayTime")
        {
            triggerTime = DayOrNight.dayTime;
        }
        else if((string)config["triggerTime"] == "nightTime")
        {
            triggerTime = DayOrNight.nightTime;
        }
        else
        {
            triggerTime = DayOrNight.allTime;
        }
        story = new StoryEventMoudle((int)config["storyID"]);
        story.locateId = locateID;
        story.triggerTime = triggerTime;
    }
    public LocateMoudle() { }
    public void ChangeStory(int storyId) {
        story = new StoryEventMoudle(storyId);
        story.locateId = id;
        story.triggerTime = triggerTime;
    }
}
