using UnityEngine;
using System.Collections;

public class LinePath : BasePath { //class for line movement of insects

	private float bottomBound; //bottom bound of screen

	public LinePath(float leftBound, float rightBound, Vector3 startPoint) : base(leftBound, rightBound, startPoint) {}

	public LinePath(float leftBound, float rightBound, BasePath other) : base(leftBound, rightBound, other) {}

	//get next point of path depending on current speed and position
	public override Vector3 getNextPosition (float speed, Vector3 curentPosition) {
		if (!isInited) { //init path values
			startPosition = curentPosition;
			bottomBound = Camera.main.ScreenToWorldPoint(Vector3.zero).y;     
			isInited = true;
		}
		//get new point in line
		float y = curentPosition.y - speed; 
		float yShift = (startPosition.y-curentPosition.y)/(bottomBound-startPosition.y);
		float xShift = (rightBound-startPosition.x) + leftBound;
		float x = startPosition.x + yShift*(args.a1 - xShift);
		return new Vector3(x, y, 0);
	}

	//get arguments for path function
	public override Arguments getArgs () {
		return new Arguments(leftBound + Random.value * (rightBound - leftBound));
	}
}
