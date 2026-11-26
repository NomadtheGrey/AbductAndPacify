using UnityEngine;
using System.Collections;

public class BombSpawnPoint : MonoBehaviour {

	public GameObject UFOBombPrefab;
	public GameObject UFOLaserPrefab;
	public Transform UFOBombPosition;

	public float lateralForce = 100;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {

		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			GameObject tempBomb = (GameObject)Instantiate(UFOBombPrefab,transform.position,Quaternion.identity);
			tempBomb.rigidbody.AddForce(new Vector3(lateralForce, 0, 0));
		}
		if (Input.GetKeyUp(KeyCode.Space))
		{
			GameObject tempLaser = (GameObject)Instantiate(UFOLaserPrefab, transform.position, Quaternion.identity);
			Destroy(tempLaser, 5);
		}
	}
}
