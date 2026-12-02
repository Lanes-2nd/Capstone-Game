
using UnityEngine;

public class BarrelAbility : MonoBehaviour
{
    public GameObject barrelPrefab;
    public PathManager pathManager;

    public int purchaseCost = 400;

    public void PurchaseBarrel()
    {
        MoneyManager money =
            FindFirstObjectByType<MoneyManager>();

        if (money == null)
            return;

        if (!money.SpendMoney(purchaseCost))
            return;

        if (pathManager == null ||
            pathManager.pathPoints.Count == 0)
            return;

        GameObject barrel = Instantiate(
            barrelPrefab,
            pathManager.pathPoints[0],
            Quaternion.identity
        );

        barrel.GetComponent<BarrelProjectile>()
            .SetPath(pathManager.pathPoints);
    }
}
