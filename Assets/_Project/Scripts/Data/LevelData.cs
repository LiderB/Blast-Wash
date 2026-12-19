using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Wash/Level Data")]
public class LevelData : ScriptableObject
{
    [SerializeField] GameObject objectPrefab;
    [Min(0.1f)]
    [SerializeField] float waterCapacity = 10f;
    [Range(0f, 1f)]
    [SerializeField] float twoStarWater = 0.2f;
    [Range(0f, 1f)]
    [SerializeField] float threeStarWater = 0.4f;

    public GameObject ObjectPrefab => objectPrefab;
    public float WaterCapacity => waterCapacity;
    public float TwoStarWater => twoStarWater;
    public float ThreeStarWater => threeStarWater;

    private void OnValidate()
    {
        threeStarWater = Mathf.Max(threeStarWater, twoStarWater);
    }
}
