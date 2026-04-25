using UnityEngine;

// Bridge to invoke SpaceGameManager perks from UI created in editor (GameSceneBaseline)
public static class SpaceGameBridge
{
    public static void ApplyPerkStatic(int idx)
    {
        var mgr = Object.FindObjectOfType<SpaceGameManager>();
        if (mgr != null) mgr.ApplyPerk(idx);
        else Debug.LogWarning("SpaceGameManager not found in scene when applying perk");
    }
}
