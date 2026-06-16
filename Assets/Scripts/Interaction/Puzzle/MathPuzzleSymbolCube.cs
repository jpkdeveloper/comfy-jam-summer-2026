using TMPro;
using UnityEngine;

public class MathPuzzleSymbolCube : MathPuzzleElement, IInteractionHandler
{
    [Header("Content")]
    public string CurrentSymbol
    {
        get { return _SymbolList[_CurrentSymbolIndex];  }
        private set { }
    }

    // Only adding and sutracting so far
    [SerializeField]
    private string[] _SymbolList = {"+", "-"};

    [SerializeField]
    private int _CurrentSymbolIndex;
    public int CurrentSymbolIndex
    {
        get { return _CurrentSymbolIndex; }
        set 
        {
            _CurrentSymbolIndex = value;
            if (_CurrentSymbolIndex < 0)
            {
                _CurrentSymbolIndex = _SymbolList.Length - 1;
            }
            else if (_CurrentSymbolIndex > _SymbolList.Length - 1)
            {
                _CurrentSymbolIndex = 0;
            }
            _NumberText?.SetText(CurrentSymbol);
            OnContentChange?.Invoke();
        }
    }

    [SerializeField]
    private TMP_Text _NumberText;

    //[Header("Interaction")]
    //public bool Enable = true;
    public bool IsEnable => Enable;

    private void Awake()
    {
        _NumberText?.SetText(CurrentSymbol);
    }

    public void OnInteract(IPlayer interactor)
    {
        CurrentSymbolIndex++;
    }
    public string GetInteractionOverrideText()
    {
        return "Press E To Change Number";
    }
    public void OnSelect()
    {

    }
    public void OnDeselect()
    {

    }
}
