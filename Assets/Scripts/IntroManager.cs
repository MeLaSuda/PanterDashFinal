using MoreMountains.InfiniteRunnerEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class IntroManager : MonoBehaviour
{
    protected PlayableDirector _director;
    protected PlayableCharacter _playerPrefab;
    protected SignalReceiver _shotObjectSignalReceiver;
    private void Start()
    {
        _director = GetComponent<PlayableDirector>();
        _playerPrefab = LevelManager.Instance.CurrentPlayableCharacters[0];
        _shotObjectSignalReceiver = _playerPrefab.GetComponent<SignalReceiver>();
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

                    bool trackToShow = track.name.StartsWith("PLAYER_INTRO");
                    if (trackToShow)
                    {
                        _director.SetGenericBinding(track, trackToShow ? _shotObjectSignalReceiver : null);
                    }
                }
            }
        }
        _director.Play();
    }
}
