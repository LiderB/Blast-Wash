using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelData level;
    [SerializeField] Transform spawnPoint;
    [SerializeField] WaterTank waterTank;
    [SerializeField] Hose hose;

    GameObject spawnedObject;

    private void Start()
    {
        if (level == null || level.ObjectPrefab == null || spawnPoint == null || waterTank == null || hose == null)
        {
            Debug.LogError("LevelManager references are not assigned", this);
            enabled = false;
            return;
        }

        LoadLevel(level);
    }

    void LoadLevel(LevelData levelData)
    {
        spawnedObject = Instantiate(levelData.ObjectPrefab, spawnPoint.position, spawnPoint.rotation);
        waterTank.Fill(levelData.WaterCapacity);
    }
}