using MoreMountains.InfiniteRunnerEngine;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class IntroManager : MonoBehaviour
{
    protected PlayableDirector _director;
    protected PlayableCharacter _playerPrefab;
    protected SignalReceiver _playerObjectSignalReceiver;
    protected SignalReceiver _thisObjectSignalReceiver;
    protected GameObject[] bgs;
    
    private void Start()
    {
        _director = GetComponent<PlayableDirector>();
        _playerPrefab = LevelManager.Instance.CurrentPlayableCharacters[0];
        _playerObjectSignalReceiver = _playerPrefab.GetComponent<SignalReceiver>();
        _thisObjectSignalReceiver = GetComponent<SignalReceiver>();
        bgs = GameObject.FindGameObjectsWithTag("Background");
    }

    public void PlayIntro()
    {
        var signalType = typeof(SignalReceiver);
        foreach (var output in _director.playableAsset.outputs)
        {
            if (output.outputTargetType == signalType)
            {
                var track = (TrackAsset) output.sourceObject;
                if (track != null)
                {

                    bool playerTrack = track.name.StartsWith("PLAYER_INTRO");
                    if (playerTrack)
                    {
                        _director.SetGenericBinding(track, playerTrack ? _playerObjectSignalReceiver : null);
                    }
                    bool thisTrack = track.name.StartsWith("END_INTRO");
                    if (thisTrack)
                    {
                        _director.SetGenericBinding(track, thisTrack ? _thisObjectSignalReceiver : null);
                    }
                    
                }
            }
        }
        _director.Play();
    }


    public void EndIntro()
    {
        Debug.Log("End of Intro..");
        MMEventManager.TriggerEvent(new MMGameEvent("GameIntroEnd"));
        LevelManager.Instance.PrepareStart();
    }
}
