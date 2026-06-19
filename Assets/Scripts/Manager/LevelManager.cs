using System;
using UnityEngine;

public class LevelManager : StaticInstance<LevelManager>
{
    public static event Action OnDeathSequence;
    public static event Action OnRespawn;

    [SerializeField] private SpawnPoint startingCheckpoint;
    [SerializeField] private int musicTrackIndex;
    [field: SerializeField] public Transform TeleportDestination { get; set; }

    private SpawnPoint spawnPoint;

    protected override void Awake()
    {
        base.Awake();
        //AudioManager.Instance.PrepareLevel(musicTrackIndex);
    }

    private void Start()
    {
        PlayerController.OnPlayerDied += OnPlayerDied;
        if (startingCheckpoint != null)
        {
            startingCheckpoint.Activate();
        }
    }

    private void OnDestroy()
    {
        PlayerController.OnPlayerDied -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        if (spawnPoint == null) return;
        PlayerController.Instance.StatusEffectsHandler.Clear();
        PlayerController.Instance.Teleport(spawnPoint.transform.position, spawnPoint.transform.rotation);
        PlayerController.Instance.Resource.Respawn();
        OnRespawn?.Invoke();
    }

    public void SetCheckpoint(SpawnPoint point) => spawnPoint = point;

    public void FinishDeathSequence() => GameManager.Instance.GoToGame();
}
