using UnityEngine;
using UnityEngine.Events;

public class MathPuzzleElement : MonoBehaviour
{
    public UnityAction OnContentChange;

    [Header("Interaction")]
    public bool Enable = true;
}

public class MathPuzzle : Triggerable
{
    [Header("Puzzle")]
    [SerializeField]
    private MathPuzzleElement[] _PuzzleElements;

    [SerializeField]
    private MathPuzzleNumberCube _ExprectedResult;

    private bool _IsValid;

    private void Awake()
    {
        bool shouldbeNumber = true;
        foreach (var element in _PuzzleElements)
        {
            var symbol = element as MathPuzzleSymbolCube;
            var number = element as MathPuzzleNumberCube;

            if(number && !shouldbeNumber)
            {
                Debug.LogWarning("Warning: Math Puzzle: Invalid Puzzle Element Order");
                _IsValid = false;
                return;
            }

            if(symbol && shouldbeNumber)
            {
                Debug.LogWarning("Warning: Math Puzzle: Invalid Puzzle Element Order");
                _IsValid = false;
                return;
            }
            shouldbeNumber = !shouldbeNumber;
            element.OnContentChange += CheckResult;
            _IsValid = true; 
        }
    }

    private void CheckResult()
    {
        if (ProcessResult())
        {
            foreach (var element in _PuzzleElements)
            {
                element.Enable = false;
            }
            Activate();
            //Debug.Log("Correct");
        }
    }

    private bool ProcessResult()
    {
        if (!_IsValid)
            return false;

        int currentNumber = 0;
        int storeNumber = 0; ;
        string storeSymbol = "";
        foreach (var element in _PuzzleElements)
        {

            var symbol = element as MathPuzzleSymbolCube;
            var number = element as MathPuzzleNumberCube;

            if (number)
            {
                if (storeSymbol == "+")
                {
                    currentNumber += storeNumber + number.CurrentNumber;
                    storeNumber = 0;
                    storeSymbol = "";
                    continue;
                }
                else if (storeSymbol == "-")
                {
                    currentNumber += storeNumber - number.CurrentNumber;
                    storeNumber = 0;
                    storeSymbol = "";
                    continue;
                }
                storeNumber = number.CurrentNumber;
            }

            if (symbol)
            {
                storeSymbol = symbol.CurrentSymbol;
            }
        }

        return currentNumber == _ExprectedResult.CurrentNumber;
    }
}
