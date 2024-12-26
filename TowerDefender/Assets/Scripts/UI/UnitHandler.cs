using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class UnitHandler : MonoBehaviour
{
    public GateUnit NewUnit {  get; private set; }
    public GateUnit CurrentUnit { get; private set; }
    public int TotalCost {  get; private set; }
    public int HeroCost {  get; private set; }
    public bool Toggle {  get; private set; }
    public bool ValidPurchase { get; private set; }
    public bool OnLoad {  get; private set; }
    public Gate CurrentGate {  get; private set; }

    public UnitHandlerElement[] UIElement {  get; private set; }

    public CostChanged OnCostChanged;
    public delegate void CostChanged();
    private void Start()
    {
        OnLoad = false;
        UIElement = GetComponentsInChildren<UnitHandlerElement>();
        TotalCost = 0;
        SetAction(UnitHandlerElement.Content.MaxHP, () => AddGateMaxHP());
        SetAction(UnitHandlerElement.Content.AddUnitA, () => AddArcherUnit(true));
        SetAction(UnitHandlerElement.Content.RemoveUnitA, () => AddArcherUnit(false));
        SetAction(UnitHandlerElement.Content.AddUnitB, () => AddCannonUnit(true));
        SetAction(UnitHandlerElement.Content.RemoveUnitB, () => AddCannonUnit(false));
        SetToggleAction(UnitHandlerElement.Content.HeroA, delegate { AddHero(0); });
        SetToggleAction(UnitHandlerElement.Content.HeroB, delegate { AddHero(1); });
        SetToggleAction(UnitHandlerElement.Content.HeroC, delegate { AddHero(2); });
        SetAction(UnitHandlerElement.Content.Purchase, () => ProceedCanvas());
        SetAction(UnitHandlerElement.Content.Cancel, () => Cancel());     
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;
        DisplayPlayerData();
        OnCostChanged += UpdateCanvas;
    }

    public void StartCanvas(Gate gate)
    {
        OnLoad = false;
        Player.Instance.SetPlayerOnMenu(true);
   
        CurrentGate = gate;
        CurrentUnit = Player.Instance.OwnedGateUnit[gate.GateID];
        NewUnit = new GateUnit
        {
            GateID = gate.GateID,
            GateHero = CurrentUnit.GateHero
        };
        TotalCost = 0;
        StartCoroutine(SetupCanvas());
    }
    private IEnumerator SetupCanvas()
    {
        yield return new WaitUntil(() => UIElement != null);
        DisplayPlayerData();

        Toggle[] heroToggles = new Toggle[] {
            GetToggle(UnitHandlerElement.Content.HeroA),
            GetToggle(UnitHandlerElement.Content.HeroB),
            GetToggle(UnitHandlerElement.Content.HeroC)
        };

        int[] deployedHeroes = new int[Player.Instance.GateHero.Length];

        for (int i = 0; i < Player.Instance.GateHero.Length; i++)
            deployedHeroes[i] = (int)Player.Instance.OwnedGateUnit[i].GateHero;

        for(int i = 0; i < Player.Instance.Gate.Length; i++)
            if (!Player.Instance.Gate[i].IsLargeGate)
              RemoveAt(ref deployedHeroes, i);
        for (int i = 0; i < heroToggles.Length; i++)
        {
            if (deployedHeroes[i] != 3)
            {
                heroToggles[deployedHeroes[i]].interactable =
                 deployedHeroes[i] == (int)CurrentUnit.GateHero;

                heroToggles[deployedHeroes[i]]
                    .transform.GetChild(heroToggles[deployedHeroes[i]]
                    .transform.childCount - 1)
                    .gameObject.SetActive(deployedHeroes[i] != (int)CurrentUnit.GateHero);
            }
             
            
         
        }
        
        
    }

    public void DisplayPlayerData()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.HP,
            CurrentUnit.GateHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP,
            CurrentUnit.GateMaxHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, TotalCost.ToString() + " Gold");
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA, 
            CurrentUnit.Archers.ToString()
            + "/" + CurrentGate.AllowedArchers);
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
            CurrentUnit.Cannons.ToString()+ "/" + CurrentGate.AllowedCannons);

        Toggle[] heroToggles = new Toggle[] {
            GetToggle(UnitHandlerElement.Content.HeroA),
            GetToggle(UnitHandlerElement.Content.HeroB),
            GetToggle(UnitHandlerElement.Content.HeroC)
        };

        for(int i = 0; i < heroToggles.Length; i++)
            heroToggles[i].isOn = (int)CurrentUnit.GateHero == i;
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;

        OnLoad = true;

    }
    public void AddGateMaxHP()
    {
        int currentUpgradeCost = Player.Instance.GetGateUpgradeCost(CurrentGate.GateID);
        Debug.Log(currentUpgradeCost + "|" + Player.Instance.OwnedGold);
        TotalCost += currentUpgradeCost;
        NewUnit.GateMaxHealth += 100;
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP, NewUnit.GateMaxHealth.ToString());
        OnCostChanged();
    }

    public void AddArcherUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(0);
        int totalArchers = (CurrentUnit.Archers + NewUnit.Archers);

        if (totalArchers >= CurrentGate.AllowedArchers && state) return;
        if (NewUnit.Archers == 0 && !state) return;
        NewUnit.Archers += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA,
        (CurrentUnit.Archers + NewUnit.Archers).ToString()
       + "/" + CurrentGate.AllowedArchers);
        TotalCost += state ? currentUnitCost : -currentUnitCost;
        OnCostChanged();

    }
    public void AddCannonUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(1);
        int totalCannons = (CurrentUnit.Cannons + NewUnit.Cannons);

        if (totalCannons >= CurrentGate.AllowedCannons && state) return;
        if (NewUnit.Cannons == 0 && !state) return;
        NewUnit.Cannons += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
        (CurrentUnit.Cannons + NewUnit.Cannons).ToString()
        + "/" + CurrentGate.AllowedCannons);
        TotalCost += state ? currentUnitCost : -currentUnitCost;
        OnCostChanged();

    }
    public void AddHero(int type)
    {
        Toggle = !Toggle;
        HeroCost = 0;

 
        if (!OnLoad) return;
        if (NewUnit.GateHero == Hero.GateHero.Empty &&
            (int)NewUnit.GateHero != type)
        {
            HeroCost = Toggle ? 100 : -100;
            NewUnit.GateHero = (Hero.GateHero)Enum.Parse(typeof(Hero.GateHero), type.ToString());
            Debug.Log("Purchase");
        }
        else if( NewUnit.GateHero != Hero.GateHero.Empty &&
            (int)NewUnit.GateHero != type) 
        {
            Debug.Log("Replace");
            NewUnit.GateHero = (Hero.GateHero)Enum.Parse(typeof(Hero.GateHero), type.ToString());
            HeroCost = Toggle ? 0 : 100;
        }
        else if (NewUnit.GateHero != Hero.GateHero.Empty)
        {
            Debug.Log("Refund");
            NewUnit.GateHero = Hero.GateHero.Empty;
            HeroCost = -100;         
        }
        TotalCost += HeroCost;
        ValidPurchase = Player.Instance.OwnedGold >= TotalCost;
        OnCostChanged();
    }
    public void ProceedCanvas()
    {
        if (CurrentGate == null) return;
        Player.Instance.RemoveCoin(TotalCost);
        Player.Instance.GoldText.RefreshText();
        CurrentUnit.GateHealth += (NewUnit.GateMaxHealth - CurrentUnit.GateMaxHealth);
        CurrentUnit.GateMaxHealth = NewUnit.GateMaxHealth;
        CurrentUnit.Archers += NewUnit.Archers;
        CurrentUnit.Cannons += NewUnit.Cannons;
        CurrentUnit.GateHero = NewUnit.GateHero;
        Player.Instance.Gate[CurrentUnit.GateID].SetMaxHealth(NewUnit.GateMaxHealth);
        Player.Instance.Gate[CurrentUnit.GateID].SetHealth(CurrentUnit.GateHealth);
        Player.Instance.Gate[CurrentUnit.GateID].SpawnCannon();
        Player.Instance.Gate[CurrentUnit.GateID].CheckGateHero();
   
        Player.Instance.SaveData();
        ResetCanvas();
        // Add SFX
    }
    public void Cancel()
    {
        ResetCanvas();
    }
    public void UpdateCanvas()
    {
        GetButton(UnitHandlerElement.Content.Gold).interactable =
            (Player.Instance.OwnedGold >= TotalCost && TotalCost > 0) || ValidPurchase;
        ValidPurchase = false;
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, TotalCost.ToString() + " Gold");
    }
    public void ResetCanvas()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, string.Empty);
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;
        CurrentGate = null;
        Player.Instance.SetPlayerOnMenu(false);
    }

    #region "UnitHandlerElement Func"
    public void SetUnitHandlerText(UnitHandlerElement.Content content, string toDisplay)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Text)
                UIElement[i].TextComponent.text = toDisplay;

    }
    public void SetAction(UnitHandlerElement.Content content, UnityAction action)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Button)
                UIElement[i].ButtonComponent.onClick.AddListener(action);
    }
    public void SetToggleAction(UnitHandlerElement.Content content, UnityAction<bool> action)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Toggle)
                UIElement[i].ToggleComponent.onValueChanged.AddListener(action);
    }
    public Transform GetTransform(UnitHandlerElement.Content content)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                 & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Panel)
                return UIElement[i].transform;
        return null;
    }

    public Button GetButton(UnitHandlerElement.Content content)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Button)
                return UIElement[i].ButtonComponent;
        return null;
    }
    public Toggle GetToggle(UnitHandlerElement.Content content)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Toggle)
                return UIElement[i].ToggleComponent;
        return null;
    }
    #endregion

    public static void RemoveAt<T>(ref T[] arr, int index)
    {
        for (int a = index; a < arr.Length - 1; a++)
        {
            // moving elements downwards, to fill the gap at [index]
            arr[a] = arr[a + 1];
        }
        // finally, let's decrement Array's size by one
        Array.Resize(ref arr, arr.Length - 1);
    }

}
