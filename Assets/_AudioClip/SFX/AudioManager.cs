using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioLibrary enemyDie;
    [SerializeField] private AudioLibrary playerDie;
    [SerializeField] private AudioLibrary enemyHit;
    [SerializeField] private AudioLibrary PistolShoot;

    void OnEnable()
    {
        Player.PlayerDie += PlayPlayerDie;
        Enemy.EnemyDie += PlayEnemyDie;
    }
    private void OnDestroy()
    {
        Player.PlayerDie -= PlayPlayerDie;
        Enemy.EnemyDie -= PlayEnemyDie;
    }

    public void PlayEnemyDie(Enemy enemy)
    {
        AudioSource.PlayClipAtPoint(enemyDie.AudioClips, Camera.main.transform.position, enemyDie.AudioVolume);
    }

    public void PlayPlayerDie()
    {
        AudioSource.PlayClipAtPoint(playerDie.AudioClips, Camera.main.transform.position, playerDie.AudioVolume);
    }

    public void PlayEnemyHit()
    {
        AudioSource.PlayClipAtPoint(enemyHit.AudioClips, Camera.main.transform.position, enemyHit.AudioVolume);
    }

    public void PlayPistolShoot()
    {
        AudioSource.PlayClipAtPoint(PistolShoot.AudioClips, Camera.main.transform.position, PistolShoot.AudioVolume);
    }
}
