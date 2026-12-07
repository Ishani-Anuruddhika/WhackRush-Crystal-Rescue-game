
using System.Collections;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public static TargetSpawner Instance;

    [Header("Target Settings")]
    public GameObject crystalPrefab;

    public float targetLifetime = 3f;
    public float spawnInterval = 0.5f;

    [Header("Spawn Area")]
    public float spawnRangeX = 12f;
    public float spawnRangeZ = 12f;
    public float spawnHeight = 1.5f;

    private GameObject currentTarget;
    private Coroutine spawnRoutine;

    private void Awake()
    {
        Instance = this;
    }

    public void StartSpawning()
    {
        StopSpawning();

        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (GameManager.Instance != null &&
               GameManager.Instance.isPlaying)
        {
            if (currentTarget == null)
            {
                SpawnTarget();
            }

            yield return new WaitForSeconds(targetLifetime);

            if (currentTarget != null)
            {
                CrystalTarget target =
                    currentTarget.GetComponent<CrystalTarget>();

                if (target != null)
                {
                    target.Miss();
                }

                currentTarget = null;
            }

            if (GameManager.Instance == null ||
                !GameManager.Instance.isPlaying)
                break;

            yield return new WaitForSeconds(spawnInterval);
        }

        spawnRoutine = null;
    }

    private void SpawnTarget()
    {
        if (crystalPrefab == null)
        {
            Debug.LogError("Crystal Prefab is missing!");
            return;
        }

        Vector3 spawnPosition = new Vector3(
            Random.Range(-spawnRangeX, spawnRangeX),
            spawnHeight,
            Random.Range(-spawnRangeZ, spawnRangeZ)
        );

        currentTarget = Instantiate(
            crystalPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Debug.Log("NEW CRYSTAL SPAWNED!");
    }

    public void TargetHit(CrystalTarget target)
    {
        if (currentTarget == target.gameObject)
        {
            currentTarget = null;
            Destroy(target.gameObject);
        }
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }

        if (currentTarget != null)
        {
            Destroy(currentTarget);
            currentTarget = null;
        }
    }
}
