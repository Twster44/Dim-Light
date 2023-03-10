using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightlevel : MonoBehaviour
{
    public float lightlevels = 5f;
    public int max = 100;
    // Start is called before the first frame update
    void Start()
    {
        
            
    }

    // Update is called once per frame
    void Update()
    {
        if(lightlevels > max)
        {
            lightlevels = 100;

        }
        
    }
}
