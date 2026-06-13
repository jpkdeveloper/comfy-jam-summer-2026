using UnityEngine;

public class InteractionTesting : Triggerable, IInteractionHandler
{
    public MeshRenderer MeshRenderer;

    public Material Material1;
    public Material Material2;

    public GameObject HighlightEffect;

    public bool IsEnable => true;

    private bool _ColorToggle;
    public bool ColorToggle
    {
        get { return _ColorToggle; }
        set { 
            _ColorToggle = value;
            if(_ColorToggle)
            {
                MeshRenderer.material = Material1;
                Activate();
                return;
            }
            MeshRenderer.material = Material2;
            Deactivate();
        }
    }

    private void Start()
    {
        ColorToggle = false;
        HighlightEffect.SetActive(false);
    }

    public void OnInteract(IPlayer interactor)
    {
        ColorToggle = !ColorToggle;
    }


    public void OnDeselect()
    {
        HighlightEffect.SetActive(false);
    }

    public void OnSelect()
    {
        HighlightEffect.SetActive(true);
    }

    public string GetInteractionOverrideText()
    {
        return "Press E To Move Platform";
    }
}
