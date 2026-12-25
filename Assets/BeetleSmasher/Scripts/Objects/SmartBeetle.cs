using UnityEngine;
using System.Collections;

public class SmartBeetle : Beetle { //used for red insects (moves randomly)

	private float lerpTime = 10f; //time of lerp between moving points
	private float currentLerpTime;
	private int easeID = 0; //id of ease function used for thi insect
	private Vector3 lastPosition = Vector3.zero;
	private float animationMultiplier = 60f; //multiplier for move animation

	// Use this for initialization
	void Start () {
	}

	public override void Move(float speed, BasePath path, GameController gameController) {
		this.moveSpeed = speed;
		this.movePath = path;
		this.gameController = gameController;
		animator.speed = 0f;
		movePosition = movePath.getNextPosition(0f, transform.position);	
		easeID = Random.Range(0, 4); //get random ease function id
		canMove = true;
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
	

	//smooth move insect to target position
	public override void MoveToPosition() {
		currentLerpTime += Time.deltaTime;
		if (currentLerpTime > lerpTime) {
			currentLerpTime = lerpTime;
		}
		float t = currentLerpTime / lerpTime;

		t = getEaseFunction(easeID, t); //get ease value
		//move insect to target point if it's not achieved
		if (Vector3.Distance(transform.position, movePosition) >= 0.05f) {
			transform.position = Vector3.Lerp(transform.position, movePosition, t);
		} else { //get new move point
			movePosition = movePath.getNextPosition(moveSpeed, transform.position);	
			currentLerpTime = 0f;
		}
		animator.speed = (transform.position - lastPosition).magnitude * animationMultiplier; //change animation speed according to moving speed
		lastPosition = transform.position;
	}

	float getEaseFunction(int id, float value) {
		switch (id) {
			case 0: return (1f - Mathf.Cos(value * Mathf.PI * 0.5f)); //ease in
			case 1: return Mathf.Sin(value * Mathf.PI * 0.5f); //ease out
			case 2: return value * value; //square
			case 3: return value*value * (3f - 2f*value); //smoothstep
			default: goto case 0;
		}
	}
}
