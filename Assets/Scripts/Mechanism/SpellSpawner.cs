using System.Collections;
using UnityEngine;

public class SpellSpawner : MonoBehaviour
{
    [SerializeField] private Spell spell;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float interval = 2f;
    [SerializeField] private float initialDelay = 0f;
    [SerializeField] private bool isActive = true;

    private Coroutine _routine;

    AudioClip CastSound;

    private void OnEnable()
    {
        if (isActive) StartTrap();
    }

    private void OnDisable()
    {
        StopTrap();
    }

    private void OnValidate()
    {
        return; 
        if (!Application.isPlaying) return;
        if (isActive) StartTrap();
        else StopTrap();
    }

    public void StartTrap()
    {
        if (!gameObject.activeInHierarchy) return;
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(Run());
    }

    public void StopTrap()
    {
        if (_routine == null) return;
        StopCoroutine(_routine);
        _routine = null;
    }

    private IEnumerator Run()
    {
        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            Spell instance = Instantiate(spell, spawnPoint.position, spawnPoint.rotation);
            instance.Init(gameObject);
            yield return new WaitForSeconds(interval);
        }
    }
}
