using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class steelbeam : MonoBehaviour
{

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        print(collision.solarPanelHit);
        if(collision.solarPanelHit == true)
        {
            print("lhello");
            transform.Translate(0,5,0);

        }
        
        
    }
}
