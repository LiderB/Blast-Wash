using UnityEngine;

public class TestCleanliness : MonoBehaviour
{
    [SerializeField] CleanlinessTracker cleanlinessTracker;
    void CleaningDone()
    {
        Debug.Log("Cleaning Done!!");
    }
    private void OnEnable()
    {
        cleanlinessTracker.FullyCleaned += CleaningDone;
    }

    private void OnDisable()
    {
        cleanlinessTracker.FullyCleaned -= CleaningDone;
    }
}
