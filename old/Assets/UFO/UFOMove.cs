using UnityEngine;
using System.Collections;

public class UFOMove : MonoBehaviour {

    public float moveSpeed = 10.0f;
    public float groundLevel;
    public float skyLevel;
    public GameObject ground;
    public float cameraOffsetLeft;
    public float cameraOffsetRight;
    public GameObject camera;
    public float horizontalCameraDifference;
    public float absoluteLeft;
	// Use this for initialization
	void Start () {
        absoluteLeft = camera.transform.position.x + cameraOffsetLeft;
	}
	
	// Update is called once per frame
	void Update () {
		//move left
		if (Input.GetAxis("Horizontal") < 0)		
		{
            horizontalCameraDifference = gameObject.transform.position.x - camera.transform.position.x;                        
			gameObject.transform.position += Input.GetAxis("Horizontal") * Vector3.right * Time.deltaTime * moveSpeed;
            
            if (horizontalCameraDifference < cameraOffsetLeft)
            {
                camera.transform.position = new Vector3(gameObject.transform.position.x - cameraOffsetLeft, camera.transform.position.y, camera.transform.position.z);
            }
            if (gameObject.transform.position.x <= absoluteLeft)
            {
                gameObject.transform.position = new Vector3(absoluteLeft,gameObject.transform.position.y,gameObject.transform.position.z);
            }
		}
        //move right
        if (Input.GetAxis("Horizontal") > 0)
        {
            horizontalCameraDifference = gameObject.transform.position.x - camera.transform.position.x;                        
            //gameObject.transform.position = new Vector3(gameObject.transform.position.x, groundLevel, gameObject.transform.position.z);            
            gameObject.transform.position += Input.GetAxis("Horizontal") * Vector3.right * Time.deltaTime * moveSpeed;
            if (horizontalCameraDifference > cameraOffsetRight)
            {
                camera.transform.position = new Vector3(gameObject.transform.position.x, camera.transform.position.y, camera.transform.position.z);
            }
        }
        if (Input.GetAxis("Vertical") < 0)
        {
            gameObject.transform.position += Input.GetAxis("Vertical") * Vector3.up * Time.deltaTime * moveSpeed;
            if (gameObject.transform.position.y <= groundLevel)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,groundLevel,gameObject.transform.position.z);
            }
            
        }
        if (Input.GetAxis("Vertical") > 0)
        {
            gameObject.transform.position += Input.GetAxis("Vertical") * Vector3.up * Time.deltaTime * moveSpeed;
            if (gameObject.transform.position.y >= skyLevel)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x, skyLevel, gameObject.transform.position.z);
            }
            
        }

	}
}
