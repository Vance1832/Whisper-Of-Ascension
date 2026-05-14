using System.Collections.Generic;
using UnityEngine;

public class CaseManager : MonoBehaviour
{
    public enum CaseStage
    {
        Identity = 0,
        Death = 1,
        Ritual = 2
    }
    public CasePool pool;
    // CaseDatabase removed; using CasePool only.
    public bool avoidRepeatInSession = true;
    public StoryUI storyUI;

    // Legacy case index tracking removed.
    // Legacy hintIndex removed; stage-specific indices used.
    private IdentityOption currentIdentityOption;
    private DeathOption currentDeathOption;
    private RitualOption currentRitualOption;
    private int identityHintIndex = 0;
    private int deathHintIndex = 0;
    private int ritualHintIndex = 0;

    public string CurrentIdentity { get; private set; }
    public string CurrentDeath { get; private set; }
    public string CurrentRitual { get; private set; }

    private void Start()
    {
        PickRandomCase();
    }

    public void PickRandomCase()
    {
        if (pool != null && (pool.identities.Count > 0 && pool.deaths.Count > 0 && pool.rituals.Count > 0))
        {
            PickFromPool();
            return;
        }

        return;
    }

    private void PickFromPool()
    {
        currentIdentityOption = pool.identities[Random.Range(0, pool.identities.Count)];
        currentDeathOption = pool.deaths[Random.Range(0, pool.deaths.Count)];
        currentRitualOption = pool.rituals[Random.Range(0, pool.rituals.Count)];

        CurrentIdentity = currentIdentityOption.name;
        CurrentDeath = currentDeathOption.name;
        CurrentRitual = currentRitualOption.name;

        identityHintIndex = 0;
        deathHintIndex = 0;
        ritualHintIndex = 0;
    }

    public string GetNextHint()
    {
        if (currentIdentityOption != null)
        {
            if (currentIdentityOption.hints != null && identityHintIndex < currentIdentityOption.hints.Count)
            {
                return currentIdentityOption.hints[identityHintIndex++];
            }

            if (currentDeathOption != null && currentDeathOption.hints != null && deathHintIndex < currentDeathOption.hints.Count)
            {
                return currentDeathOption.hints[deathHintIndex++];
            }

            if (currentRitualOption != null && currentRitualOption.hints != null && ritualHintIndex < currentRitualOption.hints.Count)
            {
                return currentRitualOption.hints[ritualHintIndex++];
            }
        }

        return string.Empty;
    }

    public string GetNextHintForStage(CaseStage stage)
    {
        switch (stage)
        {
            case CaseStage.Identity:
                if (currentIdentityOption != null && currentIdentityOption.hints != null && identityHintIndex < currentIdentityOption.hints.Count)
                {
                    return currentIdentityOption.hints[identityHintIndex++];
                }
                break;
            case CaseStage.Death:
                if (currentDeathOption != null && currentDeathOption.hints != null && deathHintIndex < currentDeathOption.hints.Count)
                {
                    return currentDeathOption.hints[deathHintIndex++];
                }
                break;
            case CaseStage.Ritual:
                if (currentRitualOption != null && currentRitualOption.hints != null && ritualHintIndex < currentRitualOption.hints.Count)
                {
                    return currentRitualOption.hints[ritualHintIndex++];
                }
                break;
        }

        return string.Empty;
    }

    public void ShowHintForStage(CaseStage stage)
    {
        if (storyUI == null)
        {
            storyUI = FindFirstObjectByType<StoryUI>();
        }

        string hint = GetNextHintForStage(stage);
        if (!string.IsNullOrWhiteSpace(hint) && storyUI != null)
        {
            storyUI.ShowHint(hint);
        }
    }
    public void ShowHint()
    {
        if (storyUI == null)
        {
            storyUI = FindFirstObjectByType<StoryUI>();
        }

        string hint = GetNextHint();
        if (!string.IsNullOrWhiteSpace(hint) && storyUI != null)
        {
            storyUI.ShowHint(hint);
        }
    }
}
