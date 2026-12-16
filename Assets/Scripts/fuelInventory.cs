using UnityEngine;
public class FuelInventory : MonoBehaviour
{
    [Header("Fuel Can")]
    public bool hasFuelCan = false;
    public bool CollectFuelCan()
    {
        if (hasFuelCan)
        {
            Debug.Log("You already have a fuel can!");
            return false;
        }
        hasFuelCan = true;
        Debug.Log("Fuel can collected!");
        return true;
    }
    public bool UseFuelCan()
    {
        if (!hasFuelCan)
        {
            return false;
        }
        hasFuelCan = false;
        Debug.Log("Fuel can used!");
        return true;
    }
}