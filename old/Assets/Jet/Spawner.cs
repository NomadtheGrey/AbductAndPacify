using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour {

	public GameObject jetPrefab;
	public float yMin;
	public float yMax;
    public float xMin;
    public float xMax;
	public float intervalMin;
	public float intervalMax;
	public float intervalCur;

	public float elapsed;
	float vertExtent;
	float horzExtent;
    public bool isGrounded;
    public Transform groundPosition;

    public Vector3 centerCollider;
    public float extentsY;
    public float _heightOffset;

	// Use this for initialization
	void Start () {
		vertExtent = Camera.main.camera.orthographicSize;
		horzExtent = Camera.main.camera.orthographicSize * Screen.width / Screen.height;
		
	}
	
	// Update is called once per frame
	void Update () {
		elapsed += Time.deltaTime;
		if (elapsed >= intervalCur)
		{
            float spawnX = Random.Range(xMin, xMax);
            float spawnY = Random.Range(yMin,yMax);
            

			//UFOMove ufoInfo = GameObject.FindObjectOfType<UFOMove>();
            spawnX += transform.position.x;
            spawnY += transform.position.y;
            if (isGrounded)
            {
                spawnY = groundPosition.position.y;
            }
            if (gameObject.name == "TankSpawner")
                Debug.Log("spawnX: " + spawnX + " spawnY: " + spawnY);
			GameObject tempSpawnedObject;
			tempSpawnedObject= (GameObject)Instantiate(jetPrefab, new Vector3(spawnX,spawnY,transform.position.z), Quaternion.identity);
			GetNewInterval();
			elapsed = 0;
		}
	}

	void GetNewInterval()
	{
		intervalCur = Random.Range(intervalMin, intervalMax);
	}
}
