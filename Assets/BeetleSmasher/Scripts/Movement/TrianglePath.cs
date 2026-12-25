using UnityEngine;
using System.Collections;

public class TrianglePath : BasePath { //class for zigzag movement of insects

	public TrianglePath(float leftBound, float rightBound, Vector3 startPoint) : base(leftBound, rightBound, startPoint) {}

	public TrianglePath(float leftBound, float rightBound, BasePath other) : base(leftBound, rightBound, other) {}

	//get next point of path depending on current speed and position
	public override Vector3 getNextPosition (float speed, Vector3 curentPosition) {
		if (!isInited) {
			startPosition = curentPosition;
			isInited = true;
		}
		//get new point using triangular function
		float y = curentPosition.y - speed;
		float x = startPosition.x + (float)(2*args.a1/Mathf.PI * Mathf.Asin((Mathf.Sin((2*Mathf.PI/args.a2)*y))));
		return new Vector3(x, y, 0);
	}

	//get arguments for path function
	public override Arguments getArgs () {
		float ra2 = Random.Range(0f, 2f)+2f;
		if (rightBound-startPosition.x > startPosition.x-leftBound)
			return new Arguments((startPosition.x-leftBound)*Random.value*1.2f, ra2);
		else
			return new Arguments((rightBound-startPosition.x)*Random.value*1.2f, ra2);
	}
}
