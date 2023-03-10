using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    public CharacterController2D controller;
    bool jump = false;
    float horizontalmove;
    public float runspeed = 500f;
    bool crouch = false;
    public Animator animator;
    lightlevel lightlevel;
    bool boost1 = false;
    bool boost2 = false;
    bool boost3 = false;



    // Start is called before the first frame update
    void Start()
    {
        lightlevel = GetComponent<lightlevel>();
    }

    void OnLanding()
    {
        animator.SetBool("player is jumping", false);
    }

    // Update is called once per frame
    void Update()
    {
        if(lightlevel.lightlevels >= 50 && boost1 == false)
        {
            runspeed += 15;
            boost1 = true;
        }
        if(lightlevel.lightlevels >= 75 && boost2 == false)
        {
            runspeed += 15;
            boost2 = true;
        }
        if(lightlevel.lightlevels >= 90 && boost3 == false)
        {
            runspeed += 15;
            boost3 = true;
        }

        horizontalmove = Input.GetAxisRaw("Horizontal") * runspeed;
        animator.SetFloat("animation number", Mathf.Abs(horizontalmove));
        if(Input.GetButtonDown("Jump"))
        {
            jump = true;
            animator.SetBool("player is jumping", true);
        }   
        if(Input.GetButtonDown("Crouch"))
        {
            print("k");
            crouch = true;
        }else if(Input.GetButtonUp("Crouch"))
        {
            crouch = false;
        }
    }     
    
    void FixedUpdate()
    {
        controller.Move(horizontalmove * Time.fixedDeltaTime,crouch,jump);
        jump = false;
    }
}