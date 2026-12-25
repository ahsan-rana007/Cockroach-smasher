using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour {

	public CanvasGroup mainPanel, loadingPanel; //menu panels
	public Image sounButtonCrossImage; //cross image to show that sound disabled
	public AudioSource clickSound;

	// Use this for initialization
	void Start () {
		if (PlayerPrefs.GetInt("sound", 1) == 1) { //play menu music if sound enabled
			GetComponent<AudioSource>().Play();
		} else { //if sound disabled
			sounButtonCrossImage.enabled = true; //show cross image
		}
	}

	//called when play button clicked
	public void PlayButtonEvent() {
		if (PlayerPrefs.GetInt("sound", 1) == 1) 
			clickSound.Play();
		//show loading screen and start the game
		StartCoroutine(StartGame());
	}

	IEnumerator StartGame() {
		mainPanel.blocksRaycasts = false;
		mainPanel.GetComponent<Animation>()["hide_panel"].speed = 1.5f;
		mainPanel.GetComponent<Animation>().Play("hide_panel");
		loadingPanel.gameObject.SetActive(true);
		mainPanel.GetComponent<Animation>()["show_panel"].speed = 1.5f;
		loadingPanel.GetComponent<Animation>().Play("show_panel");
		yield return new WaitForSeconds(loadingPanel.GetComponent<Animation>()["show_panel"].length);
		Application.LoadLevel(1);
	}

	//exit from game
	public void ExitButtonEvent() {
		Application.Quit();
	}


	//enable/disable sound effects and music
	public void SoundButtonEvent() {
		if (PlayerPrefs.GetInt("sound", 1) == 1) {
			PlayerPrefs.SetInt("sound", 0);
			sounButtonCrossImage.enabled = true;
			GetComponent<AudioSource>().Pause();
		} else {
			PlayerPrefs.SetInt("sound", 1);
			sounButtonCrossImage.enabled = false;
			GetComponent<AudioSource>().Play();
			clickSound.Play();
		}
	}
}
