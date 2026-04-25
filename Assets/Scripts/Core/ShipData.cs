using UnityEngine;

[CreateAssetMenu(fileName = "ShipData", menuName = "SpaceGame/ShipData")]
public class ShipData : ScriptableObject
{
    public float maxShield;
    public float maxArmor;
    public float maxHull;
    public float speed;
    public float maxCapacitor;
}
