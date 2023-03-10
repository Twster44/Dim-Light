using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot : MonoBehaviour
{
    public lightlevel lightlevel;
    public GameObject firepoint;
    public GameObject bulletPrefab;
    public float bulletForce = 60f;
    
    void Shoot()
    {
        lightlevel.lightlevels = lightlevel.lightlevels - 1f;
        RaycastHit2D hitinfo = Physics2D.Raycast(firepoint.transform.position,firepoint.transform.right);
        if (hitinfo)
        {
            Debug.Log(hitinfo.transform.name);
        }
     
        GameObject bullet = Instantiate(bulletPrefab,firepoint.transform.position,firepoint.transform.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(firepoint.transform.up * bulletForce,ForceMode2D.Impulse);  
        Destroy(this, 2f);
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire1")) 
        {
            if(lightlevel.lightlevels > 1)
            {
                Shoot();
            }

        }
     
    }
}
