using UnityEngine;
using System.Collections;

public class Arguments { //arguments for path functions
	
	public float a1 = 0; //first argument
	public float a2 = 0; //second argument
	public int a3 = 0; //third argument
	
	public Arguments(float arg1) {
		this.a1 = arg1;
	}
	
	public Arguments(float arg1, float arg2) {
		this.a1 = arg1;
		this.a2 = arg2;
	}

	public Arguments(float arg1, float arg2, int arg3) {
		this.a1 = arg1;
		this.a2 = arg2;
		this.a3 = arg3;
	}
}
