using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamScript : MonoBehaviour
{

    public float xMax;
    public float xMin;
    public float yMaX;
    public float yMin;

    public Transform posicionCamara;
    // Start is called before the first frame update
    void Start()
    {

        posicionCamara = GameObject.Find("RobTo").transform;
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position = new Vector3(Mathf.Clamp(posicionCamara.position.x, xMin, xMax),
        Mathf.Clamp(posicionCamara.position.y,yMaX,yMin),
        transform.position.z);
        
    }
}