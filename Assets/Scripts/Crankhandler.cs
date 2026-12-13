using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;
using UnityEngine.UIElements;

public class Crankhandler : MonoBehaviour
{
    [SerializeField] public float Fuelpower;

    public Transform handle;
    public Transform crankwheel;
    public float dragspd = 5f;
    public float crankradius = 1f;

    public GameObject handlecollider;
    public Camera Crankview;
    public Camera Plrview;
    public InputActionReference DragAction;
    public InputAction dragaction;
    public MenuHandler MenuHandler;

    public LayerMask mask;

    private float crankangle;

    private float totalspins;
    private float prespin; //object angle before spin
    private float postspin; //object angle after spin
    private int threshold = 1; //degrees to start a spin 
    private float spincounter = 0;

    private bool isCranking = false;

    public UnityEvent<float> Liftoff;

    private void OnEnable()
    {

        
    }

    private void OnDisable()
    {
        MenuHandler.StartCrankHandler -= startCrankHandler;


    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        dragaction = FindFirstObjectByType<PlayerInput>().actions.FindAction("Drag Action"); */
        //dragaction.Enable();
        prespin = crankwheel.transform.eulerAngles.x;
        MenuHandler.StartCrankHandler += startCrankHandler;

    }

    void startCrankHandler()
    {
        StartCoroutine(Pause());
        //DragAction.action.performed += Crank;
        
    }


    //pauses for one sec
    IEnumerator Pause()
    {
        yield return new WaitForSeconds(1);
        CrankIt();

    }

    void CrankIt()
    {
        isCranking = true;
        Plrview.enabled = false;
        Crankview.enabled = true;
        //drag action subscriptions start when your able to drag the crank!
        DragAction.action.Enable();
        DragAction.action.performed += Crank;
        DragAction.action.canceled += CrankEnd;
    }


    void Crank(InputAction.CallbackContext context)
    {
        //Vector2 delta = dragaction.ReadValue<Vector2>();
        if (isCranking == true)
        {
            //need to check if touching handle
            // Angle initialangle = crankwheel.eulerAngles.x;

            Vector2 mouseposition = context.action.ReadValue<Vector2>();
            //Ray ray = new Ray(mouseposition, Crankview.transform.forward);
            //Debug.Log("crankloaded! vector2 = " + mouseposition);

            var tappoint = context.ReadValue<Vector2>();
            //Debug.Log(tappoint);

            //limit angle
            float currentangle = crankwheel.transform.eulerAngles.x;
            float anglediff = currentangle - prespin;
            prespin = currentangle;

            if (currentangle > 180f)
            {
                currentangle -= 360f;
            }
            if (currentangle < 180f)
            {
                currentangle += 360f;
            }
            //detect if spin starts
            if (Math.Abs(anglediff) > threshold && (Math.Abs(prespin) <= threshold))
            {
                spincounter += Math.Sign(anglediff - prespin);
            }
            if (Math.Abs(anglediff) < threshold && (Math.Abs(prespin) >= threshold))
            {
                spincounter += Math.Sign(anglediff - prespin);
            }
            if (spincounter >= 2f)
            {
                totalspins += 1;
                spincounter = 0f;
            }
            else if (spincounter >= -2f)
            {
                totalspins += 1;
                spincounter = 0f;
            }

            prespin = currentangle;

            crankangle = (float)Math.Atan2(handle.position.y - mouseposition.y, handle.position.x - mouseposition.x) * Mathf.Rad2Deg; //gets angle from 2 points and turns into degrees

            //crankwheel.rotation = Quaternion.Euler(crankangle, 0, 0);
            crankwheel.eulerAngles = new Vector3(crankangle, 0, 0);

            //transform.Rotate(Vector3.Cross(delta, Vector3.up) * dragspd * Time.deltaTime);
        }

      
    }


    void CrankEnd(InputAction.CallbackContext context)
    {
        //for some reason this is running right when i press play
        // uhhh just ignore the total spin calculations here
        isCranking = false;
        postspin = crankwheel.transform.eulerAngles.x;
        float totalspin = postspin - prespin;
        Debug.Log("totalspins: " + totalspins);
        float spins = (float)(totalspin / 360);

        Fuelpower = Mathf.Abs(totalspins);
        Debug.Log("fuelpower: " + Fuelpower);

        Liftoff.Invoke(Fuelpower);

        //makes drag action not work anymore so crank doesnt go off when you click again
        DragAction.action.performed -= Crank;
        DragAction.action.canceled -= CrankEnd;
        DragAction.action.Disable();
    }



    // Update is called once per frame
    /*void Update()
    {




        //gets mouse input if cranking  
        /*
        if (isCranking)
        {

        } 

    } */
    /*
    public void WindingCrank()
    {

        //Vector3 relative  = transform.InverseTransformPoint(handle.position);
        Debug.Log("windingcrank function activated!");
        if (isCranking)
        {
        mousepos = Crankview.ScreenToViewportPoint(Input.mousePosition); //mouse position
        //mousepos = dragaction.ReadValue<Vector2>;
        crankangle = (float)Math.Atan2(handle.position.y - mousepos.y,handle.position.x - mousepos.x) * Mathf.Rad2Deg; //gets angle from 2 points and turns into degrees

        handle.rotation = Quaternion.Euler(crankangle, 0, 0);
        }
        
    }
    */
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, crankradius);
    }
}
