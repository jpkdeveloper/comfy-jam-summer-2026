using System;
using UnityEngine;

public class LevelManager : StaticInstance<LevelManager>
{
    public static event Action OnDeathSequence;

    [SerializeField] private SpawnPoint spawnPoint;
    [SerializeField] private int musicTrackIndex;

    protected override void Awake()
    {
        base.Awake();
        AudioManager.Instance.PrepareLevel(musicTrackIndex);
    }


    private void OnDestroy()
    {

    }

    public void SetCheckpoint(SpawnPoint point) => spawnPoint = point;

    public void FinishDeathSequence() => GameManager.Instance.GoToGame();
}
