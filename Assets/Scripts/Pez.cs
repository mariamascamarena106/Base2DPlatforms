using UnityEngine;
using UnityEngine.UIElements;

public class Pez : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Vector3 dirección;
    [SerializeField] private Vector3 limite;
    [SerializeField] private Vector3 limiteInicial;
    [SerializeField] private Vector3 rotacion;
    [SerializeField] private Vector3 rotacionInicial;
    private bool Subir;
    private bool Bajar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position.y <= limiteInicial.y)
        {
            transform.eulerAngles = (rotacionInicial);
            transform.position += (speed * Time.deltaTime * dirección);
        }


        if(transform.position.y >= limite.y)
        {
            transform.eulerAngles = (rotacion);
            transform.position -= (speed * Time.deltaTime * dirección);
        }

    }
}
