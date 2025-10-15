using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using UnityEngine;

public static class MusicXMLParser
{
    public class NoteEvent
    {
        public string noteName;
        public float startTime;
    }

    public static List<NoteEvent> Parse(TextAsset xmlFile, float speedMultiplier = 1.0f)
    {
        List<NoteEvent> result = new List<NoteEvent>();
        if (xmlFile == null)
        {
            Debug.LogWarning("⚠️ XML file is null. Returning empty list.");
            return result;
        }

        try
        {
            XDocument doc = XDocument.Parse(xmlFile.text);

            // Tempo BPM
            float tempo = 90f; // để nốt chậm đều hơn (nếu file ko có tempo)
            var tempoNode = doc.Descendants("sound").FirstOrDefault();
            if (tempoNode?.Attribute("tempo") != null)
                float.TryParse(tempoNode.Attribute("tempo").Value, NumberStyles.Float, CultureInfo.InvariantCulture, out tempo);
            else
            {
                var dirTempo = doc.Descendants("per-minute").FirstOrDefault();
                if (dirTempo != null)
                    float.TryParse(dirTempo.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out tempo);
            }

            // Divisions
            float divisions = 1f;
            var divNode = doc.Descendants("divisions").FirstOrDefault();
            if (divNode != null)
                float.TryParse(divNode.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out divisions);

            // Thời lượng mỗi phách (quarter note)
            float quarterNoteDuration = 60f / tempo;

            float currentTime = 0f;

            foreach (var note in doc.Descendants("note"))
            {
                if (note.Element("rest") != null) continue;

                string step = note.Element("pitch")?.Element("step")?.Value;
                string octave = note.Element("pitch")?.Element("octave")?.Value;
                string durationStr = note.Element("duration")?.Value;

                if (string.IsNullOrEmpty(step) || string.IsNullOrEmpty(octave))
                    continue;

                string noteName = step + octave;

                float dur = 1f;
                if (!string.IsNullOrEmpty(durationStr))
                    float.TryParse(durationStr, NumberStyles.Float, CultureInfo.InvariantCulture, out dur);

                // chuyển sang giây
                float seconds = (dur / divisions) * quarterNoteDuration / speedMultiplier;

                result.Add(new NoteEvent { noteName = noteName, startTime = currentTime });

                currentTime += seconds;
            }

            Debug.Log($"✅ Parsed {result.Count} notes - Tempo={tempo} BPM - Total length ≈ {currentTime:F1}s");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ Error parsing MusicXML file: {ex.Message}");
        }

        return result;
    }
}
