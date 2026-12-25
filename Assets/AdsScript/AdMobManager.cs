using System;
using UnityEngine;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine.SceneManagement;
using ChartboostSDK;

/// <summary>
/// Happy Glass. This Project was made in August 2018. If you like the project add me on Facebook and follow me on Instagram to never miss and Update. 
/// Credit: Satyam Parkhi
/// Email: satyamparkhi@gmail.com
/// Facebook : https://www.facebook.com/satyamparkhi
/// Instagram : https://www.instagram.com/satyamparkhi/
/// Whatsapp : +91 7050225661
/// </summary>
public class AdMobManager : MonoBehaviour
{
	public static AdMobManager _AdMobInstance;
	#if UNITY_ANDROID
	string bannerAdId = "null";
	string interstitialAdId = "ca-app-pub-8113206516254307/8233008850";
	string rewardVideoAdId = "";
	#elif UNITY_IPHONE
	string bannerAdId = "ca-app-pub-3940256099942544/4411468910";
	string interstitialAdId = "ca-app-pub-8113206516254307/3763682789";
	string rewardVideoAdId = "ca-app-pub-8113206516254307/5505931877";
	#else
	string bannerAdId = "unexpected_platform";
	string interstitialAdId = "unexpected_platform";
	string rewardVideoAdId = "unexpected_platform";
	#endif



	public bool  isDebug;
	public  bool isOnTop;
	private static RewardBasedVideoAd rewardBasedVideo;
	private static BannerView bannerView;
	private static InterstitialAd interstitial ;
	// Use this for initialization

	void Awake ()
	{
		if (_AdMobInstance) {
			DestroyImmediate (gameObject);
		} else {
			DontDestroyOnLoad (gameObject);
			_AdMobInstance = this;
		}
	}

	void OnEnable() {
	// Listen to all impression-related events
	Chartboost.didFailToLoadInterstitial += didFailToLoadInterstitial;
	Chartboost.didCacheInterstitial += didCacheInterstitial;
	Chartboost.didFailToLoadRewardedVideo += didFailToLoadRewardedVideo;
	Chartboost.didCacheRewardedVideo += didCacheRewardedVideo;
	Chartboost.didCompleteRewardedVideo += didCompleteRewardedVideo;
	}

	void OnDisable() {
	// Remove event handlers
	Chartboost.didFailToLoadInterstitial -= didFailToLoadInterstitial;
	Chartboost.didCacheInterstitial -= didCacheInterstitial;
	Chartboost.didFailToLoadRewardedVideo -= didFailToLoadRewardedVideo;
	Chartboost.didCacheRewardedVideo -= didCacheRewardedVideo;
	Chartboost.didCompleteRewardedVideo -= didCompleteRewardedVideo;
	}

	void Start ()
	{
        Chartboost.setAutoCacheAds(true);
        Chartboost.cacheInterstitial(CBLocation.Default);
		//loadRewardVideo ();
		loadInterstitial ();
		//showBannerAd ();
	}	
	// Update is called once per frame
	void OnGUI ()
	{
		if (isDebug) {
			if (GUI.Button (new Rect (20, 0, 100, 60), "Load Full")) {
				loadInterstitial ();
			}
			if (GUI.Button (new Rect (20, 80, 100, 60), "Load Video")) {
				loadRewardVideo ();
			}
			if (GUI.Button (new Rect (20, 160, 100, 60), "Show Banner")) {
				showBannerAd ();
			}
			if (GUI.Button (new Rect (200, 0, 100, 60), "Show Full")) {
				showInterstitial ();
			}
			if (GUI.Button (new Rect (200, 80, 100, 60), "Show Video")) {
				showRewardVideo ();
			}
			if (GUI.Button (new Rect (200, 160, 100, 60), "Hide Banner")) {
				hideBannerAd ();
			}	
		}
	}
	void didCacheInterstitial(CBLocation location)
	{
		Debug.Log ("chartboost interstitial cache");
	}
	void didCacheRewardedVideo(CBLocation location)
	{
		Debug.Log ("chartboost rewarded video cache");
	}
	void didFailToLoadInterstitial(CBLocation location, CBImpressionError error)
	{
	Debug.Log ("fail to load chartboost interstitial"+ error);
	}
	void didFailToLoadRewardedVideo(CBLocation location, CBImpressionError error)
	{
	Debug.Log ("fail to load chartboost rewarded video"+ error);
	}
	void didCompleteRewardedVideo(CBLocation location, int reward)
	{

	}
    void onInterstitialEvent (object sender, System.EventArgs args)
	{
		print("OnAdLoaded event received.");
		// Handle the ad loaded event.
	}
	void onInterstitialCloseEvent (object sender, System.EventArgs args)
	{
		print("OnAdLoaded event received.");
		// Handle the ad loaded event.
	}

	void onBannerEvent (string eventName, string msg)
	{
		
	}

	void onRewardedVideoEvent (object sender, Reward args)
	{
		string type = args.Type;
		double amount = args.Amount;
		print("User rewarded with: " + amount.ToString() + " " + type);
        //if (Hint)
        //{
        //    for (int i = 0; i < FindObjectOfType<GameManager>().Hint.Length; i++)
        //    {
        //        FindObjectOfType<GameManager>().Hint[i].SetActive(true);
        //    }
        //    Hint = false;
        //}
    }


	public  void showBannerAd ()
	{
		if(isOnTop)
		{
			bannerView = new BannerView(bannerAdId, AdSize.Banner, AdPosition.Top);
			AdRequest request = new AdRequest.Builder().Build();
			// Load the banner with the request.
			bannerView.LoadAd(request);
		}
		else
		{
			bannerView = new BannerView(bannerAdId, AdSize.Banner, AdPosition.Bottom);
			AdRequest request = new AdRequest.Builder().Build();
			// Load the banner with the request.
			bannerView.LoadAd(request);
		}
		// Create an empty ad request.

	}
		

	public  void loadInterstitial ()
	{
		Chartboost.cacheInterstitial(CBLocation.HomeScreen);
		interstitial = new InterstitialAd(interstitialAdId);
		AdRequest request = new AdRequest.Builder().Build();
        // Register for ad events.
        interstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
        interstitial.OnAdOpening += HandleInterstitialOpened;
        interstitial.OnAdClosed += HandleInterstitialClosed;
        // Load the interstitial with the request.
        interstitial.LoadAd(request);
	}

	public  void showInterstitial ()
	{		
		if (Chartboost.hasInterstitial(CBLocation.HomeScreen)) {
			Chartboost.showInterstitial(CBLocation.HomeScreen);
		}
		else if (interstitial.IsLoaded()) 
		{            
			interstitial.Show();
			loadInterstitial ();

		}
		else
		{
			loadInterstitial ();
		}
       
    }
    [HideInInspector]
    public bool Hint;

    public  void loadRewardVideo ()
	{
		Chartboost.cacheRewardedVideo(CBLocation.MainMenu);

		rewardBasedVideo = RewardBasedVideoAd.Instance;

		AdRequest request = new AdRequest.Builder().Build();
		rewardBasedVideo.LoadAd(request, rewardVideoAdId);
	}

	public  void showRewardVideo ()
	{		

		if (Chartboost.hasRewardedVideo(CBLocation.MainMenu)) 
		{ 
			Chartboost.showRewardedVideo(CBLocation.MainMenu);
		}	
		else if (rewardBasedVideo.IsLoaded())
		{

			rewardBasedVideo.Show();
			loadRewardVideo ();
		}
		else
		{
			loadRewardVideo ();
		}
	}
	void onRewardedVideoSkippedEvent (System.Object sender,System.EventArgs args)
	{	

	}
	void onRewardedVideoFailedEvent (System.Object sender,System.EventArgs args)
	{	

	}
    //ADMOB INTERSTITIAL CALL BACKS

    public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        print("HandleInterstitialFailedToLoad event received with message: " + args.Message);
    }

    public void HandleInterstitialOpened(object sender, EventArgs args)
    {
        print("HandleInterstitialOpened event received");
    }

    public void HandleInterstitialClosed(object sender, EventArgs args)
    {
        print("HandleInterstitialClosed event received");

    }


    public void hideBannerAd ()
	{
		bannerView.Hide();
	}


}
