using UnityEngine;
using System.Collections;

public class Hornet : Beetle { //used for hornet/bee insects

	// Use this for initialization
	void Start () {
	
	}

	public override void Move(float speed, BasePath path, GameController gameController) {
		base.Move(speed, path, gameController);
		animator.speed = 1f; //animation speed always constant for bees
	}
	
	// Update is called once per frame
	void Update () {
		if (!canMove || gameController.isPaused())
			return; 
		MoveToPosition();
		RotateToDirection();
		CheckOutOfScreen();
	}

	//check if insect already not visible and remove it from memory
	public override void CheckOutOfScreen() {
		if (transform.position.y < gameController.viewBounds.bottom - 2f) {
			canMove = false;
			gameController.DecreaseHornetsCount();
			Destroy(this.gameObject);
		}
	}

	//called when player tap on insect
	public override void Smash(int sortingOrder) {
		gameController.DecreaseHornetsCount();
		base.Smash(sortingOrder);
	}
}
