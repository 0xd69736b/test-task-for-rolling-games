using UnityEngine;
using System.Collections;

public class PlankMovement : MonoBehaviour {

	Vector3 velocity = Vector3.zero;
	public float acceleration;
	public static bool direction = true;

	// Use this for initialization
	void Start () {
	}


	void Update () {

	}	

	void FixedUpdate(){

		//----------
		//plank movement
		if (direction) {
			//multiply acceleration on Time.deltaTime to add innertion effect
			velocity.x += acceleration;
			velocity = Vector3.ClampMagnitude(velocity, acceleration);
		} else {
			//multiply acceleration on Time.deltaTime to add innertion effect
			velocity.x -= acceleration;
			velocity = Vector3.ClampMagnitude(velocity, acceleration);
		}
		transform.position += velocity * acceleration * Time.deltaTime;
		//end plank movement
		//-----------
	}



}
