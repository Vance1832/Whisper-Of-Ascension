using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    public CollectibleTracker tracker;
    public CaseManager caseManager;
    public QuizManager quizManager;
    public StoryUI storyUI;
    public AudioClip pickupSfx;
    public GameObject pickupVfxPrefab;
    public GameObject idleVfxObject;
    public Renderer emissiveRenderer;
    public string emissionColorProperty = "_EmissionColor";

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

        if (idleVfxObject != null)
        {
            idleVfxObject.SetActive(false);
        }

        if (emissiveRenderer != null && emissiveRenderer.material != null)
        {
            emissiveRenderer.material.DisableKeyword("_EMISSION");
            if (emissiveRenderer.material.HasProperty(emissionColorProperty))
            {
                emissiveRenderer.material.SetColor(emissionColorProperty, Color.black);
            }
        }

        if (tracker == null)
        {
            tracker = FindFirstObjectByType<CollectibleTracker>();
        }

        if (tracker != null)
        {
            tracker.Add(1);
        }

        if (caseManager == null)
        {
            caseManager = FindFirstObjectByType<CaseManager>();
        }

        if (quizManager == null)
        {
            quizManager = FindFirstObjectByType<QuizManager>();
        }

        if (caseManager != null && quizManager != null)
        {
            if (storyUI == null)
            {
                storyUI = FindFirstObjectByType<StoryUI>();
            }
            caseManager.storyUI = storyUI;
            caseManager.ShowHintForStage(quizManager.CurrentStage);
        }

        if (pickupVfxPrefab != null)
        {
            GameObject vfx = Instantiate(pickupVfxPrefab, transform.position, Quaternion.identity);
            // Ensure particles play even if prefab has Play On Awake disabled
            ParticleSystem[] systems = vfx.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Play(true);
            }
        }

        if (pickupSfx != null)
        {
            AudioSource.PlayClipAtPoint(pickupSfx, transform.position);
        }

        Destroy(gameObject);
    }
}
