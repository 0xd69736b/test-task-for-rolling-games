using UnityEngine;
using System.Collections;

public class Score : MonoBehaviour {

	public static int score;
	public static int highScore;

	static public void AddScore10()
	{
		score += 10;
		if (score > highScore)
			highScore = score;
	}

	static public void AddScore1(){
		score++;
		if (score > highScore)
			highScore = score;
	}

	public static void Init()
	{
		score = 0;
		highScore = PlayerPrefs.GetInt ("highScore", 0);
	}

	/*void Start () {
		score = 0;
		highScore = PlayerPrefs.GetInt ("highScore", 0);
	}*/

	/*void OnDestroy(){
		PlayerPrefs.SetInt ("highScore", highScore);
		PlayerPrefs.SetInt ("score", score);
	}*/

	// Update is called once per frame
	/*void Update () {
		text.text = "Score: " + score + "\nHighScore: " + highScore;
	}*/
}
