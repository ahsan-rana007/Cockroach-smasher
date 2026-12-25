using UnityEngine;
using System.Collections;

public class Beetle : MonoBehaviour { //base insect object

	public int reward = 1; //how many score points player earn when smash it
	public Animator animator; //animation container of insect
	public float moveSpeed = 0.03f; //current moving speed
	protected BasePath movePath = null; //path to move on
	protected const float smoothMoveTime = 30f; //value to smooth movement
	protected const float smoothRotationTime = 20f; //value to smooth rotation
	protected Vector3 movePosition; //target position to move
	protected bool canMove = false; //is insect can move now or not
	protected bool hungry = true; //is insect can eat cake or not
	protected GameController gameController; //main game class

	// Use this for initialization
	void Start () {
	}

	//call it to init insect and start move
	public virtual void Move(float speed, BasePath path, GameController gameController) {
		this.moveSpeed = speed;
		this.movePath = path;
		this.gameController = gameController;
		animator.speed = moveSpeed * 33f;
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
	public virtual void MoveToPosition() {
		movePosition = movePath.getNextPosition(moveSpeed, transform.position);	
		transform.position = Vector3.Lerp(transform.position, movePosition, smoothMoveTime * Time.deltaTime);
	}

	//check if insect already not visible and remove it from memory
	public virtual void CheckOutOfScreen() {
		if (transform.position.y < gameController.viewBounds.bottom - 2f) {
			canMove = false;
			gameController.DecreaseInsectsCount();
			Destroy(this.gameObject);
		}
	}
	
	//smooth rotation of insect to target position
	protected void RotateToDirection() {
		Vector3 moveDirection = (movePosition - transform.position).normalized;
		if (moveDirection != Vector3.zero) {
			float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
			transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.AngleAxis(angle, Vector3.forward), 
			                                     smoothRotationTime*Time.deltaTime);
		}
	}

	//check if insect position is lower than cake position (cake eaten, player looses 1 life)
	protected void CheckCakeEaten() {
		if (!hungry)
			return;
		if (transform.position.y < gameController.cakePosition.position.y) {
			hungry = false;
			gameController.DecreaseLife();
		}
	}

	//called when player tap on insect
	public virtual void Smash(int sortingOrder) {
		if (PlayerPrefs.GetInt("sound", 1) == 1) { //play smash sound if enabled
			GetComponent<AudioSource>().Play();
		}
		GetComponent<Collider2D>().enabled = false;
		GetComponentInChildren<SpriteRenderer>().sortingOrder = sortingOrder;
		animator.speed = 1;
		animator.SetTrigger("smashed");
		canMove = false;
		gameObject.tag = "Smashed";
		gameController.AddScore(reward); 
	}

	//destroy insect object from memory
	public void DestroySelf() {
		animator.SetTrigger("hide");
		Destroy(this.gameObject, 3f);
	}
}
