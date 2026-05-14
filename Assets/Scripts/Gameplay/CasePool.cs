using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "WhisperOfAscension/Case Pool")]
public class CasePool : ScriptableObject
{
    public List<IdentityOption> identities = new List<IdentityOption>();
    public List<DeathOption> deaths = new List<DeathOption>();
    public List<RitualOption> rituals = new List<RitualOption>();
}

[System.Serializable]
public class IdentityOption
{
    public string name;
    [TextArea(2, 4)]
    public List<string> hints = new List<string>();
}

[System.Serializable]
public class DeathOption
{
    public string name;
    [TextArea(2, 4)]
    public List<string> hints = new List<string>();
}

[System.Serializable]
public class RitualOption
{
    public string name;
    [TextArea(2, 4)]
    public List<string> hints = new List<string>();
}
