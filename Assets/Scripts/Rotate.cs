using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    // variable to select the rotation target
    public Transform target;
    public int speed; 
    // Start is called before the first frame update
    void Start()
    {
        // Rotate
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate around the target at the specified speed
        transform.RotateAround(target.position, target.transform.up, speed * Time.deltaTime);
    }
}
