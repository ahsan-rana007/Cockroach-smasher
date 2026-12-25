using UnityEngine;
using System.Collections;

public class SquarePath : BasePath { //class for square wave movement of insects

	private float nextY; //stores next vertical value in movement
	private bool directionChanged = false; //check if direction already changed
	private bool moveLeft = false; //check if insect moves left or right 
	
	public SquarePath(float leftBound, float rightBound, Vector3 startPoint) : base(leftBound, rightBound, startPoint) {}

	public SquarePath(float leftBound, float rightBound, BasePath other) : base(leftBound, rightBound, other) {}

	//get next point of path depending on current speed and position
	public override Vector3 getNextPosition (float speed, Vector3 curentPosition) {
		if (!isInited) { //init path values
			startPosition = curentPosition;
			nextY = curentPosition.y - args.a2;
			isInited = true;
		}
		float x = curentPosition.x, y = curentPosition.y;
		if (y > nextY && !directionChanged) { //it's time to move down
			y = y - speed;
		} else if (!directionChanged) { //change current direction if not changed
			directionChanged = true;
			if (moveLeft) 
				moveLeft = false;
			else
				moveLeft = true;
		}
		if (directionChanged && moveLeft && x > startPosition.x - args.a1) //move left
			x = x - speed;
		else if (directionChanged && !moveLeft && x < startPosition.x + args.a1) //move right
			x = x + speed;
		else if (directionChanged && moveLeft && x <= startPosition.x - args.a1) { //change next y value
			nextY = y - args.a2;
			directionChanged = false;
		} else if (directionChanged && !moveLeft && x >= startPosition.x + args.a1) { //change next y value
			nextY = y - args.a2;
			directionChanged = false;
		}
		return new Vector3(x, y, 0);
	}

	//get arguments for path function
	public override Arguments getArgs () {
		float ra2 = Random.Range(0.5f, 2f)+0.5f;
		if (rightBound-startPosition.x > startPosition.x-leftBound)
			return new Arguments((startPosition.x-leftBound)*Random.value, ra2);
		else
			return new Arguments((rightBound-startPosition.x)*Random.value, ra2);
	}
}
