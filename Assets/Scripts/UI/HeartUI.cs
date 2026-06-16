using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    [SerializeField] private EntityHealth playerResources;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Transform container;

    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private bool fillFromRight = true;

    private Image[] _hearts;
    private int _lastHealth = -1;

    private void Awake()
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);
    }

    private void Start()
    {
        int count = Mathf.CeilToInt(playerResources.MaxHealth / 2f);
        _hearts = new Image[count];

        for (int i = 0; i < count; i++)
        {
            var go = Instantiate(heartPrefab, container);
            _hearts[i] = go.GetComponent<Image>();
        }

        Refresh();
    }

    private void Update()
    {
        if (playerResources.Health == _lastHealth) return;
        _lastHealth = playerResources.Health;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < _hearts.Length; i++)
        {
            int threshold = fillFromRight ? (_hearts.Length - 1 - i) * 2 : i * 2;
            _hearts[i].sprite = playerResources.Health >= threshold + 2 ? fullHeart
                              : playerResources.Health >= threshold + 1 ? halfHeart
                              : emptyHeart;
        }
    }
}
