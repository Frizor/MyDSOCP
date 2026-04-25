using UnityEngine;

public enum ProjectileTeam { Player, Enemy }

[RequireComponent(typeof(Collider))]
public class ProjectileDamage : MonoBehaviour
{
    public ProjectileTeam team;
    public SpaceCombatDirector3D director;
    public float enemyProjectileDamage = 8f;
    public string enemySourceName = "unknown";
}
