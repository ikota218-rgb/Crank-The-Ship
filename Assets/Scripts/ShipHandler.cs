using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class ShipHandler : MonoBehaviour
{

    public Crankhandler crankhandler;
    public int fuelefficiency;


    public GameObject spaceShip;
    public GameObject deathscreen;
    public Rigidbody theRB;
    public GameObject planet;
    public Collider planetcollider;
    public VisualEffect explosion;
    public ParticleSystem fireeffect;

    public Camera crankview;
    public Camera plrview;

    [SerializeField] private float shipDistance;


    private float fuelPower;
    [SerializeField] private bool isflying = false;
    private float maxdistance;

 

    private void OnEnable()
    {
        crankhandler.Liftoff.AddListener(liftoff);
    }

    private void OnDisable()
    {
        crankhandler.Liftoff.RemoveListener(liftoff);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        explosion.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        //for some reason system thinks isflying is true
        if (isflying == true)
        {
            // makes ship go up
            theRB.linearVelocity += new Vector3(0f, fuelefficiency, 0f);

            if ( shipDistance > maxdistance)
            {
                //this if statement might need to be outside update
                Debug.Log("shipdistance is greater than max distance, shipdistance: " + shipDistance + " maxdistance: " +  maxdistance);
                //if the ship distance is more than the fuel the ship has then disable flying and explode the ship
                isflying = false;
                die();
            }

        }
        

            Ray ray = new Ray(spaceShip.transform.position, planet.transform.position - spaceShip.transform.position);

        RaycastHit hit;
        if (planetcollider.Raycast(ray, out hit, Mathf.Infinity))
        {
            shipDistance = hit.distance;
        }
       
    }

    void liftoff(float fuelpower)
    {
        Debug.Log("doing liftoff now and the fuelpower for it is: " + fuelpower);
        fuelPower = fuelpower;
        isflying = true;
        crankview.enabled = false;
        plrview.enabled = true;
        maxdistance = fuelPower * 10;
        Debug.Log("maxdistance: " + maxdistance);
    }

    void die()
    {
        explosion.Play();
        fireeffect.Stop();
        StartCoroutine(ShowDeathScreen());
    }

    IEnumerator ShowDeathScreen()
    {
        yield return new WaitForSeconds(1);
        deathscreen.SetActive(true);

    }
}
