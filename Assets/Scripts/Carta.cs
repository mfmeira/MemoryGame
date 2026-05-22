
using UnityEngine;

public class Carta : MonoBehaviour
{
    public Sprite anverso;
    public Sprite reverso;
    public int valor;
    private SpriteRenderer _spriteRenderer;
    private bool boca_Arriba;
    public int indice;
    public GameObject gameManagerObject;


    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        gameManagerObject = GameObject.FindGameObjectWithTag("GameManager");
        VoltearReverso();
       
        
    }
    
    
    public void Voltear()
    {
        boca_Arriba = true;
        _spriteRenderer.sprite = anverso;
    }
    
    public void VoltearReverso()
    {
        boca_Arriba = false;
        _spriteRenderer.sprite = reverso;
    }

    private void OnMouseDown()
    {
        if (!boca_Arriba  && gameManagerObject != null)
        {
            gameManagerObject.GetComponent<GameManager>().CambiarEstado(indice);
        }
        
    }
    public bool EstaBocaArriba() => boca_Arriba;
}
