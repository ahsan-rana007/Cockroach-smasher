using UnityEngine;
using System.Collections;

public class Fly : Beetle { //used for fly insects

	// Use this for initialization
	void Start () {
	}

	public override void Move(float speed, BasePath path, GameController gameController) {
		base.Move(speed, path, gameController);
		animator.speed = 1f; //animation speed always constant for flies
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

	//check if insect already not visible and remove it from memory
	public override void CheckOutOfScreen() {
		if (transform.position.y < gameController.viewBounds.bottom - 2f) {
			canMove = false;
			gameController.DecreaseInsectsCount();
			gameController.DecreaseFliesCount();
			Destroy(this.gameObject);
		}
	}

	//called when player tap on insect
	public override void Smash(int sortingOrder) {
		gameController.DecreaseFliesCount();
		base.Smash(sortingOrder);
	}


}
