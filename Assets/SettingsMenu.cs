using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour {

	public GameObject settingsPanel;
	public GameObject resetScorePanel;

	public void ShowSettings()
	{
		settingsPanel.SetActive (true);
	}

	public void HideSettings()
	{
		settingsPanel.SetActive (false);
	}

	public void ShowResetScore()
	{
		resetScorePanel.SetActive (true);
	}

	public void HideResetScore()
	{
		resetScorePanel.SetActive (false);
	}
}
