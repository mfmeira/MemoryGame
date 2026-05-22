using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;


public class GameManager : MonoBehaviour
{
    public GameObject[] cartas = new GameObject[10];
    private int[] cartas_boca_arriba = new int[2];
    private string estado;
    public int contadorParejas = 0;
    public TextMeshProUGUI textoMarcador;
    public GameObject botonReiniciar;
    
    void Start()
    {
        cartas = GameObject.FindGameObjectsWithTag("Carta");
        asignarIndice();

        ReiniciarEstado();
        textoMarcador.text = "0";
        botonReiniciar.SetActive(false);
        
        List<Vector3> posiciones = new List<Vector3>();
        foreach (GameObject carta in cartas)
        {
            posiciones.Add(carta.transform.position);
        }
        
        Shuffle(posiciones);

        for (int i = 0; i < cartas.Length; i++)
        {
            cartas[i].transform.position = posiciones[i];
            asignarIndice();
        }

        StartCoroutine(MostrarCartasInicio());
    }

    
    public void CambiarEstado(int indice_carta)
    {
        
         if (estado == "carta_descubierta"  && cartas_boca_arriba[1] != -1)
        {
            // Accedemos a la carta y sus componentes y los guardamos en la posición respectiva de cartas_boca_arriba
            Carta carta1 = cartas[cartas_boca_arriba[0]].GetComponent<Carta>();
            Carta carta2 = cartas[cartas_boca_arriba[1]].GetComponent<Carta>();

            if (carta1.valor != carta2.valor)
            {
                StartCoroutine(VoltearCartasNoIguales(carta1, carta2));

            }
            else
            {
                ReiniciarEstado();
            }
            
            
        }
        if (estado == "inicial")
        {
            cartas_boca_arriba[0] = indice_carta;
            cartas[indice_carta].GetComponent<Carta>().Voltear();
            estado = "carta_descubierta";
        }
        else if (estado == "carta_descubierta" && cartas_boca_arriba[1] == -1)
        {
            cartas_boca_arriba[1] = indice_carta;
            cartas[indice_carta].GetComponent<Carta>().Voltear();
            
            Carta carta1 = cartas[cartas_boca_arriba[0]].GetComponent<Carta>();
            Carta carta2 = cartas[cartas_boca_arriba[1]].GetComponent<Carta>();

            if (carta1.valor == carta2.valor)
            {
                contadorParejas++;
                textoMarcador.text = contadorParejas.ToString();
                if (contadorParejas == 5)
                {
                    botonReiniciar.SetActive(true);
                }
            }
            else
            {
                
            }
        }
    }
    
    
    public void ReiniciarEstado()
    {
        cartas_boca_arriba[0] = -1;
        cartas_boca_arriba[1] = -1;
        estado = "inicial";
    }

    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void asignarIndice()
    {
        for (int i = 0; i < cartas.Length; i++)
        {
            cartas[i].GetComponent<Carta>().indice = i;
        }
    }
    
    void Shuffle(List<Vector3> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Vector3 temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    IEnumerator MostrarCartasInicio()
    {
        foreach (GameObject carta in cartas)
        {
            carta.GetComponent<Carta>().Voltear();
        }
        yield return new WaitForSeconds(1f);

        foreach (GameObject carta in cartas)
        {
            carta.GetComponent<Carta>().VoltearReverso();
        }
    }

    IEnumerator VoltearCartasNoIguales(Carta carta1, Carta carta2)
    {
        yield return new WaitForSeconds(0.3f);
        carta1.VoltearReverso();
        carta2.VoltearReverso();
        ReiniciarEstado();
    }
}


    
