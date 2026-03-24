using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimtorTrigger : MonoBehaviour
{
    public Animator anim;
    public GameObject father;
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void SetRollAnimEnd()
    {
        EventRollPanel eventRollPanel = father.GetComponent<EventRollPanel>();
        eventRollPanel.AnimEnd();
    }
    public void playSound()
    {
        //SoundManager.instance.PlayAnimSound()
    }
}
