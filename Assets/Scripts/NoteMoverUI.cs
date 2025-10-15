using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NoteMoverUI : MonoBehaviour
{
    public string noteName;
    public string keyLabel;        
    public float speed = 350f;     

    private RectTransform rt;
    private Image img;
    private TextMeshProUGUI label;
    private bool hit = false;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        img = GetComponent<Image>();
        label = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Start()
    {
        if (label != null)
            label.text = keyLabel; 
    }

    void Update()
    {
        if (!hit)
        {
            Vector2 p = rt.anchoredPosition;
            p.x -= speed * Time.deltaTime;
            rt.anchoredPosition = p;
        }
    }

    public void MarkHit()
    {
        if (hit) return;
        hit = true;
        if (img != null) img.color = Color.green;
        Destroy(gameObject, 0.18f);
    }

    public void MarkMiss()
    {
        if (hit) return;
        if (img != null) img.color = Color.red;
    }
}
