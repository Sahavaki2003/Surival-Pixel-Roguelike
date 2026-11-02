using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/AudioLibrary")]
public class AudioLibrary : ScriptableObject
{
    [SerializeField] private AudioClip audioClips;
    [SerializeField] private string audioNames;
    [SerializeField] private float audioVolume;

    public AudioClip AudioClips => audioClips;
    public string AudioNames => audioNames;
    public float AudioVolume => audioVolume;
}
