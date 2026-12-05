using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class ColorManagerDana : MonoBehaviour
{
    private GameObject[] yellowCubes;
    private GameObject[] redCubes;
    private GameObject[] blueCubes;
    private GameObject[] greenCubes;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        yellowCubes = GameObject.FindGameObjectsWithTag("YellowCube");
        redCubes = GameObject.FindGameObjectsWithTag("RedCube");
        blueCubes = GameObject.FindGameObjectsWithTag("BlueCube");
        greenCubes = GameObject.FindGameObjectsWithTag("GreenCube");
    }

    /*
        I want all colors off except for the one the player is looking at
     */
    public void allColorsOffExcept(string color) {
        //turn off all
        toggleColorVis(yellowCubes, false, "yellow");
        toggleColorVis(redCubes, false, "red");
        toggleColorVis(blueCubes, false, "blue");
        toggleColorVis(greenCubes, false, "green");

        //turn on correct
        switch (color) {
            case ("yellow"):
                toggleColorVis(yellowCubes, true, "yellow");
                break;
            case ("red"):
                toggleColorVis(redCubes, true, "red");
                break;
            case ("blue"):
                toggleColorVis(blueCubes, true, "blue");
                break;
            case ("green"):
                toggleColorVis(greenCubes, true, "green");
                break;
        }
    }

    private void toggleColorVis(GameObject[] color, bool torf, string colorTitle)
    {
        Debug.Log(colorTitle + " -- current color toggle -- " + torf);
        for (int i = 0; i < color.Length; i++)
        {
            color[i].SetActive(torf);
        }

    }

}
