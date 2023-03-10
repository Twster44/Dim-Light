using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemybullet : MonoBehaviour
{
    public Transform target;
    Vector3 moveDirection;
    Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveDirection = (target.transform.position - transform.position);
        rb.velocity = new Vector2 (moveDirection.x, moveDirection.y);
        //transform.rotation = Quaternion.LookRotation(moveDirection);

        
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
