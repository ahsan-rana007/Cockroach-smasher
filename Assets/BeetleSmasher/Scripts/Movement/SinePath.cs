using UnityEngine;
using System.Collections;

public class SinePath : BasePath { //class for sine wave movement of insects

	public SinePath(float leftBound, float rightBound, Vector3 startPoint) : base(leftBound, rightBound, startPoint) {}

	public SinePath(float leftBound, float rightBound, BasePath other) : base(leftBound, rightBound, other) {}

	//get next point of path depending on current speed and position
	public override Vector3 getNextPosition (float speed, Vector3 curentPosition) {
		if (!isInited) {//init path values
			startPosition = curentPosition;
			isInited = true;
		}
		//get new point using Sinus function
		float y = curentPosition.y - speed;
		float x = startPosition.x + args.a3 * args.a1 * (float) Mathf.Sin((Mathf.PI/args.a2)*curentPosition.y);
		return new Vector3(x, y, 0);
	}

	//get arguments for path function
	public override Arguments getArgs () {
		float ra2 = Random.Range(0f, 2f)+2f;
		int ra3 = Random.Range(0, 2) == 1 ? 1 : -1;
		if (rightBound-startPosition.x > startPosition.x-leftBound)
			return new Arguments((startPosition.x-leftBound)*Random.value, ra2, ra3);
		else
			return new Arguments((rightBound-startPosition.x)*Random.value, ra2, ra3);
	}
}
