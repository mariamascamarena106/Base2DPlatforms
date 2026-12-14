using UnityEngine;

public class Base : MonoBehaviour
{
    //Corrutinas


    [SerializeField] private float speed;
    [SerializeField] private float a;
    [SerializeField] private Vector3 direccion;

    void Start()
    {
        
    }

    void Update()
    {
        //que se mueva la plataforma de un lado a otro
        transform.position += (speed * Time.deltaTime * direccion);



    }
}


public class Personaje : MonoBehaviour
{


    void Start()
    {

    }



    void Update()
    {


    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
       // if (collision.gameObject.tag("Plataforma"))
        {

        }



    }


}