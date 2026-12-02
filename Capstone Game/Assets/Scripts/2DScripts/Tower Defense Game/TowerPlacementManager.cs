
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TowerPlacementManager : MonoBehaviour
{
    public Camera gameCamera;

    public Tilemap buildableTilemap;
    public Tilemap waterTilemap;
    public Tilemap pathTilemap;

    public MoneyManager moneyManager;

    public GameObject basicTowerPrefab;
    public GameObject spikeFactoryPrefab;
    public GameObject waterTowerPrefab;
    public GameObject fireTowerPrefab;

    public int basicCost = 100;
    public int spikeCost = 175;
    public int waterCost = 250;
    public int fireCost = 300;

    private GameObject selectedPrefab;
    private int selectedCost;
    private bool waterAllowed;

    private HashSet<Vector3Int> occupiedCells =
        new HashSet<Vector3Int>();

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PlaceTower();
        }

        if (Input.GetMouseButtonDown(1))
        {
            SellTower();
        }
    }

    public void SelectBasicTower()
    {
        SelectTower(basicTowerPrefab, basicCost, false);
    }

    public void SelectSpikeFactory()
    {
        SelectTower(spikeFactoryPrefab, spikeCost, false);
    }

    public void SelectWaterTower()
    {
        SelectTower(waterTowerPrefab, waterCost, true);
    }

    public void SelectFireTower()
    {
        SelectTower(fireTowerPrefab, fireCost, false);
    }

    void SelectTower(GameObject prefab, int cost, bool canUseWater)
    {
        selectedPrefab = prefab;
        selectedCost = cost;
        waterAllowed = canUseWater;
    }

    void PlaceTower()
    {
        if (selectedPrefab == null)
            return;

        Vector3 mousePosition = gameCamera.ScreenToWorldPoint(
            Input.mousePosition
        );

        Vector3Int cell = buildableTilemap.WorldToCell(mousePosition);

        bool isWater = waterTilemap.HasTile(cell);
        bool isBuildable = buildableTilemap.HasTile(cell);
        bool isPath = pathTilemap.HasTile(cell);

        if (isPath || occupiedCells.Contains(cell))
            return;

        if (isWater && !waterAllowed)
            return;

        if (!isWater && !isBuildable)
            return;

        if (!moneyManager.SpendMoney(selectedCost))
            return;

        Vector3 position = buildableTilemap.GetCellCenterWorld(cell);

        GameObject tower = Instantiate(
            selectedPrefab,
            position,
            Quaternion.identity
        );

        TowerBase towerBase = tower.GetComponent<TowerBase>();

        if (towerBase != null)
            towerBase.purchaseCost = selectedCost;

        occupiedCells.Add(cell);
    }

    void SellTower()
    {
        Vector3 mousePosition = gameCamera.ScreenToWorldPoint(
            Input.mousePosition
        );

        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit == null)
            return;

        TowerBase tower = hit.GetComponentInParent<TowerBase>();

        if (tower == null)
            return;

        Vector3Int cell = buildableTilemap.WorldToCell(
            tower.transform.position
        );

        int refund = Mathf.RoundToInt(
            tower.purchaseCost * 0.7f
        );

        moneyManager.AddMoney(refund);

        occupiedCells.Remove(cell);

        Destroy(tower.gameObject);
    }
}
