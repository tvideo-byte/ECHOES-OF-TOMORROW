using System;
using System.Collections.Generic;
using UnityEngine;

public class EOTWorldMemory : MonoBehaviour
{
    public static EOTWorldMemory Instance { get; private set; }

    public event Action<string> MemoryRecovered;
    private readonly HashSet<string> recovered = new HashSet<string>();

    private const string SaveKey = "EOT_RecoveredMemories";

    public IReadOnlyCollection<string> RecoveredMemories => recovered;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public bool IsRecovered(string memoryId)
    {
        return !string.IsNullOrWhiteSpace(memoryId) && recovered.Contains(memoryId);
    }

    public bool Recover(string memoryId)
    {
        if (string.IsNullOrWhiteSpace(memoryId) || !recovered.Add(memoryId))
            return false;

        Save();
        MemoryRecovered?.Invoke(memoryId);
        return true;
    }

    private void Load()
    {
        recovered.Clear();
        string saved = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrEmpty(saved))
            return;

        foreach (string id in saved.Split('|'))
        {
            if (!string.IsNullOrWhiteSpace(id))
                recovered.Add(id);
        }
    }

    private void Save()
    {
        PlayerPrefs.SetString(SaveKey, string.Join("|", recovered));
        PlayerPrefs.Save();
    }
}
