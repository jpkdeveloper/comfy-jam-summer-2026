using UnityEngine;
using KinematicCharacterController;
using UnityEngine.Playables;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
#endif


[RequireComponent(typeof(PhysicsMover))]
//[RequireComponent(typeof(PlayableDirector))]
public class MovingPlatform : MonoBehaviour, IMoverController
{
    public enum PathMode
    {
        Stop,       // Stop at the end of the path
        PingPong,   // Reverse the path
        Return      // Return to the start directly
    }

    [Header("Platform")]
    [SerializeField]
    private PhysicsMover _Mover;

    public bool UseAnimation;

    [Header("Animation Pathing")]
    [SerializeField]
    private PlayableDirector _Director;

    [Header("Node Pathing")]
    public int CurrntPathIndex = 0;
    public float Duration = 1.0f;
    private float _TimeElapse = -1.0f;

    public PathMode Mode = PathMode.Stop;
    public bool PlayOnAwake = false;
    public bool UseNodeRotation = false;
    private bool _IsPlaying = false;
    public List<Transform> PathNodes;

    private int _PlayDirection = 1;

    private Vector3 _TargetPosition;
    private Quaternion _TargetRotation;

    private Vector3 _PrevPosition;
    private Quaternion _PrevRotation;

    private void Start()
    {
        if (PlayOnAwake)
            StartPath();

        _Mover = GetComponent<PhysicsMover>();
        _Mover.MoverController = this;

        _Director = GetComponent<PlayableDirector>();
        if (UseAnimation && !_Director)
        {
            Debug.LogError("Error: Moving Plaform Missing PlayableDirectior Component");
        }


        if(!UseAnimation)
        {
            if (PathNodes.Count <= 1)
            {
                Debug.LogError("Error: Moving Plaform Require At Least 2 Path Nodes");
                return;
            }

            // Teleport the platform to it's starting location
            ResetPath();
        }
    }

    public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
    {
        goalPosition = transform.position;
        goalRotation = transform.rotation;

        if (!_IsPlaying)
            return;

        if (UseAnimation)
        {
            Transform startingTransform = transform;

            EvaluateAtTime(Time.time);
            goalPosition = transform.position;
            goalRotation = transform.rotation;

            transform.position = startingTransform.position;
            transform.rotation = startingTransform.rotation;
            return;
        }

        _TimeElapse += deltaTime;
        float t = _TimeElapse / Duration;
        goalPosition = Vector3.Lerp(_PrevPosition, _TargetPosition, t);
        goalRotation = UseNodeRotation
            ? Quaternion.Lerp(_PrevRotation, _TargetRotation, t)
            : transform.rotation;

        // Reach to the next node
        if (_TimeElapse >= Duration)
        {
            _PrevPosition = PathNodes[CurrntPathIndex].position;
            _PrevRotation = PathNodes[CurrntPathIndex].rotation;

            CurrntPathIndex += _PlayDirection;
            _TimeElapse = 0;
            if(PathNodes.Count <= CurrntPathIndex || CurrntPathIndex <= -1)
            {
                ReachEnd();
                return;
            }

            _TargetPosition = PathNodes[CurrntPathIndex].position;
            _TargetRotation = PathNodes[CurrntPathIndex].rotation;
        }
    }

    private void EvaluateAtTime(double time)
    {
        _Director.time = time % _Director.duration;
        _Director.Evaluate();
    }

    private void ReachEnd()
    {
        switch(Mode)
        {
            case PathMode.Stop:
                _IsPlaying = false;
                break;

            case PathMode.PingPong:
                _PlayDirection *= -1;
                CurrntPathIndex += _PlayDirection * 2;
                _TargetPosition = PathNodes[CurrntPathIndex].position;
                _TargetRotation = PathNodes[CurrntPathIndex].rotation;
                break;

            case PathMode.Return:
                _TargetPosition = PathNodes[0].position;
                _TargetRotation = PathNodes[0].rotation;
                CurrntPathIndex = 0;
                break;
        }

        //_IsPlaying = false;
    }

    public void StartPath()
    {
        _IsPlaying = true;
        //ResetPath();
    }

    public void ResetPath()
    {
        _TimeElapse = 0;
        CurrntPathIndex = 1;
        _PlayDirection = 1;

        _Mover.SetPosition(PathNodes[0].position);
        _Mover.SetRotation(PathNodes[0].rotation);

        _PrevPosition = PathNodes[0].position;
        _PrevRotation = PathNodes[0].rotation;

        _TargetPosition = PathNodes[CurrntPathIndex].position;
        _TargetRotation = PathNodes[CurrntPathIndex].rotation;
    }

    public void PausePath()
    {
        _IsPlaying = false;
    }

    public void ResumePath()
    {
        _IsPlaying = true;
    }

    public void StopPath()
    {
        _IsPlaying = false;
    }
}


#if UNITY_EDITOR
[CustomEditor(typeof(MovingPlatform))]
public class MovingPlatformEditor : Editor
{
    public override void OnInspectorGUI()
    {
        MovingPlatform platform = (MovingPlatform)serializedObject.targetObject;

        List<string> exclude = new List<string>();
        if (!platform.UseAnimation)
        {
            exclude.Add("_Director");
        }
        else
        {
            exclude.Add("CurrntPathIndex");
            exclude.Add("Duration");
            exclude.Add("Mode");
            exclude.Add("PlayOnAwake");
            exclude.Add("PathNodes");
        }


        DrawPropertiesExcluding(serializedObject, exclude.ToArray());
        serializedObject.ApplyModifiedProperties();

        if (platform.UseAnimation)
            return;


        if (GUILayout.Button("Start Path"))
            platform.StartPath();

        if (GUILayout.Button("Pause Path"))
            platform.PausePath();

        if (GUILayout.Button("Resume Path"))
            platform.ResumePath();

        if (GUILayout.Button("Reset Path"))
            platform.ResetPath();
    }
}
#endif