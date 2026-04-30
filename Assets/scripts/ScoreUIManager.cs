using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUIManager : MonoBehaviour
{
    public TextMeshProUGUI txtScore;
    public TextMeshProUGUI Ganaste;
    public int score = 0;
    // Start is called before the first frame update
    void Start()
    {
        txtScore.text = score.ToString();
    }

    public void AddPointAndUpdateScore()
    {
        score ++;
        txtScore.text = score.ToString();
        if(score == 9){
            Ganaste.text = "GANASTE!";
        }

    }

    
}
