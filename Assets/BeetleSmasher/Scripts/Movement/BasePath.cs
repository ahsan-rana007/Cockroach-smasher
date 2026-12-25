using UnityEngine;
using System.Collections;

public abstract class BasePath { //base class for insects movement
	
	public float leftBound, rightBound; //bounds of path
	public Arguments args = null; //arguments for path function
	public Vector3 startPosition; //first point for path
	protected bool isInited = false;

	public BasePath(float leftBound, float rightBound, Vector3 startPosition) {
		this.leftBound = leftBound;
		this.rightBound = rightBound;
		this.startPosition = startPosition;
		args = getArgs();
	}

	public BasePath(float leftBound, float rightBound, BasePath other) {
		this.leftBound = other.leftBound;
		this.rightBound = other.rightBound;
		this.args = other.args;
	}

	//get next point of path depending on current speed and position
	public abstract Vector3 getNextPosition(float speed, Vector3 curentPosition);

	//get arguments for path function
	public abstract Arguments getArgs();

}
