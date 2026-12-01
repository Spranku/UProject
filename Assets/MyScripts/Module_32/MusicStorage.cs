using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MusicStorage : MonoBehaviour
{
    [Serializable]
    public struct SoundEntry
    {
        public Int16 index;
        public string name;
        public AudioClip clip;
    }

    [SerializeField]
    private List<SoundEntry> musicList = new List<SoundEntry>();

    public Dictionary<string, AudioClip> musicMap = new Dictionary<string, AudioClip>();
    public List<SoundEntry> MusicList => musicList;
    public int Count => musicList.Count;

    private void Awake()
    {
        foreach (var entry in musicList)
        {
            if (!musicMap.ContainsKey(entry.name))
                musicMap.Add(entry.name, entry.clip);
            else
                Debug.LogWarning($"Duplicate of key in musicList: {entry.name}");
        }
    }
}

