using System.Collections;
using UnityEngine;

[RequireComponent (typeof(Animator))]
public class PatiencePressurePlate : Triggerable
{
    [SerializeField]
    private Animator _Animator;

    public bool IsPress = false;

    public float WaitTime = 10.0f;

    private Coroutine _Coroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _Animator = GetComponent<Animator> ();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag != "Player")
            return;

        IsPress = true;
        _Animator.SetBool("IsPress", IsPress);
        _Coroutine = StartCoroutine(CountDown(WaitTime));
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag != "Player")
            return;

        IsPress = false;
        _Animator.SetBool("IsPress", IsPress);
        StopCoroutine(_Coroutine);
    }

    private IEnumerator CountDown(float time)
    {
        yield return new WaitForSeconds(time);
        Activate();
    }
}
