using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraScript : MonoBehaviour
{
    public float xMax;
    public float xMin;
    public float yMax;
    public float yMin;

    public Transform posCam;
    // Start is called before the first frame update
    void Start()
    {
        posCam = GameObject.Find("RobTo").transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(Mathf.Clamp(posCam.position.x,xMin,xMax),Mathf.Clamp(posCam.position.y,yMin,yMax),transform.position.z);
    }
}