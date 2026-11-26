using UnityEngine;
using System.Collections;

public class Jet : MonoBehaviour {

	public Transform weaponLaunchLocation;
	public GameObject missilePrefab;
	public GameObject bombPrefab;

	public float elapsed = 0;
	public float fireDelay;

	public Vector3 facingDirection = new Vector3(-1, 0, 0);
    public Vector3 aimingDirection = new Vector3(-1, 1, 0);
	public float bombForce = 100;

	public float jetSpeed = 5;
	public float absoluteLeft;

	

	// Use this for initialization
	void Start () {
		absoluteLeft = GameObject.FindObjectOfType<UFOMove>().absoluteLeft -8;    
	}
	
	// Update is called once per frame
	void Update () {
		elapsed += Time.deltaTime;
		if (elapsed > fireDelay)
		{
			Fire();
			elapsed = 0;
		}
		//Move the jet according to its direction, maybe we'll let it turn around 
		transform.position += facingDirection * Time.deltaTime * jetSpeed;
		//If the jet goes offscreen by too much, just destroy it
		if (transform.position.x <= absoluteLeft)
		{
			GetComponent<Scorable>().scoreValue = 0;
			Destroy(gameObject);
		}
	}

	void Fire()
	{
		GameObject tempBomb = (GameObject)Instantiate(bombPrefab, weaponLaunchLocation.position, Quaternion.identity);
		tempBomb.rigidbody.AddForce(aimingDirection * bombForce);		
	}

	
}
