using UnityEngine;
using System.Collections;

public class leftMergeTouched : MonoBehaviour {

	//Change plank direction forward
	void OnTriggerEnter2D (Collider2D collider){
		PlankMovement.direction = true;
	}
}
