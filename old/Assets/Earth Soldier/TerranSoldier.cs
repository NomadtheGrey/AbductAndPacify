using UnityEngine;
using System.Collections;

public class TerranSoldier : MonoBehaviour {

    public GameObject bullet;
    public Transform bulletLoc;

    public float elapsed;
    //Wait time before firing after moving
    public float fireDelay1;
    //wait time after fire to begin moving again
    public float fireDelay2;
    public float speed;    
    public float moveDelay;
    public float waitDelay;

    public float bulletLifetime;
    public Vector3 direction = Vector3.left;

    public int moveCycleState = 0;
    public const int move = 0;
    public const int wait1 = 1;
    public const int shoot = 2;
    public const int wait2 = 3;
    public const int end = 4;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        float dT = Time.deltaTime;
        switch (moveCycleState)
        {
            case move:
                transform.position += direction * speed * Time.deltaTime;
                elapsed += dT;
                if (elapsed >= moveDelay)
                {
                    elapsed = 0;
                    moveCycleState++;
                }
                break;
            case wait1:
                DoWait(fireDelay1, dT);
                break;
            case shoot:
                GameObject tBullet = (GameObject)Instantiate(bullet, bulletLoc.position, Quaternion.identity);
                Quaternion tRot = new Quaternion();
                tRot.SetLookRotation(direction,Vector3.up);
                tBullet.transform.rotation = tRot;
//                tBullet.rigidbody2D.AddForce(new Vector3(-1,0,0) * 300);
                Destroy(tBullet, bulletLifetime);
                moveCycleState++;
                break;
            case wait2:
                DoWait(fireDelay2, dT);
                break;
        }
	}

    public void DoWait(float waitPeriod, float dT)
    {
        elapsed += dT;
        if (elapsed >= waitPeriod)
        {
            elapsed = 0;
            moveCycleState++;
            if (moveCycleState >= end) moveCycleState = 0;
        }
    }
}
