using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ScoreManage : MonoBehaviour {

	public Text highScore;
	public Text score;
	
	void Start()
	{
		if (highScore != null)
			highScore.text = Score.highScore.ToString();
		if (score != null)
			score.text = Score.score.ToString();
	}

	/*public void ResetHighScore(Object obj)
	{
		PlayerPrefs.SetInt ("highScore", 0);
		GameObject go = obj as GameObject;
		go.SetActive (false);
		GetHighScore (highScore);
	}

	public void GetHighScore(Object obj)
	{
		Text t = obj as Text;
		t.text = PlayerPrefs.GetInt ("highScore").ToString ();
	}*/

	/*public void GetScore(Object obj)
	{
		Text t = obj as Text;
		t.text = Score.score.ToString();
	}*/

	public void RefreshScoreText()
	{
		score.text = Score.score.ToString();
	}

	void OnDestroy(){
		PlayerPrefs.SetInt ("highScore", Score.highScore);
		PlayerPrefs.SetInt ("score", Score.score);
	}

}
