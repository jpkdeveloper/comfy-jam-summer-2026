using System;
using UnityEngine;
using UnityEngine.Events;

public class TriggerGate : MonoBehaviour
{
    [Serializable]
    public struct GateSlot
    {
        public bool requiredState;
        public bool currentState;
    }

    [SerializeField] private GateSlot[] slots;
    [SerializeField] private UnityEvent onOpen;
    [SerializeField] private UnityEvent onClose;

    private bool _isOpen;

    private void Start()
    {
        Evaluate();
    }

    public void Activate(int slot)
    {
        if ((uint)slot >= (uint)slots.Length) return;
        slots[slot].currentState = true;
        Evaluate();
    }

    public void Deactivate(int slot)
    {
        if ((uint)slot >= (uint)slots.Length) return;
        slots[slot].currentState = false;
        Evaluate();
    }

    private void Evaluate()
    {
        bool open = true;
        foreach (var slot in slots)
            if (slot.currentState != slot.requiredState) { open = false; break; }

        if (open == _isOpen) return;
        _isOpen = open;

        if (open) onOpen.Invoke();
        else onClose.Invoke();
    }
}
