using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class MenuHandler : MonoBehaviour
{

    public Button PlayButton;
    public GameObject Menu;
    public GameObject crankHandler;
    public event Action StartCrankHandler;
    public Camera plrview;
    public Camera crankview;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //disables menu when you press play wowow
    public void PlayGame()
    {
        Menu.SetActive(false);
        StartCrankHandler.Invoke();
    }
    void Start()
    {
        plrview.enabled = true;
        crankview.enabled = false;
    }

    public void reloadscene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
