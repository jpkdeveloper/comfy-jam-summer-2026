using UnityEngine;

public interface ITriggerHandler
{
    void OnTrigger();
}

public interface IInputTriggerHandler : ITriggerHandler
{
    void OnSelect();
    void OnDeselect();
}

public interface ICatalystTriggerHandler : ITriggerHandler
{
}

public interface IProximityTriggerHandler : ITriggerHandler
{
}