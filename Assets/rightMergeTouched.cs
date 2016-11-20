using UnityEngine;
using System.Collections;

public class rightMergeTouched : MonoBehaviour {

	//Change plank direction backward
	void OnTriggerEnter2D (Collider2D collider){
		PlankMovement.direction = false;
	}
}
