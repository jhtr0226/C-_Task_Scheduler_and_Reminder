// JsonTaskRepository.cs
// File-based persistence using System.Text.Json with polymorphic serialization.
// Works with int IDs (1,2,3,...) — IDs are stored and restored from JSON.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public sealed class JsonTaskRepository : ITaskRepository
{
    private readonly string _path;
    private List<TaskItem> _cache = new();

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonTaskRepository(string path)
    {
        _path = path;
        Load();
    }

    public List<TaskItem> GetAll() => _cache;

    public void SaveAll(List<TaskItem> items)
    {
        _cache = items;
        var json = JsonSerializer.Serialize(_cache, JsonOpts);
        File.WriteAllText(_path, json);
    }

    private void Load()
    {
        if (!File.Exists(_path))
        {
            _cache = new List<TaskItem>();
            return;
        }
        var json = File.ReadAllText(_path);
        var data = JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOpts);
        _cache = data ?? new List<TaskItem>();
    }
}

