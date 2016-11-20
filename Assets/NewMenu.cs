using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class NewMenu : MonoBehaviour {

	public GameObject imgLoading;
	public Slider progressBar;
	private AsyncOperation async;

	public void LoadLevel(int level){
		//imgLoading.SetActive (true);
		Application.LoadLevel(level);
	}

	public void Exit(){
		Application.Quit ();
	}

	public void LoadLevelAsync(int level){
		imgLoading.SetActive (true);
		StartCoroutine (LoadLevelWithBar (level));
	}

	IEnumerator LoadLevelWithBar(int level){
		async = Application.LoadLevelAsync (level);
		while (!async.isDone)
		{
			progressBar.value = async.progress;
			yield return null;
		}
	}



}
