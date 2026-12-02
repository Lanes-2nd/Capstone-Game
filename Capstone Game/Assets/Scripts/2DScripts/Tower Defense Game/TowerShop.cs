
using UnityEngine;

public class TowerShop : MonoBehaviour
{
    public TowerPlacementManager placementManager;
    public BarrelAbility barrelAbility;

    public void BuyBasicTower()
    {
        placementManager.SelectBasicTower();
    }

    public void BuySpikeFactory()
    {
        placementManager.SelectSpikeFactory();
    }

    public void BuyWaterTower()
    {
        placementManager.SelectWaterTower();
    }

    public void BuyFireTower()
    {
        placementManager.SelectFireTower();
    }

    public void BuyBarrel()
    {
        barrelAbility.PurchaseBarrel();
    }
}
