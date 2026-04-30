using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    public ScoreUIManager ScoreUimgr; 

    void OnCollisionEnter(Collision col) 
    {
        Debug.Log(col.gameObject.name);

        if(col.gameObject.CompareTag("PickableC")){
        Destroy(col.gameObject);

        ScoreUimgr.AddPointAndUpdateScore();
    }
    }
    
}
