using UnityEngine;
using System.Collections;

public class RandomPath : BasePath { //class for random movement of insects

	public RandomPath(float leftBound, float rightBound, Vector3 startPoint) : base(leftBound, rightBound, startPoint) {}

	//get next point of path depending on current speed and position
	public override Vector3 getNextPosition (float speed, Vector3 curentPosition) {
		if (!isInited) { //init path values
			startPosition = curentPosition;
			isInited = true;
		}
		//get new random point in screen bounds
		float y = curentPosition.y - args.a1;
		float x = leftBound + Random.value * (rightBound - leftBound);
		return new Vector3(x, y, 0);
	}

	//get arguments for path function
	public override Arguments getArgs () {
		float bottomBound = Camera.main.ScreenToWorldPoint(Vector3.zero).y; 
		int pointsCount = Random.Range(0, 10) + 3;
		float arg1 = Mathf.Abs(bottomBound - startPosition.y)/(pointsCount-1); //vertical step
		return new Arguments(arg1);
	}
}
