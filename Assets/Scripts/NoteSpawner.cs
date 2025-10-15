// NoteSpawner.cs
using System.Collections.Generic;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public TextAsset musicXml;          
    public AudioSource bgmSource;      
    public RectTransform canvasRect;  
    public GameObject notePrefab;     
    public RectTransform[] spawnPoints;  
    public RectTransform hitLineRect;
    public float noteSpeed = 180f;
    public bool playOnStart = true;

    List<MusicXMLParser.NoteEvent> events;
    int nextIndex = 0;
    Dictionary<string,int> spawnLookup = new Dictionary<string,int>();

    void Start()
    {
        for (int i=0;i<spawnPoints.Length;i++)
            if (spawnPoints[i] != null) spawnLookup[spawnPoints[i].name] = i;

        events = MusicXMLParser.Parse(musicXml, speedMultiplier: 0.75f);
        events.Sort((a,b) => a.startTime.CompareTo(b.startTime));

        if (playOnStart && bgmSource != null) bgmSource.Play();
    }

    void Update()
{
    if (bgmSource == null || events == null) return;
    float t = bgmSource.time;

    while (nextIndex < events.Count)
    {
        var ev = events[nextIndex];
        int idx;
        if (!spawnLookup.TryGetValue(ev.noteName, out idx))
        {
            nextIndex++; continue;
        }

        float spawnX = spawnPoints[idx].anchoredPosition.x;
        float hitX = hitLineRect.anchoredPosition.x;
        float travelTime = (spawnX - hitX) / noteSpeed;
        float spawnTime = ev.startTime - travelTime;

        if (t >= spawnTime)
        {
            SpawnAt(idx, ev.noteName);
            nextIndex++;
        }
        else break;
    }
}


  void SpawnAt(int idx, string noteName)
{
    var sp = spawnPoints[idx];
    if (sp == null) return;

    GameObject go = Instantiate(notePrefab, canvasRect);
    var rt = go.GetComponent<RectTransform>();

   
    Vector2 pos = sp.anchoredPosition;
    pos.y += 70f; 
    rt.anchoredPosition = pos;
    // -------------------------

    var mover = go.GetComponent<NoteMoverUI>();
    mover.noteName = noteName;
    mover.speed = noteSpeed;

   
    switch (noteName)
    {
        case "F3": mover.keyLabel = "A"; break;
        case "G3": mover.keyLabel = "S"; break;
        case "A3": mover.keyLabel = "D"; break;
        case "B3": mover.keyLabel = "F"; break;
        case "C4": mover.keyLabel = "G"; break;
        case "D4": mover.keyLabel = "H"; break;
        case "E4": mover.keyLabel = "J"; break;
        case "F4": mover.keyLabel = "K"; break;
        default: mover.keyLabel = "?"; break;
    }
   

    go.tag = "Note";
}

}
