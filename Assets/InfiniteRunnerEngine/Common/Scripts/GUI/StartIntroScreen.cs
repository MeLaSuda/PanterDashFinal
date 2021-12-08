using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using MoreMountains.Tools;

namespace MoreMountains.InfiniteRunnerEngine
{	
	/// <summary>
	/// This class handles the start intro screen.
	/// 
	/// </summary>
	public class StartIntroScreen : Singleton<StartIntroScreen>
	{
	    /// the name of the start intro sprite.
	    public GameObject StartIntroSprite;
	    		
		/// <summary>
		/// On each frame, we check for input
		/// </summary>
		protected virtual void Update () 
		{		
			if (Input.GetButtonDown("Start")) { StartIntro(); }
		}

		/// <summary>
		/// Starts the Intro
		/// </summary>
		/// <param name="levelName">Level name.</param>
	    public virtual void StartIntro()
	    {
		    Debug.Log("Start Intro");
			//LoadingSceneManager.LoadScene(NextLevelName);
	    }    
	}
}
