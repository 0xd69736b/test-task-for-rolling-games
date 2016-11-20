using UnityEngine;
using System.Collections;

public class Instantiation : MonoBehaviour {

	public GameObject gameObject;

	public GameObject CreatePlank(Vector3 pos, Vector3 size)
	{
		GameObject go = Instantiate (gameObject, pos, Quaternion.identity) as GameObject;
		go.transform.localScale = size;
		return go;
	}

}
