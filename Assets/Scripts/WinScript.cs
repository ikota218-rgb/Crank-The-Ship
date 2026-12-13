using UnityEngine;

public class WinScript : MonoBehaviour
{
    public GameObject shipcollider;
    public Collider Planetcollider;
    public GameObject winscreen;

     
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == Planetcollider.gameObject.name)
        {
            winscreen.SetActive(true);
        }
       
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
