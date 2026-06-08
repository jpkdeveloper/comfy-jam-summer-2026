using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class SpellGridUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpellGrid spellGrid;
    [SerializeField] private Button[] cells = new Button[SpellGrid.width * SpellGrid.height];

    private void Awake()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            int captured = i;
            cells[i].onClick.AddListener(() => OnCellClicked(captured));
        }
    }

    private static readonly Key[] NumpadCellKeys =
    {
        Key.Numpad7, Key.Numpad8, Key.Numpad9,
        Key.Numpad4, Key.Numpad5, Key.Numpad6,
        Key.Numpad1, Key.Numpad2, Key.Numpad3,
    };

    private void Update()
    {
        var kb = Keyboard.current;

        if (kb.tabKey.wasPressedThisFrame)
            gameObject.SetActive(!gameObject.activeSelf);

        for (int i = 0; i < NumpadCellKeys.Length; i++)
            if (kb[NumpadCellKeys[i]].wasPressedThisFrame)
                OnCellClicked(i);
    }

    private void OnCellClicked(int index)
    {
        int x = index % SpellGrid.width;
        int y = index / SpellGrid.width;
        spellGrid.SetCell(x, y, Cycle(spellGrid.GetCell(x, y)));
        RefreshCell(index);
    }

    private void RefreshCell(int index)
    {
        int x = index % SpellGrid.width;
        int y = index / SpellGrid.width;
        Element el = spellGrid.GetCell(x, y);

        if (cells[index].TryGetComponent<Image>(out var img))
            img.color = Tables.Colors[el];

        TMP_Text label = cells[index].GetComponentInChildren<TMP_Text>();
        if (label == null) return;

        if (el == Element.None)
            label.text = "";
        else
            label.text = el.ToString()[0].ToString();
    }

    private static Element Cycle(Element e) => e switch
    {
        Element.None  => Element.Fire,
        Element.Fire  => Element.Water,
        Element.Water => Element.Earth,
        Element.Earth => Element.Air,
        Element.Air  => Element.None,
        _             => Element.None,
    };
}
