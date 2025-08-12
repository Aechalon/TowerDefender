using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class WallMountHandler : UnitUIHandler
{
    public WallMount SelectedWallMount { get; set; }
    public Button PurchaseButton { get; set; }  
    public List<Toggle> MountToggle = new List<Toggle>();
    public Toggle SkipToggle { get; set; }
    public int selectedMount = -1;
    public override void Start()
    {
        UIElement = GetComponentsInChildren<UnitHandlerElement>();
        if (UIElement == null || UIElement.Length == 0)
        {
            Debug.LogError("No UnitHandlerElements found in children!");
            return;
        }
        
        TotalCost = 0;

        SkipToggle = GetToggle(UnitHandlerElement.Content.ElementO);
        MountToggle = GetToggleList(UnitHandlerElement.Content.ElementSubF);
        PurchaseButton = GetButton(UnitHandlerElement.Content.ElementJ);

        if (GetButton(UnitHandlerElement.Content.ElementL) != null)
            SetAction(UnitHandlerElement.Content.ElementL, () => Cancel());
        
        if (PurchaseButton != null)
            SetAction(UnitHandlerElement.Content.ElementJ, () => ProceedCanvas());

        OnCostChanged += UpdateCanvas;
        Player.Instance.OnPurchase += UpdateCanvas;

        if (PurchaseButton == null) return;
        PurchaseButton.interactable = Player.Instance.PlayerGold.Gold >= Unit.Archer.BaseCost && selectedMount != -1;
    }
    public void SetPlayerWallMount(int i)
    {
        selectedMount = selectedMount == i? -1   : i;
        Player.Instance.SelectedMount = selectedMount;
       
        float attackSpeed = 0;
        float totalDamage = 0;
        float cost = 0;
        switch (selectedMount)
        {
            case -1:
                break;
            case 0:
                #region ArcherBuff
                float archerSpeedUpgrade = Unit.Archer.AttackSpeed 
                    * (GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherSpeed) * .1f);
                float archerDamageUpgrade = Unit.Archer.Damage
                    * (GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherDamage) * .1f);
                #endregion
                attackSpeed = Unit.Archer.AttackSpeed - archerSpeedUpgrade;
                totalDamage = archerDamageUpgrade;
                cost = Unit.Archer.BaseCost;
                break;
        }


        SetUnitHandlerText(UnitHandlerElement.Content.ElementI, cost.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementN, totalDamage.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementM, attackSpeed.ToString());
        OnCostChanged();
    }

    public void StartCanvas(WallMount wallMount)
    {
        base.StartCanvas(null);
        SelectedWallMount = wallMount;
        if (selectedMount >= 0 && selectedMount < MountToggle.Count)
            MountToggle[selectedMount].isOn = true;
        if (PurchaseButton == null) return;
        PurchaseButton.interactable =  Player.Instance.PlayerGold.Gold >= Unit.Archer.BaseCost && selectedMount != -1;
    }

    public override void Cancel()
    {
        ResetCanvas();
        base.Cancel();
    }
    public override void ProceedCanvas()
    {
        if (Player.Instance.PlayerGold.Gold < Unit.Archer.BaseCost)
        {
            PurchaseButton.interactable = false;
            return;
        }
        SelectedWallMount.SpawnUnit(Player.Instance.SelectedMount);
        Player.Instance.SetPlayerOnMenu(false);
        gameObject.SetActive(false);
        ResetCanvas();
        // Add SFX
    }
    public override void UpdateCanvas()
    {
        PurchaseButton.interactable = Player.Instance.PlayerGold.Gold >= Unit.Archer.BaseCost && selectedMount != -1;
           
    }
    public void ResetCanvas()
    {
        PurchaseButton.interactable = false;
        Player.Instance.SetPlayerOnMenu(false);
    }
}
