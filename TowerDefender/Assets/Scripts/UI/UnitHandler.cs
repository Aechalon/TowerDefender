using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class UnitHandler : MonoBehaviour
{
    public GateUnit _newGateUnit;
    private GateUnit _currentGateUnit;
    private int _totalCost;
    private Gate _currentSelectedGate;
    private bool _toggle;
    private bool _onLoad = false;
    public UnitHandlerElement[] UIElement {  get; private set; }

    private void Start()
    {
        _onLoad = false;
        UIElement = GetComponentsInChildren<UnitHandlerElement>();
        GetTransform(UnitHandlerElement.Content.Purchase).gameObject.SetActive(false);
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
        _totalCost = 0;
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;
        DisplayPlayerData();
    }

    public void StartCanvas(Gate gate)
    {
        _onLoad = false;
        Player.Instance.SetPlayerOnMenu(true);
   
        _currentSelectedGate = gate;
        _currentGateUnit = Player.Instance.OwnedGateUnit[gate.GateID];
        _newGateUnit = new GateUnit
        {
            GateID = gate.GateID,
            GateHero = _currentGateUnit.GateHero
        };
        _totalCost = 0;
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
            if (deployedHeroes[i] != 3)
                heroToggles[deployedHeroes[i]].interactable = deployedHeroes[i] == (int)_currentGateUnit.GateHero;

    }

    public void DisplayPlayerData()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.HP,
            _currentGateUnit.GateHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP,
            _currentGateUnit.GateMaxHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, _totalCost.ToString() + " Gold");
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA, 
            _currentGateUnit.Archers.ToString()
            + "/" + _currentSelectedGate.AllowedArchers);
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
            _currentGateUnit.Cannons.ToString()+ "/" + _currentSelectedGate.AllowedCannons);

        Toggle[] heroToggles = new Toggle[] {
            GetToggle(UnitHandlerElement.Content.HeroA),
            GetToggle(UnitHandlerElement.Content.HeroB),
            GetToggle(UnitHandlerElement.Content.HeroC)
        };

        for(int i = 0; i < heroToggles.Length; i++)
            heroToggles[i].isOn = (int)_currentGateUnit.GateHero == i;
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;

        _onLoad = true;

    }
    public void AddGateMaxHP()
    {
        int currentUpgradeCost = Player.Instance.GetGateUpgradeCost(_currentSelectedGate.GateID);
        Debug.Log(currentUpgradeCost + "|" + Player.Instance.OwnedGold);
        _totalCost += currentUpgradeCost;
        _newGateUnit.GateMaxHealth += 100;
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP, _newGateUnit.GateMaxHealth.ToString());
        UpdateCanvas();
    }

    public void AddArcherUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(0);
        int totalArchers = (_currentGateUnit.Archers + _newGateUnit.Archers);

        if (totalArchers >= _currentSelectedGate.AllowedArchers && state) return;
        if (_newGateUnit.Archers == 0 && !state) return;
        _newGateUnit.Archers += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA,
        (_currentGateUnit.Archers + _newGateUnit.Archers).ToString()
       + "/" + _currentSelectedGate.AllowedArchers);
        _totalCost += state ? currentUnitCost : -currentUnitCost;
        UpdateCanvas();

    }
    public void AddCannonUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(1);
        int totalCannons = (_currentGateUnit.Cannons + _newGateUnit.Cannons);

        if (totalCannons >= _currentSelectedGate.AllowedCannons && state) return;
        if (_newGateUnit.Cannons == 0 && !state) return;
        _newGateUnit.Cannons += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
        (_currentGateUnit.Cannons + _newGateUnit.Cannons).ToString()
        + "/" + _currentSelectedGate.AllowedCannons);
        _totalCost += state ? currentUnitCost : -currentUnitCost;
        UpdateCanvas();

    }
    public void AddHero(int type)
    {
        _toggle = !_toggle;
        if (!_onLoad) return;
        if (Player.Instance.OwnedGateUnit[_currentGateUnit.GateID].GateHero == Hero.GateHero.Empty &&
            (int)Player.Instance.OwnedGateUnit[_currentGateUnit.GateID].GateHero != type)
        {
            _totalCost += _toggle ? 100 : -100;;
            _newGateUnit.GateHero = (Hero.GateHero)Enum.Parse(typeof(Hero.GateHero), type.ToString());
            Debug.Log("Purchase");
        }
        else if(Player.Instance.OwnedGateUnit[_currentGateUnit.GateID].GateHero != Hero.GateHero.Empty &&
            (int)Player.Instance.OwnedGateUnit[_currentGateUnit.GateID].GateHero != type)
        {
            Debug.Log("Replace");    
            _newGateUnit.GateHero = (Hero.GateHero)Enum.Parse(typeof(Hero.GateHero), type.ToString());
            _totalCost += 100;
        }
        else
        {
            Debug.Log("Refund");
            _newGateUnit.GateHero = Hero.GateHero.Empty;
            _totalCost += _toggle ? 100 : -100;         
        }
        Player.Instance.GoldText.RefreshText();
        UpdateCanvas();
        GetButton(UnitHandlerElement.Content.Gold).interactable = true;
    }
    public void ProceedCanvas()
    {
        if (_currentSelectedGate == null) return;
        Player.Instance.RemoveCoin(_totalCost);
        Player.Instance.GoldText.RefreshText();
        _currentGateUnit.GateHealth += (_newGateUnit.GateMaxHealth - _currentGateUnit.GateMaxHealth);
        _currentGateUnit.GateMaxHealth = _newGateUnit.GateMaxHealth;
        _currentGateUnit.Archers += _newGateUnit.Archers;
        _currentGateUnit.Cannons += _newGateUnit.Cannons;
        _currentGateUnit.GateHero = _newGateUnit.GateHero;
        Player.Instance.Gate[_currentGateUnit.GateID].SetMaxHealth(_newGateUnit.GateMaxHealth);
        Player.Instance.Gate[_currentGateUnit.GateID].SetHealth(_currentGateUnit.GateHealth);
        Player.Instance.Gate[_currentGateUnit.GateID].SpawnCannon();
        Player.Instance.Gate[_currentGateUnit.GateID].CheckGateHero();
   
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
            (Player.Instance.OwnedGold > _totalCost && _totalCost > 0);
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, _totalCost.ToString() + " Gold");
    }
    public void ResetCanvas()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, string.Empty);
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;
        _currentSelectedGate = null;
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
