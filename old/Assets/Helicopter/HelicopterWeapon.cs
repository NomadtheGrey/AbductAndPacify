using UnityEngine;
using System.Collections;

public class HelicopterWeapon : MonoBehaviour
{

    public GameObject bullet;
    public float elapsed;
    public float delay;
    public float bulletForce;
    public Vector3 direction;
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        direction = transform.parent.GetComponent<Helicopter>().direction;
        elapsed += Time.deltaTime;
        if (elapsed > delay)
        {
            Fire();
        }
    }

    public void Fire()
    {
        GameObject tempBullet = (GameObject)Instantiate(bullet, transform.position, Quaternion.identity);
        tempBullet.rigidbody.AddForce(new Vector3(direction.x, -1, 0) * bulletForce);
        //Destroy(tempBullet, 3);
        elapsed = 0;
    }
    private IEnumerator MyEvent(GameObject toDestroy)
    {        
        yield return new WaitForSeconds(3); // wait half a second
        GetComponent<Scorable>().scoreValue = 0;
        Destroy(toDestroy);
    }
}