using UnityEngine;
using System.Collections;

public class AddUnits : MonoBehaviour {

    public GameObject alienSoldier;
    public GameObject alienTank;
    public GameObject alienFlier;

    public int alienSoldierCost;
    public int alienTankCost;
    public int alienFlierCost;

    public float spawnY;
    public Vector3 spawnVector;

    public Score scoreToUse;

	// Use this for initialization
	void Start () {
	    
	}
	
	// Update is called once per frame
	void Update () {
        spawnVector = new Vector3(transform.position.x, spawnY, transform.position.z);
	}

    void OnGUI()
    {
        if (GUI.Button(new Rect(200, 10, 40, 40), "Alien Soldier"))
        {
            if (scoreToUse.score - alienSoldierCost > 0)
            {
                Instantiate(alienSoldier, spawnVector, Quaternion.identity);
                scoreToUse.score -= alienSoldierCost;
            }
        }
        if (GUI.Button(new Rect(260, 10, 40, 40), "Alien Tank"))
            Instantiate(alienTank, spawnVector, Quaternion.identity);
        if (GUI.Button(new Rect(320, 10, 40, 40), "Alien Flyer"))
            Instantiate(alienFlier, spawnVector, Quaternion.identity);
        //if(GUI.Button(new Rect(300,10,40,40),""))
    }
}
