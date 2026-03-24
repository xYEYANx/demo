using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReadyLocateEvent
{
    public int locatId = 0;
    public int day = 999;//要触发的时间
    public int TriggeringCondition = 3;

    public ReadyLocateEvent(int _locateId)
    {
        JObject config = ConfigManager.Instance.GetJsonByID("Locates", _locateId);
        locatId = _locateId;
        TriggeringCondition = (int)config["TriggeringCondition"];
    }
    public ReadyLocateEvent() { }
    public void SetDay (int _day)
    {
        day = _day;
    }
    public void ReduceDay()
    {
        day -= 1;
    }
    public void ReduceTriggeringCondition()
    {
        TriggeringCondition -= 1;
    }
}
public class ReadySideEvent
{
    public int sideEventId = 0;
    public int day = 999;//要触发的时间
    public ReadySideEvent(int _sideEventId)
    {
        JObject config = ConfigManager.Instance.GetJsonByID("Locates", _sideEventId);
        sideEventId = _sideEventId;
    }
    public ReadySideEvent() { }
    public void SetDay(int _day)
    {
        day = _day;
    }
    public void ReduceDay()
    {
        day -= 1;
    }
}
public class ReadyMoudle
{
    public List<ReadyLocateEvent> locates = new List<ReadyLocateEvent>();
    public List<ReadySideEvent> sideEvents = new List<ReadySideEvent>();
    //在几天之后添加事件

    public ReadyMoudle() { }
    public void AddLocateEventFewDaysLater(int locateId,int days)
    {
        ReadyLocateEvent readyLocate = locates.Find(locate => locate.locatId == locateId);
        if (readyLocate == null)
        {
            readyLocate = new ReadyLocateEvent(locateId);
            readyLocate.SetDay(days);
            readyLocate.ReduceTriggeringCondition();
            locates.Add(readyLocate);
        }
        else
        {
            readyLocate.SetDay(days);
            readyLocate.ReduceTriggeringCondition();
        }
    }
    public void AddSideEventFewDaysLater(int sideEventId,int days)
    {
        ReadySideEvent readySideEvent = sideEvents.Find(sideEvent => sideEvent.sideEventId == sideEventId);
        if(readySideEvent == null)
        {
            readySideEvent = new ReadySideEvent(sideEventId);
            readySideEvent.SetDay(days);
            sideEvents.Add(readySideEvent);
        }
        else
        {
            readySideEvent.SetDay(days);
        }
    }
    public void NextRound()
    {
        //Debug.Log("当前地点数量："+ locates.Count);
        for (int i = 0; i < locates.Count; i++)
        {
            if (locates[i].TriggeringCondition <= 0)
            {
                //Debug.Log("将要添加的地点和剩余时间："+ locates[i].locatId + " " + locates[i].day);
                locates[i].ReduceDay();

                if (locates[i].day <= 0)
                {
                    GameMoudle.Instance.AddLocateByID(locates[i].locatId);
                    //Debug.Log("成功添加地点");
                    locates.Remove(locates[i]);
                    i--;
                }
            }
        }
        for (int i = 0; i < sideEvents.Count; i++)
        {
            sideEvents[i].ReduceDay();
            if (sideEvents[i].day <= 0)
            {
                GameMoudle.Instance.AddSideStory(sideEvents[i].sideEventId, new List<string>());
                //Debug.Log("成功添加地点");
                sideEvents.Remove(sideEvents[i]);
                i--;
            }
        }
    }
}
