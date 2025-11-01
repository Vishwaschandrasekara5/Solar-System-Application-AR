using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    // define that the target should look at
    static public GameObject target;
    // Start is called before the first frame update
    void Start()
    {
        if (target == null)
        {
            // make the object look at the target
            target = this.gameObject;
            Debug.Log("No target found");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            // make the object look at the target
            transform.LookAt(target.transform);
        } 
    }
}
