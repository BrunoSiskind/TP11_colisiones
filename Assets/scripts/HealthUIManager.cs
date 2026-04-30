using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class HealthUIManager : MonoBehaviour
{
    public TextMeshProUGUI contador;
    public TextMeshProUGUI perdiste;
    public int PuntosDeVida = 100;


    // Start is called before the first frame update
    void Start()
    {
        contador.text = PuntosDeVida.ToString();
    }


    // Update is called once per frame
    void Update()
    {
       
    }


    public void CambiarVida()
    {
        PuntosDeVida --;
        contador.text = PuntosDeVida.ToString();
        if(PuntosDeVida <= 0){
            perdiste.text = "PERDISTE";
        }
    }
}


