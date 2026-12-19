using System;
using UnityEngine;

public class WaterTank : MonoBehaviour
{
    [SerializeField] float maxTankCapacity = 10f;
    [SerializeField] float currentWaterAmount; 
    public float CurrentWaterAmount => currentWaterAmount;
    public event Action Emptied;
    public bool IsEmpty => currentWaterAmount <= 0;
    public float MaxCapacity => maxTankCapacity;

    private void Awake()
    {
        currentWaterAmount = maxTankCapacity;
    }


    public void UseWater(float amount)
    {
        if(IsEmpty) { return; }
        currentWaterAmount -= amount;
        currentWaterAmount = Mathf.Clamp(currentWaterAmount, 0, maxTankCapacity);

        if(IsEmpty)
        {
            OnEmptied();
        }

    }

    void OnEmptied()
    {
        Emptied?.Invoke();
        Debug.Log("TANK EMPTIED");
    }

    

    public void Fill(float capacity)
    {
        maxTankCapacity = Mathf.Max(capacity, 0f);
        currentWaterAmount = maxTankCapacity;
    }

}
