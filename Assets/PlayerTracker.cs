using UnityEngine;
using System.Collections;

public class PlayerTracker : MonoBehaviour {

	float offsetY;
	public static bool firstStart;

	void Start () {
		GameObject plank_go = GameObject.FindGameObjectWithTag("Plank");
		if (plank_go == null) {
			Debug.LogError("Game object with tag Plank no found");
			return;
		}
		offsetY = transform.position.y - plank_go.transform.position.y;
		firstStart = true;
	}
	
	void Update () {
		if (!firstStart) {
			GameObject plank_go = GameObject.FindGameObjectWithTag ("Plank");
			GameObject bg_go = GameObject.Find ("_BG");
			if (plank_go != null) {
				Vector3 position = transform.position;
				position.y = plank_go.transform.position.y + offsetY;
				transform.position = position;
			}
			if (bg_go != null) {
				Vector3 position = bg_go.transform.position;
				position.y = plank_go.transform.position.y + offsetY;
				bg_go.transform.position = position;
			}
		}
	}
}
