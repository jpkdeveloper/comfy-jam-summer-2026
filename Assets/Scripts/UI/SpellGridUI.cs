using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class SpellGridUI : MonoBehaviour
{
    [System.Serializable]
    public struct ElementHotkey
    {
        public Key key;
        public Element element;
    }

    [Header("References")]
    [SerializeField] private SpellGrid spellGrid;
    [SerializeField] private Button[] cells = new Button[SpellGrid.width * SpellGrid.height];
    [SerializeField] private TMP_Text elementLabel;
    [SerializeField] private TMP_Text spellNameLabel;
    [SerializeField] private Button clearButton;

    [Header("Element Selection")]
    [SerializeField] private ElementHotkey[] hotkeys = new[]
    {
        new ElementHotkey { key = Key.Digit1, element = Element.Water },
        new ElementHotkey { key = Key.Digit2, element = Element.Earth },
        new ElementHotkey { key = Key.Digit3, element = Element.Air },
        new ElementHotkey { key = Key.Digit4, element = Element.Fire },
    };
    [SerializeField] private Button waterButton;
    [SerializeField] private Button earthButton;
    [SerializeField] private Button airButton;
    [SerializeField] private Button fireButton;
    [SerializeField] private TMP_Text waterKeyLabel;
    [SerializeField] private TMP_Text earthKeyLabel;
    [SerializeField] private TMP_Text airKeyLabel;
    [SerializeField] private TMP_Text fireKeyLabel;

    [Header("Visuals")]
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color deselectedColor = new(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private Sprite waterSprite;
    [SerializeField] private Sprite earthSprite;
    [SerializeField] private Sprite airSprite;
    [SerializeField] private Sprite fireSprite;

    private Element _selected = Element.None;
    private Element _unlockedElements;

    private void OnEnable()
    {
        PlayerCollectables.OnElementUnlocked += OnElementUnlocked;
        if (PlayerCollectables.Instance != null)
            OnElementUnlocked(PlayerCollectables.Instance.UnlockedElements);
    }
    private void OnDisable()
    {
        PlayerCollectables.OnElementUnlocked -= OnElementUnlocked;
        if (spellNameLabel != null)
            spellNameLabel.text = "????";
    }

    private void OnElementUnlocked(Element element)
    {
        _unlockedElements |= element;
        RefreshElementVisibility();
    }

    private void Start()
    {
        if (PlayerCollectables.Instance != null)
            OnElementUnlocked(PlayerCollectables.Instance.UnlockedElements);

        if (clearButton != null)   clearButton.onClick.AddListener(ClearGrid);
        if (waterButton != null)   waterButton.onClick.AddListener(SelectWater);
        if (earthButton != null)   earthButton.onClick.AddListener(SelectEarth);
        if (airButton   != null)   airButton.onClick.AddListener(SelectAir);
        if (fireButton  != null)   fireButton.onClick.AddListener(SelectFire);

        for (int i = 0; i < cells.Length; i++)
        {
            int captured = i;
            cells[i].onClick.AddListener(() => OnCellClicked(captured));
            AddRightClickClear(cells[i], captured);
        }

        for (int i = 0; i < cells.Length; i++)
            RefreshCell(i);

        RefreshElementButtons();
        RefreshElementVisibility();
        RefreshLabel();
        RefreshSpellName();
    }

    private void AddRightClickClear(Button btn, int index)
    {
        if (!btn.gameObject.TryGetComponent<EventTrigger>(out var trigger))
            trigger = btn.gameObject.AddComponent<EventTrigger>();
        var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        entry.callback.AddListener(data =>
        {
            if (((PointerEventData)data).button == PointerEventData.InputButton.Right)
                ClearCell(index);
        });
        trigger.triggers.Add(entry);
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

        //if (kb.tabKey.wasPressedThisFrame)
        //    gameObject.SetActive(!gameObject.activeSelf);

        foreach (var hotkey in hotkeys)
            if (kb[hotkey.key].wasPressedThisFrame)
                SelectElement(hotkey.element);

        for (int i = 0; i < NumpadCellKeys.Length; i++)
            if (kb[NumpadCellKeys[i]].wasPressedThisFrame)
                OnCellClicked(i);
    }

    public void SelectElement(Element element)
    {
        if (element != Element.None && (_unlockedElements & element) == Element.None)
            return;

        _selected = element;
        RefreshElementButtons();
        RefreshLabel();
    }

    public void SelectWater() => SelectElement(Element.Water);
    public void SelectEarth() => SelectElement(Element.Earth);
    public void SelectAir() => SelectElement(Element.Air);
    public void SelectFire() => SelectElement(Element.Fire);
    public void SelectNone() => SelectElement(Element.None);

    public void ClearGrid()
    {
        spellGrid.ClearGrid();
        for (int i = 0; i < cells.Length; i++)
            RefreshCell(i);
        RefreshSpellName();
    }

    private void ClearCell(int index)
    {
        int x = index % SpellGrid.width;
        int y = index / SpellGrid.width;
        spellGrid.SetCell(x, y, Element.None);
        RefreshCell(index);
        RefreshSpellName();
    }

    public void RefreshElementVisibility()
    {
        SetElementVisible(waterButton, waterKeyLabel, Element.Water);
        SetElementVisible(earthButton, earthKeyLabel, Element.Earth);
        SetElementVisible(airButton,   airKeyLabel,   Element.Air);
        SetElementVisible(fireButton,  fireKeyLabel,  Element.Fire);
    }

    private void SetElementVisible(Button btn, TMP_Text keyLabel, Element element)
    {
        bool unlocked = (_unlockedElements & element) != Element.None;
        if (btn != null)       btn.gameObject.SetActive(unlocked);
        if (keyLabel != null)  keyLabel.gameObject.SetActive(unlocked);
    }

    private void RefreshElementButtons()
    {
        SetButtonTint(waterButton, _selected == Element.Water);
        SetButtonTint(earthButton, _selected == Element.Earth);
        SetButtonTint(airButton, _selected == Element.Air);
        SetButtonTint(fireButton, _selected == Element.Fire);
    }

    private void SetButtonTint(Button btn, bool active)
    {
        if (btn == null) return;
        if (btn.TryGetComponent<Image>(out var img))
            img.color = active ? selectedColor : deselectedColor;
    }

    private void RefreshLabel()
    {
        if (elementLabel == null) return;
        elementLabel.text = _selected == Element.None ? "????" : _selected.ToString();
    }

    private void RefreshSpellName()
    {
        if (spellNameLabel == null) return;
        spellNameLabel.text = spellGrid.TryResolve(out var spell) ? spell.SpellName : "????";
    }

    private void OnCellClicked(int index)
    {
        int x = index % SpellGrid.width;
        int y = index / SpellGrid.width;
        spellGrid.SetCell(x, y, _selected);
        RefreshCell(index);
        RefreshSpellName();
    }

    private void RefreshCell(int index)
    {
        int x = index % SpellGrid.width;
        int y = index / SpellGrid.width;
        Element el = spellGrid.GetCell(x, y);

        if (cells[index].TryGetComponent<Image>(out var img))
        {
            img.sprite = el switch
            {
                Element.Water => waterSprite,
                Element.Earth => earthSprite,
                Element.Air   => airSprite,
                Element.Fire  => fireSprite,
                _             => null,
            };
            img.color = el == Element.None ? new Color(1f, 1f, 1f, 0f) : Color.white;
        }

        TMP_Text label = cells[index].GetComponentInChildren<TMP_Text>();
        if (label == null) return;

        label.text = el == Element.None ? "" : el.ToString()[0].ToString();
    }
}
