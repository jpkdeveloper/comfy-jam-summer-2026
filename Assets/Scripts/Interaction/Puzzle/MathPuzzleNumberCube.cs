using UnityEngine;
using TMPro;
public class MathPuzzleNumberCube : MathPuzzleElement, IInteractionHandler
{
    [Header("Content")]
    private int _CurrentNumber;
    public int CurrentNumber
    {
        get { return _CurrentNumber; }
        set
        {
            _CurrentNumber = value;
            if (_CurrentNumber > _MaxNumber)
            {
                _CurrentNumber = _MinNumber;
            }
            else if(_CurrentNumber < _MinNumber)
            {
                _CurrentNumber = _MaxNumber;
            }

            _NumberText?.SetText(CurrentNumberString);
            OnContentChange?.Invoke();
        }
    }

    public string CurrentNumberString
    {
        get {  return _CurrentNumber.ToString(); }
        private set { }
    }

    [SerializeField]
    private int _StartingNumber = 2;

    [SerializeField]
    private int _MaxNumber = 3;

    [SerializeField]
    private int _MinNumber = 2;

    [SerializeField]
    private TMP_Text _NumberText;

    //[Header("Interaction")]
    //public bool Enable = true;
    public bool IsEnable => Enable;

    private void Awake()
    {
        int max = Mathf.Max(_MaxNumber, _MinNumber);
        int min = Mathf.Min(_MaxNumber, _MinNumber);

        _MaxNumber = max;
        _MinNumber = min;

        CurrentNumber = Mathf.Clamp(_StartingNumber, _MinNumber, _MaxNumber); ;
    }

    public void OnInteract(IPlayer interactor)
    {
        CurrentNumber++;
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
