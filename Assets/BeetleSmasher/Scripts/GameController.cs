using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameController : MonoBehaviour {

	public enum GameState {
		Playing, Paused, GameOver
	}
	public GameObject[] insectPrefabs; //insects objects
	public GameObject[] cakePieces; //cake pieces objects
	public Transform cakePosition; //position to determine border of cake
	public float minWaveSpeed = 0.03f; //minimum move speed of insects
	public float maxWaveSpeed = 0.5f; //maximum move speed of insects
	public int maxInsectsInRow = 10; //maximum count of insects in wave
	public float waveDelay = 3f; //delay between waves in seconds
	public CanvasGroup pausePanel, gameOverPanel, loadingPanel; //ui panels
	public Text levelLabel, scoreLabel; //text labels
	public RectTransform closeAdButton;
	public AudioSource clickSound, eatSound, levelUpSound, ouchSound, 
					   gamOverSound, flySound, hornetSound; //ingame sounds
	private GameState gameState = GameState.Playing; //current game state
	public ViewBounds viewBounds = new ViewBounds(); //camera bounds
	private int lives = 3; //player lives depending on cake pieces count
	private int level = 1; //current difficulty level
	private int score = 0; //earned score
	private int insectsCount = 0; //count of insects on scene that can be smashed 
	private int smashedCount = 0; //count of smashed insects on scene 
	private int flyCount = 0; //count of flies on scene 
	private int hornetCount = 0; //count of hornets on scene 
	private const int scoreToNextLevel = 50; //count of score needed to increase level

	void Start () {
		lives = cakePieces.Length;
		//save screen bounds
		viewBounds.left = Camera.main.ScreenToWorldPoint(Vector3.zero).x;
		viewBounds.right = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x;
		viewBounds.top = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height, 0)).y;
		viewBounds.bottom = Camera.main.ScreenToWorldPoint(Vector3.zero).y;
		StartCoroutine(GenerateWave(0f)); //create new insects wave
	}

	// Update is called once per frame
	void Update () {
		if (gameState != GameState.Playing)
			return;
		#if UNITY_EDITOR || UNITY_WEBPLAYER || UNITY_WEBGL
		if (Input.GetMouseButtonDown(0)) {
			OnScreenTouch(Input.mousePosition);
		}
		#elif UNITY_IPHONE || UNITY_ANDROID || UNITY_WP8
		foreach (Touch touch in Input.touches) {
			if (touch.phase == TouchPhase.Began) {
				OnScreenTouch(touch.position);
			}
		}
		#endif
	}

	//called when player click/tap on screen
	void OnScreenTouch(Vector3 touchPosition) {
		RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(touchPosition), Vector2.zero);
		if (hit.collider != null) {
			if (hit.collider.tag == "Beetle") { //if tapped object is beetle - smash it
				hit.collider.GetComponent<Beetle>().Smash(smashedCount+1);
			} else if (hit.collider.tag == "Hornet") { //if tapped object is hornet/bee - player looses
				if (PlayerPrefs.GetInt("sound", 1) == 1)
					ouchSound.Play();
				Camera.main.GetComponent<Animation>().Play("camera_shake");
				OnGameOver(1f);
			}
		}
	}

	//create insect object on scene with given parameters
	void CreateInsect(Vector3 position, int typeID, float moveSpeed, BasePath movePath) {
		position.z = 0; //not used for 2D
		GameObject insectObject = Instantiate(insectPrefabs[typeID], position, Quaternion.identity) as GameObject;
		if (typeID != 1) //if it's not smart beetle use given path
			insectObject.GetComponent<Beetle>().Move(moveSpeed, movePath, this);
		else //if it's smart beetle use random path
			insectObject.GetComponent<Beetle>().Move(moveSpeed, new RandomPath(viewBounds.left, viewBounds.right, 
			                                                                   position), this);
		if (typeID != 4) //it's not a hornet
			insectsCount++;
		else
			IncreaseHornetsCount();
		if (typeID == 3) //it's a fly
			IncreaseFliesCount();
	}

	private float xShift = 1.5f; //horizontal space between insects in wave
	private float yShift = 1.5f; //vertical space between insects in wave
	//creates new random wave of insects
	IEnumerator GenerateWave(float delay) {
		yield return new WaitForSeconds(delay);
		float speed = Mathf.Min(minWaveSpeed + level / 100f, maxWaveSpeed); //calculate insects speed depending on current level
		int pathType = Random.Range(0, 4); //get random type of path
		int waveType = Random.Range(0, 7); //get random type of wave
		switch (waveType) {
			case 0: // row of beetles 1..10
				int rCount = Random.Range(0, maxInsectsInRow) + 1;
				float xPos = viewBounds.left + Random.value * (viewBounds.right - viewBounds.left);
				BasePath path = getPath(pathType, new Vector3(xPos, viewBounds.top + 1f));
				for (int i = 0; i < rCount; i++) {
					float yPos = viewBounds.top + yShift * i + 1f;
					CreateInsect(new Vector3(xPos, yPos), 0, speed, path);
				}
				break;
			case 1: // row of beetles 2..10 with bee/fly
				rCount = Random.Range(1, maxInsectsInRow) + 1;
				int cheat_index = Random.Range(0, rCount);
				xPos = viewBounds.left + Random.value * (viewBounds.right - viewBounds.left);
				path = getPath(pathType, new Vector3(xPos, viewBounds.top));
				for (int i = 0; i < rCount; i++) {
					float yPos = viewBounds.top + yShift * i + 1f;
					if (i != cheat_index)
						CreateInsect(new Vector3(xPos, yPos), 0, speed, path);
					else
						CreateInsect(new Vector3(xPos, yPos), randomID(new int[] { 3, 4 }), speed, path);
				}
				break;
			case 2: // big beetle
				xPos = viewBounds.left + 0.5f + Random.value * (viewBounds.right - viewBounds.left - 0.5f);
				path = getPath(pathType, new Vector3(xPos, viewBounds.top + 2f));
				CreateInsect(new Vector3(xPos, viewBounds.top + 2f), 2, speed, path);
				break;
			case 3: // beetle with 2 guardians
				xPos = viewBounds.left + xShift + Random.value * (viewBounds.right - viewBounds.left - 2*xShift);
				int sign = 1;
				if (viewBounds.right-xPos > xPos-viewBounds.left)
					sign = -1;
				else
					sign = 1;
				path = getPath(pathType, new Vector3(xPos, viewBounds.top + 1f));
				CreateInsect(new Vector3(xPos+sign*xShift, viewBounds.top + 1f), randomID(new int[] { 0, 1, 3 }), 
				             speed, path);
				CreateInsect(new Vector3(xPos, viewBounds.top + 1f), randomID(new int[] { 0, 2, 3, 4 }), 
			             	speed, getPath(pathType, path));
				CreateInsect(new Vector3(xPos-sign*xShift, viewBounds.top + 1f), randomID(new int[] { 0, 1, 3 }), 
			            	 speed, getPath(pathType, path));
				break;
			case 4: // beetle with 4 guardians
				xPos = viewBounds.left + xShift + Random.value * (viewBounds.right - viewBounds.left - 2*xShift);
				if (viewBounds.right-xPos > xPos-viewBounds.left)
					sign = -1;
				else
					sign = 1;
				path = getPath(pathType, new Vector3(xPos, viewBounds.top + 2f));
				CreateInsect(new Vector3(xPos+sign*xShift, viewBounds.top + 2f), randomID(new int[] { 0, 3, 4 }), 
				             speed, path);
				CreateInsect(new Vector3(xPos, viewBounds.top + 2f), randomID(new int[] { 0, 2, 3, 4 }), 
			             	speed, getPath(pathType, path));
				CreateInsect(new Vector3(xPos-sign*xShift, viewBounds.top + 2f), randomID(new int[] { 0, 3, 4 }), 
			             	speed, getPath(pathType, path));
				CreateInsect(new Vector3(xPos, viewBounds.top + yShift + 2f), randomID(new int[] { 0, 3 }), 
			             speed, getPath(pathType, path));
				CreateInsect(new Vector3(xPos, viewBounds.top + 1f), randomID(new int[] { 0, 3 }), 
			             speed, getPath(pathType, path));
				break;
			case 5: // row of smart beetles depends on level
				rCount = Random.Range(0, Mathf.Min(level, 8)) + 1;
				xPos = viewBounds.left + Random.value * (viewBounds.right - viewBounds.left);
				for (int i = 0; i < rCount; i++) {
					float yPos = viewBounds.top + yShift * i + 1f;
					CreateInsect(new Vector3(xPos, yPos), 1, speed, null);
				}
				break;
			case 6: // two rows of beetles
				rCount = Random.Range(0, maxInsectsInRow/2) + 1;
			 	xPos = viewBounds.left + Random.value * (viewBounds.right - viewBounds.left);
				int id = randomID(new int[] { 0, 3 });
				path = getPath(pathType, new Vector3(xPos, viewBounds.top + 1f));
				for (int i = 0; i < rCount; i++)
					CreateInsect(new Vector3(xPos, viewBounds.top + yShift * i + 1f), id, speed, path);
				path = getPath(pathType, path);
				xPos = -xPos;
				id = randomID(new int[] { 0, 3 });
				for (int i = 0; i < rCount; i++)
					CreateInsect(new Vector3(xPos, viewBounds.top + yShift * i + 1f), id, speed, path);
				break;
		}
	}

	//returns random id from array
	int randomID(int[] IDs) {
		return IDs[Random.Range(0, IDs.Length)];
	}

	//get random path with new arguments
	BasePath getPath(int type, Vector3 startPosition) {
		switch (type) {
			case 0: return new LinePath(viewBounds.left, viewBounds.right, startPosition);
			case 1: return new SinePath(viewBounds.left, viewBounds.right, startPosition);
			case 2: return new TrianglePath(viewBounds.left, viewBounds.right, startPosition);
			case 3: return new SquarePath(viewBounds.left, viewBounds.right, startPosition);
			default: goto case 0;
		}
	}

	//get random path with arguments from other path
	BasePath getPath(int type, BasePath other) {
		switch (type) {
			case 0: return new LinePath(viewBounds.left, viewBounds.right, other);
			case 1: return new SinePath(viewBounds.left, viewBounds.right, other);
			case 2: return new TrianglePath(viewBounds.left, viewBounds.right, other);
			case 3: return new SquarePath(viewBounds.left, viewBounds.right, other);
			default: goto case 0;
		}
	}

	//add score to player
	public void AddScore(int value) {
		score += value;
		scoreLabel.text = "Score " + score.ToString();
		if (score >= level * scoreToNextLevel) { //time to increase level
			level++;
			levelLabel.text = "LeveL " + level.ToString();
			if (PlayerPrefs.GetInt("sound", 1) == 1)
				levelUpSound.Play();
		}
		smashedCount++;
		DecreaseInsectsCount();
	}

	//called when insect smashed 
	public void DecreaseInsectsCount() {
		this.insectsCount--;
		if (insectsCount <= 0 && gameState != GameState.GameOver) { //create new wave if all insects smashed
			insectsCount = 0;
			ClearTable();
			StartCoroutine(GenerateWave(waveDelay));
		}
	}

	//called when fly insect created
	public void IncreaseFliesCount() {
		this.flyCount++;
		if (flyCount == 1) { //if it's first fly - play buzz sound
			if (PlayerPrefs.GetInt("sound", 1) == 1)
				flySound.Play();
		}
	}

	//called when fly smashed
	public void DecreaseFliesCount() {
		this.flyCount--;
		if (flyCount == 0) { //if it's last smashed fly - stop buzz sound
			if (PlayerPrefs.GetInt("sound", 1) == 1)
				flySound.Stop();
		}
	}

	//called when hornet/bee insect created
	public void IncreaseHornetsCount() {
		this.hornetCount++;
		if (hornetCount == 1) { //if it's first hornet - play buzz sound
			if (PlayerPrefs.GetInt("sound", 1) == 1)
				hornetSound.Play();
		}
	}

	//called when hornet/bee insect smashed
	public void DecreaseHornetsCount() {
		this.hornetCount--;
		if (hornetCount == 0) { //if it's last hornet on screen - stop buzz sound
			if (PlayerPrefs.GetInt("sound", 1) == 1)
				hornetSound.Stop();
		}
	}

	//destroy all smashed insectss
	void ClearTable() {
		GameObject[] insects = GameObject.FindGameObjectsWithTag("Smashed");
		if (insects.Length >= 10) {
			foreach (GameObject insect in insects) {
				insect.GetComponent<Beetle>().DestroySelf();
			}
			smashedCount = 0;
		}
	}

	//called when insect eats cake 
	public void DecreaseLife() {
		if (gameState == GameState.GameOver)
			return;
		lives--;
		cakePieces[lives].GetComponent<Animation>().Play("hide_cake");
		if (PlayerPrefs.GetInt("sound", 1) == 1)
			eatSound.Play();
		if (lives <= 0) { //when player lost all lives - show game over screen
			OnGameOver(1f);
		}
	}

	//called when player looses
	public void OnGameOver(float delay) {
		if (gameState == GameState.GameOver)
			return;
		gameState = GameState.GameOver;
		//save score if it's best
		if (PlayerPrefs.GetInt("highscore", 0) < score) 
			PlayerPrefs.SetInt("highscore", score);
		//show game over screen
		StartCoroutine(ShowGameOver(delay));
	}

	IEnumerator ShowGameOver(float seconds) {
		yield return new WaitForSeconds(seconds);
		Camera.main.cullingMask = ~(1 << LayerMask.NameToLayer("Insects")); //hide all insects from camera
		flySound.Stop();
		hornetSound.Stop();
		gameOverPanel.gameObject.SetActive(true);
		gameOverPanel.GetComponent<Animation>().Play("show_panel");
		if (PlayerPrefs.GetInt("sound", 1) == 1)
			gamOverSound.Play();
		yield return new WaitForSeconds(gameOverPanel.GetComponent<Animation>()["show_panel"].length);
		gameOverPanel.blocksRaycasts = true;
        AdsScript.instance.ShowInterstitialAd();
        //AdMobManager._AdMobInstance.showInterstitial();
    }

	//if the game is paused
	public bool isPaused() {
		return gameState == GameState.Paused;
	
	}

	//pause/unpause the ga,e
	public void SetPaused(bool paused) {
		if (gameState == GameState.GameOver)
			return;
		if (PlayerPrefs.GetInt("sound", 1) == 1)
			clickSound.Play();
		if (paused) {
			gameState = GameState.Paused;
			pausePanel.gameObject.SetActive(true);
			Camera.main.cullingMask = ~(1 << LayerMask.NameToLayer("Insects")); //hide all insects from camera
			if (PlayerPrefs.GetInt("sound", 1) == 1) { //pause buzz sounds
				flySound.Pause();
				hornetSound.Pause();
			}
		} else {
			Camera.main.cullingMask = -1; //show insects in camera
			gameState = GameState.Playing;
			pausePanel.gameObject.SetActive(false);
			if (PlayerPrefs.GetInt("sound", 1) == 1) { //play buzz sounds if there are flies or hornets on screen
				if (flyCount > 0)
					flySound.Pause();
				if (hornetCount > 0)
					hornetSound.Pause();
			}
		}
	}

	//start new game
	public void RestartGame() {
		gameOverPanel.gameObject.SetActive(false);
		loadingPanel.gameObject.SetActive(true);
		Application.LoadLevel(Application.loadedLevel);
	}


	//exit ti maim menu
	public void ExitGame() {
		pausePanel.gameObject.SetActive(false);
		gameOverPanel.gameObject.SetActive(false);
		loadingPanel.gameObject.SetActive(true);
		Application.LoadLevel(0);
	}
}
