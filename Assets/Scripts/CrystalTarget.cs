using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalTarget : MonoBehaviour
{
    [Header("Crystal Settings")]
    public int points = 10;

    private bool hasBeenHit = false;

    public void Hit()
    {
        if (hasBeenHit)
            return;

        if (GameManager.Instance == null ||
            !GameManager.Instance.isPlaying)
            return;

        hasBeenHit = true;

        GameManager.Instance.AddScore(points);

        Debug.Log("CRYSTAL HIT!");

        if (TargetSpawner.Instance != null)
        {
            TargetSpawner.Instance.TargetHit(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Miss()
    {
        if (hasBeenHit)
            return;

        hasBeenHit = true;

        Debug.Log("CRYSTAL MISSED!");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseLife();
        }

        Destroy(gameObject);
    }
}
