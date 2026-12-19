using System;
using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    const float MaxCleanlinessBeforeWin = 0.99f;

    [SerializeField] LevelData level;
    [SerializeField] Transform spawnPoint;
    [SerializeField] WaterTank waterTank;
    [SerializeField] Hose hose;
    [Tooltip("Seconds to wait after the tank empties, so water still in the air can finish the job.")]
    [SerializeField] float lossGraceTime = 0.5f;

    GameObject spawnedObject;
    CleanlinessTracker[] trackers;
    float[] weights;
    float totalWeight;
    int cleanedCount;
    bool isLevelOver;

    public event Action<int> LevelWon;
    public event Action LevelLost;

    public float Cleanliness
    {
        get
        {
            if (trackers == null || trackers.Length == 0 || totalWeight <= 0f) { return 0f; }

            float weightedSum = 0f;
            for (int i = 0; i < trackers.Length; i++)
            {
                weightedSum += trackers[i].Cleanliness * weights[i];
            }
            float average = weightedSum / totalWeight;

            bool allClean = cleanedCount >= trackers.Length;
            return allClean ? 1f : Mathf.Min(average, MaxCleanlinessBeforeWin);
        }
    }

    private void Start()
    {
        if (level == null || level.ObjectPrefab == null || spawnPoint == null || waterTank == null || hose == null)
        {
            Debug.LogError("LevelManager references are not assigned", this);
            enabled = false;
            return;
        }

        waterTank.Emptied += OnTankEmptied;
        LoadLevel(level);
    }

    private void OnDestroy()
    {
        if (waterTank != null) { waterTank.Emptied -= OnTankEmptied; }
        UnsubscribeTrackers();
    }

    void LoadLevel(LevelData levelData)
    {
        isLevelOver = false;
        cleanedCount = 0;

        spawnedObject = Instantiate(levelData.ObjectPrefab, spawnPoint.position, spawnPoint.rotation);
        waterTank.Fill(levelData.WaterCapacity);
        hose.enabled = true;

        trackers = spawnedObject.GetComponentsInChildren<CleanlinessTracker>();
        if (trackers.Length == 0)
        {
            Debug.LogError($"{levelData.name} has no CleanlinessTracker", this);
            return;
        }

        weights = new float[trackers.Length];
        totalWeight = 0f;
        for (int i = 0; i < trackers.Length; i++)
        {
            DirtSurface surface = trackers[i].GetComponent<DirtSurface>();
            weights[i] = surface != null ? surface.AreaWeight : 0f;
            totalWeight += weights[i];
            trackers[i].FullyCleaned += OnPartCleaned;
        }
    }

    void UnsubscribeTrackers()
    {
        if (trackers == null) { return; }
        foreach (CleanlinessTracker tracker in trackers)
        {
            if (tracker != null) { tracker.FullyCleaned -= OnPartCleaned; }
        }
    }

    void OnPartCleaned()
    {
        cleanedCount++;
        if (!isLevelOver && cleanedCount >= trackers.Length)
        {
            Win();
        }
    }

    void OnTankEmptied()
    {
        if (!isLevelOver)
        {
            StartCoroutine(LoseAfterGrace());
        }
    }

    IEnumerator LoseAfterGrace()
    {
        yield return new WaitForSeconds(lossGraceTime);
        if (!isLevelOver)
        {
            EndLevel();
            Debug.Log("Level lost");
            LevelLost?.Invoke();
        }
    }

    void Win()
    {
        EndLevel();
        int stars = CalculateStars();
        Debug.Log($"Level won with {stars} stars");
        LevelWon?.Invoke(stars);
    }

    void EndLevel()
    {
        isLevelOver = true;
        hose.enabled = false;
    }

    int CalculateStars()
    {
        float remaining = waterTank.MaxCapacity > 0f ? waterTank.CurrentWaterAmount / waterTank.MaxCapacity : 0f;
        int stars = 1;
        if (remaining >= level.TwoStarWater) { stars++; }
        if (remaining >= level.ThreeStarWater) { stars++; }
        return stars;
    }
}