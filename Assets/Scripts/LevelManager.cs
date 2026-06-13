using System;
using UnityEngine;

public class LevelManager : StaticInstance<LevelManager>
{
    public static event Action OnDeathSequence;

    [SerializeField] private SpawnPoint spawnPoint;


    private void OnDestroy()
    {

    }

    public void SetCheckpoint(SpawnPoint point) => spawnPoint = point;

    public void FinishDeathSequence() => GameManager.Instance.GoToGame();
}
