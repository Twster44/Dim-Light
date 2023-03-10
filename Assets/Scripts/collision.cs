using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collision : MonoBehaviour
{
    public float coinCounter;
    public GameObject ObjectUser;
    public lightlevel lightlevel;
    public string objecttag;
    float lightamount;
    float damageamount;
    private float darkEnemyHealth = 2f;
    float generatorAmmount = 10f;
    public GameObject enemybullet;
    public GameObject firepoint;
    public GameObject solarPanel;
    Vector3 moveDirection;
    Rigidbody2D rb;
    public GameObject steelBeam;
    public static bool solarPanelHit;




    void Awake()
    {
    
        
    }


    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D other)
    {
        objecttag = other.gameObject.tag;  
        Debug.Log(objecttag);
        
        if(ObjectUser.tag == "player")
        {
            if(objecttag == "IlluminaCoin")
            {
                print("destroy");    
                Destroy(other.gameObject);
                coinCounter += 1;
            }
            if(objecttag == "generator")
            {
                generatorAmmount = 10;
                lightlevel.lightlevels += generatorAmmount;
                print(generatorAmmount);  
            }
            if(objecttag == "light sources" && !other.gameObject.GetComponent<objectclass>().collected)
            {
                lightamount = other.gameObject.GetComponent<objectclass>().lightSourcesAmmount;
                lightlevel.lightlevels += lightamount;
                other.gameObject.GetComponent<objectclass>().collected = true;
                print(lightamount);  
            }
            if(objecttag == "dark enemy" || objecttag == "enemy" || objecttag == "enemy bullet" || objecttag == "ground enemy")
            {
                damageamount = other.gameObject.GetComponent<objectclass>().damageAmmount;
                lightlevel.lightlevels -= damageamount;
                print(damageamount);
            
            }
            if(objecttag == "range")
            {
                GameObject bullet = Instantiate(enemybullet,firepoint.transform.position,firepoint.transform.rotation);
            }
            if(objecttag == "button")
            {

            }
        }
        if(ObjectUser.tag == "player bullet")
        {
            print("l");
            if(objecttag == "lightables")
            {
                other.gameObject.transform.GetChild(0).gameObject.SetActive(true);
            }
            if(objecttag == "enemy" || objecttag == "enemy bullet" )
            {
                Destroy(other.gameObject,0f);
                Destroy(this,0f);
            }
            if(objecttag == "dark enemy" )
            {
                if(darkEnemyHealth == 1)
                {
                    Destroy(other.gameObject);
                    Destroy(this,0f);  
                }
                if(darkEnemyHealth == 2)
                {
                    darkEnemyHealth -= 1;
                    Destroy(this,0f);
                }
            }
            if(objecttag == "reflective metal")
            {
                rb = GetComponent<Rigidbody2D>();
                moveDirection = (solarPanel.transform.position - transform.position);
                rb.velocity = new Vector2 (moveDirection.x, moveDirection.y);

            }
            if(objecttag == "solar panel")
            {
                print("l");
                solarPanelHit = true;


            }
        
            
        }   

        
    }
    
        
    
              
    

    // Update is called once per frame
    void Update()
    {     

    }
}
