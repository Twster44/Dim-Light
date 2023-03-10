
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class floating : MonoBehaviour
{
    public float speed = 2f;
    bool floatup;
    float floatingUp;
    float floatingDown;
    public float limit = 0.1f;
    Vector3 pos;

    // Start is called before the first frame update
    void Start()
    {
        floatup = false;
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
            if(floatup)
            {
                floatingup();
            }
            else if(!floatup)
            {
                floatingdown();
            }
        
    }

    void floatingup()
    {
        Vector3 newPosition = new Vector3();
        newPosition.x = transform.position.x;
        newPosition.y = transform.position.y + speed*Time.deltaTime*10;
        newPosition.z = transform.position.z;
        transform.position = newPosition;
        if(transform.position.y > pos.y + limit)
            floatup = false;
    }
    void floatingdown()
    {
        Vector3 newPosition = new Vector3();
        newPosition.x = transform.position.x;
        newPosition.y = transform.position.y - speed*Time.deltaTime*10;
        newPosition.z = transform.position.z;
        transform.position = newPosition;
        if(transform.position.y < pos.y - limit)
            floatup = true;
    }

    IEnumerator waiter(int time)
    {
        yield return new WaitForSeconds(time);
    }
}