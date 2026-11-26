using UnityEngine;
using System.Collections;

public class PanicPerson : MonoBehaviour {

    public Vector3 currentDirection;
    public int speed;
    public float minPanicDuration;
    public float maxPanicDuration;

    public float curPanicDuration;

    public float panicElapsed;

	// Use this for initialization
	void Start () {
        EstablishDirection();
	}

    private void EstablishDirection()
    {
        int randomDir = Random.Range(0, 1);
        if (randomDir == 0)
        {
            currentDirection = Vector3.left;
            return;
        }
        currentDirection = Vector3.right;
    }
	
	// Update is called once per frame
	void Update () {
        panicElapsed += Time.deltaTime;
        if (panicElapsed >= curPanicDuration)
        {
            currentDirection *= -1;
            panicElapsed = 0;
            EstablishPanicDuration();
        }
        transform.position += speed * currentDirection * Time.deltaTime;
	}

    private void EstablishPanicDuration()
    {
        curPanicDuration = Random.Range(minPanicDuration, maxPanicDuration);
    }
}
