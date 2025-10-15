using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PianoKey : MonoBehaviour
{
    public string noteName;        // "F3" etc.
    public AudioSource audioSource;
    public KeyCode keyCode;        // A,S,D,F,...
    public NoteHitZone hitZone;    // drag NoteHitZone object here

    [Header("Color Settings")]
    public Color normalColor = Color.white;   // Màu bình thường
    public Color pressedColor = Color.cyan;   // Màu khi nhấn
    public float colorResetDelay = 0.2f;      // Thời gian giữ màu

    private Image keyImage;

    void Start()
    {
        keyImage = GetComponent<Image>();     // Lấy hình của phím
        if (keyImage != null)
            keyImage.color = normalColor;

        var btn = GetComponent<Button>();
        if (btn != null) btn.onClick.AddListener(OnPlay);
    }

    void Update()
    {
        if (Input.GetKeyDown(keyCode))
            OnPlay();
    }

    public void OnPlay()
    {
        if (audioSource != null)
            audioSource.Play();

        if (hitZone != null)
            hitZone.TryHit(noteName);

        // 🔹 Đổi màu khi nhấn
        if (keyImage != null)
            StartCoroutine(FlashColor());
    }

    private IEnumerator FlashColor()
    {
        keyImage.color = pressedColor;                 
        yield return new WaitForSeconds(colorResetDelay);
        keyImage.color = normalColor;                 
    }
}
