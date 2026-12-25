using UnityEngine;
using System.Collections;

public class PowerBeetle : Beetle { //used for big insects

	public int lives = 3; //how many times player should tap to kill this insect
	public AudioClip smashClip; //smash sound

	// Use this for initialization
	void Start () {
	}
	
	// Update is called once per frame
	void Update () {
		if (!canMove || gameController.isPaused())
			return; 
		MoveToPosition();
		RotateToDirection();
		CheckCakeEaten();
		CheckOutOfScreen();
	}

	//called when player tap on insect
	public override void Smash(int sortingOrder) {
		lives--;
		if (lives <= 0) {
			GetComponent<AudioSource>().clip = smashClip;
			base.Smash(sortingOrder);
		} else { //play tap sound
			if (PlayerPrefs.GetInt("sound", 1) == 1) {
				GetComponent<AudioSource>().Play();
			}
		}
	}
}
