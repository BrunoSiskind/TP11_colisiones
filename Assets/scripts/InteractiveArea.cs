using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    public ScoreUIManager scoreUIMgr;
    public hp vida;
    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.CompareTag("Pickable"))
        {
            Destroy(col.gameObject);
            scoreUIMgr.AddPointAndUpdateScore();
        }
        if(col.gameObject.CompareTag("Damage"))
        {
            vida.CambiarVida();
        }
    }
    void Start()
    {
       
    }
    
}
