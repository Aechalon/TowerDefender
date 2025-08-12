using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitHandler : UnitUIHandler
{
    public Button[] HeroButton { get; private set; }
    public int[] UnitCost { get; private set; }
    public TextMeshProUGUI[] BreakdownText { get; private set; }
    public TextWarning[] WarningText { get; private set; }
    public override void Start()
    {
        UIElement = GetComponentsInChildren<UnitHandlerElement>();

        WarningText = new TextWarning[]
        {
            GetText(UnitHandlerElement.Content.AddElementD).GetComponent<TextWarning>()
        };

        BreakdownText = new TextMeshProUGUI[]
        {
            GetText(UnitHandlerElement.Content.ElementCostP),
            GetText(UnitHandlerElement.Content.ElementCostD),
            GetText(UnitHandlerElement.Content.ElementCostE),
            GetText(UnitHandlerElement.Content.ElementCostH),
            GetText(UnitHandlerElement.Content.ElementCostG),
            GetText(UnitHandlerElement.Content.ElementCostF),
        };
        UnitCost = new int[BreakdownText.Length];
        if (UIElement == null || UIElement.Length == 0)
        {
            Debug.LogError("No UnitHandlerElements found in children!");
            return;
        }
        TotalCost = 0;
        SetAction(UnitHandlerElement.Content.ElementSubF, () => AddHeroLevel(Hero.GateHero.ArcherHero));
        SetAction(UnitHandlerElement.Content.ElementSubG, () => AddHeroLevel(Hero.GateHero.BomberHero));
        SetAction(UnitHandlerElement.Content.ElementSubH, () => AddHeroLevel(Hero.GateHero.HealerHero));
        SetAction(UnitHandlerElement.Content.AddElementP, () => ModifyGateLevel(true));
        SetAction(UnitHandlerElement.Content.RemoveElementP, () => ModifyGateLevel(false));
        SetAction(UnitHandlerElement.Content.AddElementD, () => ModifyArcherUnit(true));
        SetAction(UnitHandlerElement.Content.RemoveElementD, () => ModifyArcherUnit(false));
        SetAction(UnitHandlerElement.Content.AddElementE, () => ModifyCannonUnit(true));
        SetAction(UnitHandlerElement.Content.RemoveElementE, () => ModifyCannonUnit(false));
        SetAction(UnitHandlerElement.Content.ElementF, () => AddHero(0));
        SetAction(UnitHandlerElement.Content.ElementG, () => AddHero(1));
        SetAction(UnitHandlerElement.Content.ElementH, () => AddHero(2));
        SetAction(UnitHandlerElement.Content.ElementJ, () => ProceedCanvas());
        SetAction(UnitHandlerElement.Content.ElementL, () => Cancel());
        GetButton(UnitHandlerElement.Content.ElementC).interactable = false;
        HeroButton = new Button[] {
            GetButton(UnitHandlerElement.Content.ElementF),
            GetButton(UnitHandlerElement.Content.ElementG),
            GetButton(UnitHandlerElement.Content.ElementH)
        };
        DisplayPlayerData();
        OnCostChanged += UpdateCanvas;
        Player.Instance.OnPurchase += UpdateCanvas;

    }

    public override void StartCanvas(Gate gate)
    {
        base.StartCanvas(gate);
        StartCoroutine(SetupCanvas());
   
    }
    private void CostEstimation()
    {
        int potentialLevel = 1;
        int[] potHeroCost = new int[HeroUpgrade.Length];
        for (int i = 0; i < HeroUpgrade.Length; i++)
        {
            potHeroCost[i] = CurrentUnit.GateHero == Hero.GateHero.Empty ?
                100 : GetHeroUpgradeCost(i, HeroUpgrade[i] + potentialLevel);
        }
 
        int[] potCost = new int[]
        {
            GetGateUpgradeCost(NewUnit.GateLevel + 1),
            GateUnit.GetUnitCost(0),
            GateUnit.GetUnitCost(1),
            potHeroCost[0],
            potHeroCost[1],
            potHeroCost[2],
        };
        UpdateBreakdown(potCost);

    }
    private IEnumerator SetupCanvas()
    {
        yield return new WaitUntil(() => UIElement != null);
       
        DisplayPlayerData();

        GetButton(UnitHandlerElement.Content.AddElementE).transform.parent.gameObject.SetActive(CurrentGate.IsLargeGate);
        int[] heroDeployCount = new int[3];
        for (int gateIndex = 0; gateIndex < Player.Instance.GateHero.Length; gateIndex++)
        {
            Hero.GateHero deployedHero = Player.Instance.PlayerUnit[gateIndex].GateHero;
            if (deployedHero != Hero.GateHero.Empty)
                heroDeployCount[(int)deployedHero]++;
            
        }
        for (int i= 0; i < HeroButton.Length; i++)
        {
            HeroButton[i].interactable = !Player.Instance.DeadHero[i];
            HeroButton[i].transform.GetChild(HeroButton[i].transform.childCount - 1)
                .gameObject.SetActive(!HeroButton[i].IsInteractable());
        }
        for (int i = 0; i < HeroDeployed.Length; i++)
            HeroDeployed[i] = false;

        UpdateCanvas();

    }

    public override void DisplayPlayerData()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.AddElementP,
            CurrentUnit.GateLevel.ToString());

        SetUnitHandlerText(UnitHandlerElement.Content.ElementA,
            CurrentUnit.GateHealth.ToString());

        SetUnitHandlerText(UnitHandlerElement.Content.ElementB,
            CurrentUnit.GateMaxHealth.ToString());

        SetUnitHandlerText(UnitHandlerElement.Content.AddElementD,
            CurrentUnit.Archers.ToString()
            + "/" + CurrentUnit.MaxArchers);

        SetUnitHandlerText(UnitHandlerElement.Content.AddElementE,
            CurrentUnit.Cannons.ToString() + "/" + CurrentUnit.MaxCannons);
        
        CheckHeroToggle();
        string heroAPassive = "+" + HeroSkill.GetPassive(HeroSkill.Passive.ARCHER_SPEED) * 100 + "";
        string heroBPassive = "+" + HeroSkill.GetPassive(HeroSkill.Passive.CANNON_DAMAGE) * 10 + "";
        string heroCPassive = "+" + HeroSkill.GetPassive(HeroSkill.Passive.GATE_HEALTH) * 100 + "%";
        SetUnitHandlerText(UnitHandlerElement.Content.ElementF, heroAPassive);
        SetUnitHandlerText(UnitHandlerElement.Content.ElementG, heroBPassive);
        SetUnitHandlerText(UnitHandlerElement.Content.ElementH, heroCPassive);
        SetUnitHandlerLegacyText(UnitHandlerElement.Content.ElementF, HeroSkill.Passive.ARCHER_SPEED.ToString().Replace('_', ' '));
        SetUnitHandlerLegacyText(UnitHandlerElement.Content.ElementG, HeroSkill.Passive.CANNON_DAMAGE.ToString().Replace('_', ' '));
        SetUnitHandlerLegacyText(UnitHandlerElement.Content.ElementH, HeroSkill.Passive.GATE_HEALTH.ToString().Replace('_', ' '));
        base.DisplayPlayerData();

    }

    public void ModifyGateLevel(bool state)
    {
        int totalArchers = NewUnit.Archers + CurrentUnit.Archers;
        int currentLevel = CurrentUnit.GateLevel + NewUnit.GateLevel;
        
        int baseArcher = CurrentGate.IsLargeGate ? LargeGate.AllowedArchers : SmallGate.AllowedArchers;
        if  (!state && totalArchers > baseArcher * (currentLevel -1))
        {
            WarningText[0].TriggerWarning();
            return;
        }
        NewUnit.GateLevel += state ? 1 : -1;
        int currentUpgradeCost = GetGateUpgradeCost(NewUnit.GateLevel);

        if (NewUnit.GateLevel + CurrentUnit.GateLevel <= CurrentUnit.GateLevel)
            currentUpgradeCost = 0;

        UnitCost[0] = currentUpgradeCost;
        NewUnit.GateMaxHealth += state ? LargeGate.BaseHealthUpgrade : -LargeGate.BaseHealthUpgrade;
   

        int maxArchers = (CurrentGate.IsLargeGate 
            ? LargeGate.AllowedArchers 
            : SmallGate.AllowedArchers);

        // Archer limited
        // NewUnit.MaxArchers += state ? maxArchers : -maxArchers;
        SetUnitHandlerText(UnitHandlerElement.Content.ElementB, NewUnit.GateMaxHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.AddElementP, (CurrentUnit.GateLevel + NewUnit.GateLevel).ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.AddElementD,
                (CurrentUnit.Archers + NewUnit.Archers).ToString()
                + "/" + (CurrentUnit.MaxArchers + NewUnit.MaxArchers));
        OnCostChanged();
    }

    public int GetHeroUpgradeCost(Hero.GateHero hero, int level)
    {
        int costMultiplier = 100;
        int currentHeroLevel = GateUnit.GetHeroLevel(hero) + level;
        int newLevel = currentHeroLevel;
        if (level == 0) return 0;
        return (newLevel * newLevel + 1) / 2 * costMultiplier;
    }
    public int GetHeroUpgradeCost(int heroIndex, int level)
    {
        int costMultiplier = 100;
        int currentHeroLevel = GateUnit.GetHeroLevel(heroIndex) + level;
        int newLevel = currentHeroLevel;
        if (level == 0) return 0;
        return (newLevel * newLevel + 1) / 2 * costMultiplier;

    }
    public int GetGateUpgradeCost(int level)
    {
        int costMultiplier = 100;
        int currentGateLevel = Player.Instance.PlayerUnit[CurrentUnit.GateID].GateLevel + level;
        int newLevel = currentGateLevel;
        if (newLevel == 0) return 0;
        return (newLevel * newLevel + 1) / 2 * costMultiplier;
    }
    public void ModifyArcherUnit(bool state)
    {
        NewUnit.Archers += state ? 1 : -1;
        int totalArchers = (CurrentUnit.Archers + NewUnit.Archers);
        int maxArcher = NewUnit.MaxArchers + CurrentUnit.MaxArchers;      
        int currentUnitCost = GateUnit.GetUnitCost(0) * NewUnit.Archers;  
        SetUnitHandlerText(UnitHandlerElement.Content.AddElementD,
        totalArchers.ToString() + "/" + maxArcher);
        UnitCost[1] = currentUnitCost;
        OnCostChanged();

    }
    public void ModifyCannonUnit(bool state)
    {
        NewUnit.Cannons += state ? 1 : -1;
        int totalCannons = (CurrentUnit.Cannons + NewUnit.Cannons);
        int maxCannon =  NewUnit.MaxCannons + CurrentUnit.MaxCannons;

        int currentUnitCost = GateUnit.GetUnitCost(1) * NewUnit.Cannons;
        SetUnitHandlerText(UnitHandlerElement.Content.AddElementE,
        totalCannons.ToString()
        + "/" + maxCannon);
        UnitCost[2] = currentUnitCost;
        OnCostChanged();

    }
    public void CheckHeroToggle()
    {
        for (int i = 0; i < HeroButton.Length; i++)
            HeroButton[i].GetComponentInChildren<UIToggle>()
                 .ToggleComponent.interactable = (int)CurrentUnit.GateHero == i;
    }

    public void AddHeroLevel(Hero.GateHero hero)
    {
        HeroUpgrade[(int)hero] += 1;
        int heroUpgradeCost = GetHeroUpgradeCost(hero, HeroUpgrade[(int)hero]);
        UnitCost[(UnitCost.Length - 1) - (int)hero] = heroUpgradeCost;
        OnCostChanged();
        //ADD VFX
    }
    public void AddHero(int type)
    {
        ForTransfer = false;
        HeroCost = 0;

        Hero.GateHero selectedHero = (Hero.GateHero)type;

        CheckExistingHero(selectedHero);

        HandleHero(selectedHero);

        DisplayCurrentHero();


        TotalCost += HeroCost;
        OnCostChanged();
    }
 
    private void HandleHero(Hero.GateHero selectedHero)
    {
        int cost = 100;
        if(RefundedHero != Hero.GateHero.Empty)
            UnitCost[(UnitCost.Length - 1) - (int)RefundedHero] = 0;
        
          
        RefundedHero = Hero.GateHero.Empty;
        if (CurrentUnit.GateHero == Hero.GateHero.Empty)
        {
            if (!ForTransfer && selectedHero != Hero.GateHero.Empty
                && selectedHero != NewUnit.GateHero)
            {
          
                //  Debug.Log("New Hero");
                HeroCost = !HeroAdded ? 100 : 0;        
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += cost;
                if(HeroAdded)
                UnitCost[(UnitCost.Length - 1) - (int)NewUnit.GateHero] -= cost;
                HeroAdded = true;
                NewUnit.GateHero = selectedHero;
       
                Refund = false;
            }
            else if (selectedHero == NewUnit.GateHero && Refund)
            {
                //Debug.Log("Refund");
                Refund = false;
                HeroAdded = false;
                RefundedHero = NewUnit.GateHero;
                NewUnit.GateHero = Hero.GateHero.Empty;
                HeroCost = -100;
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += HeroCost;
            }
            else if (!ForTransfer && !Refund)
            {
               // Debug.Log("No Refund No Transfer");
                HeroAdded = false;
                RefundedHero = NewUnit.GateHero;
                NewUnit.GateHero = Hero.GateHero.Empty;
                HeroCost = -100;
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += HeroCost;
            }
            else if (ForTransfer)
            {
                // Debug.Log("For Transfer");
                HeroCost = HeroAdded ? -100 : 0;
                if(ForTransfer)
                UnitCost[(UnitCost.Length - 1) - (int)NewUnit.GateHero] = 0;
                HeroAdded = false;
                NewUnit.GateHero = selectedHero;  
            }

        }
        else if (NewUnit.GateHero != Hero.GateHero.Empty)
        {
            if (CurrentUnit.GateHero == selectedHero )
            {
                // Debug.Log("Hero Exists Refund");
                RefundedHero = selectedHero;       
                if(NewUnit.GateHero != Hero.GateHero.Empty)
                    UnitCost[(UnitCost.Length - 1) - (int)NewUnit.GateHero] = 0;
                NewUnit.GateHero = Hero.GateHero.Empty;
                HeroCost = HeroAdded ?
                    ForTransfer ? 0 :
                    Refund ? 100 : -100 : -100;           
                HeroAdded = false;
                HeroUpgrade[(int)selectedHero] = 0;
                if (!HeroAdded && !Refund && !ForTransfer)                   
                    UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += HeroCost;
               
                  
                Refund = true;
               
            }
            else if (CurrentUnit.GateHero == Hero.GateHero.Empty)
            {
                // Debug.Log("New Hero Empty Gate");
                UnitCost[(UnitCost.Length - 1) - (int)NewUnit.GateHero] -= HeroCost;
                NewUnit.GateHero = selectedHero;
                HeroAdded = true;
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += HeroCost;
            }
            else if (CurrentUnit.GateHero != selectedHero )
            {
                // Debug.Log("Not same");
                UnitCost[(UnitCost.Length - 1) - (int)NewUnit.GateHero] = 0;
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] = 0;
            
                NewUnit.GateHero = selectedHero;
                HeroCost = Refund && !ForTransfer ? 100 : 0;
                if (!ForTransfer && Refund)
                    UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += cost;
                ForTransfer = true;
                Refund = false;     
            }

        }
        else if (NewUnit.GateHero == Hero.GateHero.Empty && Refund)
        {
            //  Debug.Log("Check Fill");
            UnitCost[(UnitCost.Length - 1) - (int)selectedHero] =0;
            NewUnit.GateHero = selectedHero;
            HeroCost = ForTransfer ? 
                HeroAdded ? 100 : Refund ? 100 : 0: 
                Refund ? 100 : -100;
           if(Refund)
                HeroUpgrade[(int)selectedHero] = 0;

            if (!HeroAdded && !Refund)
                UnitCost[(UnitCost.Length - 1) - (int)selectedHero] += HeroCost;
            HeroAdded = true;
       
            Refund = false;
        
        }
    }

    private void CheckExistingHero(Hero.GateHero hero)
    {
        for (int gateId = 0; gateId < Player.Instance.PlayerUnit.Length; gateId++)
        {
            if (gateId == CurrentGate.GateID) continue;
            if (Player.Instance.PlayerUnit[gateId].GateHero == hero)
            {
                ForTransfer = true;
                break;
            }
        }
    }
    private void DisplayCurrentHero()
    {
        for (int i = 0; i < HeroButton.Length; i++)
            HeroButton[i].GetComponentInChildren<UIToggle>()
                 .ToggleComponent.interactable = (int)NewUnit.GateHero == i;
    }
    public override void Cancel()
    {
        ResetCanvas();
        base.Cancel();
    }
    public override void UpdateCanvas()
    {
        if (CurrentGate == null) return;
        int totalUnitCost = 0;
        for (int i = 0; i < UnitCost.Length; i++)
        totalUnitCost += UnitCost[i];
        TotalCost = totalUnitCost;
        int playerGold = Player.Instance.PlayerGold.Gold;
        int totalArchers = (CurrentUnit.Archers + NewUnit.Archers);
        int totalCannons = (CurrentUnit.Cannons + NewUnit.Cannons);
        int difference = playerGold - TotalCost;
        bool checkBalance = playerGold >= TotalCost && playerGold >= 0 && difference >= 0;
        int maxArcher = CurrentUnit.MaxArchers + NewUnit.MaxArchers;
        int maxCannon = CurrentUnit.MaxCannons + NewUnit.MaxCannons; 
        bool checkArcherCount = totalArchers < maxArcher;
        bool checkCannonCount = totalCannons < maxCannon;


        for (int gateId = 0; gateId < Player.Instance.PlayerUnit.Length; gateId++)
        {
            Hero.GateHero deployedHero = Player.Instance.PlayerUnit[gateId].GateHero;

            if (deployedHero != Hero.GateHero.Empty)
                HeroDeployed[(int)deployedHero] = true;

        }

        bool checkValidTransaction = checkBalance;

        GetButton(UnitHandlerElement.Content.AddElementD).interactable = checkArcherCount
            && checkBalance && difference >= Unit.Archer.BaseCost;
        GetButton(UnitHandlerElement.Content.AddElementE).interactable = checkCannonCount
            && checkBalance && difference >= Unit.Cannon.BaseCost;

        GetButton(UnitHandlerElement.Content.RemoveElementD).interactable = NewUnit.Archers > 0;
        GetButton(UnitHandlerElement.Content.RemoveElementE).interactable = NewUnit.Cannons > 0;
        GetButton(UnitHandlerElement.Content.AddElementP).interactable = checkBalance
            && difference >= GetGateUpgradeCost(NewUnit.GateLevel);

        GetButton(UnitHandlerElement.Content.RemoveElementP).interactable =
          (NewUnit.GateLevel + CurrentUnit.GateLevel) > CurrentUnit.GateLevel;

        int archerHeroIndex = (int)Hero.GateHero.ArcherHero;
        int bomberHeroIndex = (int)Hero.GateHero.BomberHero;
        int healerHeroIndex = (int)Hero.GateHero.HealerHero;

        GetButton(UnitHandlerElement.Content.ElementSubF).interactable = checkBalance
            && difference >= GetHeroUpgradeCost(Hero.GateHero.ArcherHero, CurrentUnit.GateLevel)
            && !Player.Instance.DeadHero[archerHeroIndex]
            && HeroDeployed[(int)Hero.GateHero.ArcherHero];
        GetButton(UnitHandlerElement.Content.ElementSubG).interactable = checkBalance
            && difference >= GetHeroUpgradeCost(Hero.GateHero.BomberHero, CurrentUnit.GateLevel)
            && !Player.Instance.DeadHero[bomberHeroIndex]
            && HeroDeployed[(int)Hero.GateHero.BomberHero];
        GetButton(UnitHandlerElement.Content.ElementSubH).interactable = checkBalance
            && difference >= GetHeroUpgradeCost(Hero.GateHero.HealerHero, CurrentUnit.GateLevel)
            && !Player.Instance.DeadHero[healerHeroIndex]
            && HeroDeployed[(int)Hero.GateHero.HealerHero];

        GetButton(UnitHandlerElement.Content.ElementC).interactable = checkValidTransaction;

        int archerHeroLevel =
        HeroUpgrade[archerHeroIndex] + GateUnit.GetHeroLevel(Hero.GateHero.ArcherHero);

        int bomberHeroLevel =
        HeroUpgrade[bomberHeroIndex] + GateUnit.GetHeroLevel(Hero.GateHero.BomberHero);

        int healerHeroLevel =
        HeroUpgrade[healerHeroIndex] + GateUnit.GetHeroLevel(Hero.GateHero.HealerHero);

 
        SetUnitHandlerText(UnitHandlerElement.Content.ElementSubF, archerHeroLevel.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementSubG, bomberHeroLevel.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementSubH, healerHeroLevel.ToString());


        UpdateBreakdown(UnitCost);
        CostEstimation();
        SetUnitHandlerText(UnitHandlerElement.Content.ElementI, TotalCost.ToString());
    }
    private void UpdateBreakdown(int[] cost)
    {
        for (int i = 0; i < BreakdownText.Length; i++)
        {
            BreakdownText[i].text = cost[i].ToString();
            //BreakdownText[i].transform.parent.gameObject.SetActive(cost[i] != 0);
        }
    }
    public override void ProceedCanvas()
    {
        if (CurrentGate == null) return;
        if (NewUnit.GateHero == Hero.GateHero.Empty && Refund)
        {
            Player.Instance.HeroLevel[(int)RefundedHero] = 1;
            Refund = false;
        }

        TransferHero();
        CurrentUnit.GateLevel += NewUnit.GateLevel;
        CurrentUnit.GateHealth += (NewUnit.GateMaxHealth - CurrentUnit.GateMaxHealth);
        CurrentUnit.GateMaxHealth = NewUnit.GateMaxHealth;
        CurrentUnit.Archers += NewUnit.Archers;
        CurrentUnit.Cannons += NewUnit.Cannons;
        // We do not allow MaxCannons to be modified yet
        // CurrentUnit.MaxCannons += NewUnit.MaxCannons;
        CurrentUnit.MaxArchers += NewUnit.MaxArchers;
        CurrentUnit.GateHero = NewUnit.GateHero;

        Gate playerGate = Player.Instance.Gate[CurrentUnit.GateID];
        GateUnit.UpgradeHero(HeroUpgrade);
        if(playerGate == null)
            Debug.Log("Null Gate");
        
        playerGate.UpdateGateFlag();
        playerGate.SetMaxHealth(NewUnit.GateMaxHealth);
        playerGate.SetHealth(CurrentUnit.GateHealth);
        _ = playerGate.SpawnCannon();
        _ = playerGate.SpawnArcher();
        playerGate.CheckGateHero();
        if (CurrentUnit.GateHero == Hero.GateHero.HealerHero)
            Player.Instance.Gate[CurrentGate.GateID].UpdateHeroPassive();

        base.ProceedCanvas();
        ResetCanvas();
    }
    public void ResetCanvas()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.ElementI, string.Empty);
        GetButton(UnitHandlerElement.Content.ElementC).interactable = false;
        UnitCost = new int[BreakdownText.Length];
        CurrentGate = null;
    }



}
