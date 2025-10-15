
using UnityEngine;

public class NoteHitZone : MonoBehaviour
{
    public RectTransform hitLineRect;
    public float hitRange = 50f; 

    
    public bool TryHit(string noteName)
    {
        var notes = FindObjectsOfType<NoteMoverUI>();
        float hitX = hitLineRect.anchoredPosition.x;

        foreach (var n in notes)
        {
            if (n == null) continue;
            if (n.noteName != noteName) continue;
            float nx = n.GetComponent<RectTransform>().anchoredPosition.x;
            if (Mathf.Abs(nx - hitX) <= hitRange)
            {
                n.MarkHit();
                return true;
            }
        }
        return false;
    }

    // detect misses when notes passed
    void Update()
    {
        var notes = FindObjectsOfType<NoteMoverUI>();
        float hitX = hitLineRect.anchoredPosition.x;
        foreach (var n in notes)
        {
            float nx = n.GetComponent<RectTransform>().anchoredPosition.x;
            if (nx < hitX - hitRange)
            {
                n.MarkMiss();
            }
        }
    }
}
