using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitPortal : MonoBehaviour
{
    public CollectibleTracker tracker;
    public GameUIManager uiManager;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (tracker == null)
        {
            tracker = FindFirstObjectByType<CollectibleTracker>();
        }

        if (uiManager == null)
        {
            uiManager = FindFirstObjectByType<GameUIManager>();
        }

        if (tracker != null && tracker.IsComplete)
        {
            if (uiManager != null)
            {
                uiManager.ShowWin();
            }
        }
    }
}
