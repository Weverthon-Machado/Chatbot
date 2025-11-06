using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ML_2025.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Collections.Generic;

public class IndexModel : PageModel
{
    private readonly PredictionEngineHolder _predictionHolder;
    private readonly string _dataFolder;

    public IndexModel(PredictionEngineHolder predictionHolder)
    {
        _predictionHolder = predictionHolder;
        _dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        Directory.CreateDirectory(_dataFolder);
    }

    [BindProperty]
    public string InputText { get; set; } = string.Empty;

    public IActionResult OnPost()
    {
        using var reader = new StreamReader(Request.Body);
        var body = reader.ReadToEndAsync().Result;
        if (string.IsNullOrWhiteSpace(body)) return BadRequest();

        var payload = JsonSerializer.Deserialize<Dictionary<string,string>>(body);
        if (payload == null || !payload.ContainsKey("inputText")) return BadRequest();

        var text = payload["inputText"] ?? string.Empty;

        bool prediction = false;
        float probability = 0f;
        string botText = "Resposta automatizada.";
        if (_predictionHolder?.EngineAvailable == true)
        {
            var input = new SentimentData { Text = text };
            var pred = _predictionHolder.Engine.Predict(input);
            prediction = pred.Prediction;
            probability = pred.Probability;
            botText = $"Análise gerada pelo modelo.";
        }
        else
        {
            var lower = text.ToLowerInvariant();
            prediction = lower.Contains("bom") || lower.Contains("otimo") || lower.Contains("ótimo") || lower.Contains("feliz") || lower.Contains("graças") || lower.Contains("legal");
            probability = prediction ? 0.85f : 0.35f;
            botText = "Resposta (heurística)";
        }

        var id = System.Guid.NewGuid().ToString();
        var record = new ChatLogRecord
        {
            Id = id,
            TimestampUtc = System.DateTime.UtcNow,
            UserMessage = text,
            BotMessage = botText,
            Prediction = prediction,
            Probability = probability,
            Useful = null
        };

        var logsPath = Path.Combine(_dataFolder, "logs.json");
        PersistRecord(logsPath, record);

        var result = new { id = id, botText = botText, prediction = prediction, probability = probability };
        return new JsonResult(result);
    }

    public IActionResult OnPostFeedback()
    {
        using var reader = new StreamReader(Request.Body);
        var body = reader.ReadToEndAsync().Result;
        if (string.IsNullOrWhiteSpace(body)) return BadRequest();

        var payload = JsonSerializer.Deserialize<Dictionary<string,object>>(body);
        if (payload == null || !payload.ContainsKey("id") || !payload.ContainsKey("useful")) return BadRequest();

        var id = payload["id"]?.ToString() ?? string.Empty;
        var useful = System.Text.Json.JsonSerializer.Deserialize<bool>(payload["useful"].ToString());

        var logsPath = Path.Combine(_dataFolder, "logs.json");
        var usefulPath = Path.Combine(_dataFolder, "useful.json");

        bool updated = UpdateRecordUseful(logsPath, id, useful);
        if (updated && useful)
        {
            var record = ReadRecordById(logsPath, id);
            if (record != null)
            {
                PersistRecord(usefulPath, record);
            }
        }

        return new JsonResult(new { ok = true });
    }

    private void PersistRecord(string path, ChatLogRecord record)
    {
        var list = new List<ChatLogRecord>();
        if (System.IO.File.Exists(path))
        {
            try
            {
                var existing = System.IO.File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(existing))
                {
                    list = JsonSerializer.Deserialize<List<ChatLogRecord>>(existing) ?? new();
                }
            }
            catch { list = new(); }
        }
        list.Add(record);
        System.IO.File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
    }

    private bool UpdateRecordUseful(string path, string id, bool useful)
    {
        if (!System.IO.File.Exists(path)) return false;
        try
        {
            var txt = System.IO.File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<ChatLogRecord>>(txt) ?? new();
            var rec = list.Find(r => r.Id == id);
            if (rec == null) return false;
            rec.Useful = useful;
            System.IO.File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            return true;
        }
        catch { return false; }
    }

    private ChatLogRecord? ReadRecordById(string path, string id)
    {
        if (!System.IO.File.Exists(path)) return null;
        try
        {
            var txt = System.IO.File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<ChatLogRecord>>(txt) ?? new();
            return list.Find(r => r.Id == id);
        }
        catch { return null; }
    }
}
