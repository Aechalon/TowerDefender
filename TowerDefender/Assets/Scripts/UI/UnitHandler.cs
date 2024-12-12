using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Hero;


public class UnitHandler : MonoBehaviour
{
    public UIPanelText GoldText;
    public GateUnit _newGateUnits;
    public int _totalCost;
    private Gate _currentSelectedGate;
    private bool _toggle;

    public UnitHandlerElement[] UIElement {  get; private set; }

    private void Start()
    {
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
        SetAction(UnitHandlerElement.Content.PlayerReady, () => Player.Instance.StartWave());
        GetButton(UnitHandlerElement.Content.Gold).interactable = false;
        DisplayPlayerData();
    }

    public void StartCanvas(Gate gate)
    {
        _currentSelectedGate = gate;
        _newGateUnits = new GateUnit
        {
            GateID = gate.GateID,
            GateHealth = 0,
            GateMaxHealth = 0,
            Archers = 0,
            Cannons = 0,
            GateReloadSpeed = 1,
            GateHero =GateHero.Empty

        };
        _totalCost = 0;
        StartCoroutine(SetupCanvas());

    }
    private IEnumerator SetupCanvas()
    {
        yield return new WaitUntil(() => UIElement != null);
        DisplayPlayerData();
    }

    public void DisplayPlayerData()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.HP,
            Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].GateHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP,
            Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].GateMaxHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, _totalCost.ToString() + " Gold");
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA, 
            Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Archers.ToString()
            + "/" + _currentSelectedGate.AllowedArchers);
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
            Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Cannons.ToString()+ "/" + _currentSelectedGate.AllowedCannons);

        _newGateUnits.GateHero = Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].GateHero;

        GetToggle(UnitHandlerElement.Content.HeroA).isOn = (int)_newGateUnits.GateHero == 0;
        GetToggle(UnitHandlerElement.Content.HeroB).isOn = (int)_newGateUnits.GateHero == 1;
        GetToggle(UnitHandlerElement.Content.HeroC).isOn = (int)_newGateUnits.GateHero == 2;
     
    }
    public void AddGateMaxHP()
    {
        int currentUpgradeCost = Player.Instance.GetGateUpgradeCost(_currentSelectedGate.GateID);
        Debug.Log(currentUpgradeCost + "|" + Player.Instance.OwnedGold);
        _totalCost += currentUpgradeCost;
        _newGateUnits.GateMaxHealth += 100;
        SetUnitHandlerText(UnitHandlerElement.Content.MaxHP,
        (Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].GateMaxHealth + _newGateUnits.GateMaxHealth).ToString());
        UpdateCanvas();
    }

    public void AddArcherUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(0);
        int totalArchers = (Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Archers + _newGateUnits.Archers);

        if (totalArchers >= _currentSelectedGate.AllowedArchers && state) return;
        if (_newGateUnits.Archers == 0 && !state) return;
        _newGateUnits.Archers += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitA,
        (Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Archers + _newGateUnits.Archers).ToString()
       + "/" + _currentSelectedGate.AllowedArchers);
        _totalCost += state ? currentUnitCost : -currentUnitCost;
        UpdateCanvas();

    }
    public void AddCannonUnit(bool state)
    {
        int currentUnitCost = Player.Instance.GetUnitCost(1);
        int totalCannons = (Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Cannons + _newGateUnits.Cannons);

        if (totalCannons >= _currentSelectedGate.AllowedCannons && state) return;
        if (_newGateUnits.Cannons == 0 && !state) return;
        _newGateUnits.Cannons += state ? 1 : -1;
        SetUnitHandlerText(UnitHandlerElement.Content.AddUnitB,
        (Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID].Cannons + _newGateUnits.Cannons).ToString()
        + "/" + _currentSelectedGate.AllowedCannons);
        _totalCost += state ? currentUnitCost : -currentUnitCost;
        UpdateCanvas();

    }
    public void AddHero(int type)
    {
        _toggle = !_toggle;
        _newGateUnits.GateHero = Hero.GateHero.Empty;
        int heroCost = _toggle ? 100 : -100;
        if (type == (int)_newGateUnits.GateHero)
            heroCost = 0;
        
        _totalCost += heroCost;
        _newGateUnits.GateHero = (Hero.GateHero)Enum.Parse(typeof(Hero.GateHero), type.ToString());
        UpdateCanvas();
    }
    public void ProceedCanvas()
    {
        if (_currentSelectedGate == null) return;
        Player.Instance.OwnedGold -= _totalCost;
        GoldText.GetPlayerStats();
        Player.Instance.OwnedGateUnit[_currentSelectedGate.GateID] = _newGateUnits;
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, string.Empty);
        GetToggle(UnitHandlerElement.Content.HeroA).isOn = false;
        GetToggle(UnitHandlerElement.Content.HeroB).isOn = false;
        GetToggle(UnitHandlerElement.Content.HeroC).isOn = false;
        // Add SFX
    }
    public void Cancel()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, string.Empty);
        GetToggle(UnitHandlerElement.Content.HeroA).isOn = false;
        GetToggle(UnitHandlerElement.Content.HeroB).isOn = false;
        GetToggle(UnitHandlerElement.Content.HeroC).isOn = false;
        _currentSelectedGate = null;
    }
    public void UpdateCanvas()
    {
        GetButton(UnitHandlerElement.Content.Gold).interactable = Player.Instance.OwnedGold > _totalCost;
        SetUnitHandlerText(UnitHandlerElement.Content.Cost, _totalCost.ToString() + " Gold");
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


}
