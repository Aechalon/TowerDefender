using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UnitUIHandler : MonoBehaviour
{
    public Gate CurrentGate;
    public Hero.GateHero RefundedHero;
    public GateUnitEntity NewUnit { get; private set; }
    public GateUnitEntity CurrentUnit {  get; private set; }
    public int[] HeroUpgrade = new int[3];
    public bool[] HeroDeployed = new bool[3];
    public int TotalCost;
    public int HeroCost;
    public bool Toggle;
    public bool Refund = false;
    public bool ForTransfer = false;
    public bool HeroAdded = false;

    public UnitHandlerElement[] UIElement;

    public CostChanged OnCostChanged;
    public delegate void CostChanged();

    public virtual void Start() {}

    public virtual void UpdateCanvas() { }

    public virtual void StartCanvas(Gate gate){

        RefundedHero = Hero.GateHero.Empty;
        HeroAdded = false;
        Refund = false;
        ForTransfer = false;
        HeroCost = 0;
        TotalCost = 0;
        if (gate ==null) return;
        Player.Instance.SetPlayerOnMenu(true);
        CurrentGate = gate;
        CurrentUnit = Player.Instance.PlayerUnit[gate.GateID];
        HeroUpgrade = new int[3];
        NewUnit = new GateUnitEntity
        {
            GateID = gate.GateID,
            GateHero = CurrentUnit.GateHero,
            GateHealth = CurrentUnit.GateHealth,
            GateMaxHealth = CurrentUnit.GateMaxHealth,
            GateLevel = 0,
            MaxArchers = 0,
            MaxCannons = 0,
        };


    }
    public void TransferHero()
    {
        if (NewUnit.GateHero == Hero.GateHero.Empty) return;

        for (int gateId = 0; gateId < Player.Instance.PlayerUnit.Length; gateId++)
        {
           
            if (gateId == CurrentGate.GateID) continue;
            else if (CurrentUnit.GateHero == Hero.GateHero.Empty
                && NewUnit.GateHero != Hero.GateHero.Empty
                && ForTransfer && gateId == CurrentGate.GateID)
            {
                Hero.GateHero tempHero = NewUnit.GateHero;
                Player.Instance.PlayerUnit[gateId].GateHero = tempHero;
                Player.Instance.Gate[gateId].CheckGateHero();
            }


            if (Player.Instance.PlayerUnit[gateId].GateHero != NewUnit.GateHero) continue;
            if (CurrentUnit.GateHero != Hero.GateHero.Empty)
            {

                Hero.GateHero tempHero = CurrentUnit.GateHero;
                Player.Instance.PlayerUnit[gateId].GateHero = tempHero;
                Player.Instance.Gate[gateId].CheckGateHero();
            }

            else
            {

                Player.Instance.PlayerUnit[gateId].GateHero = Hero.GateHero.Empty;
                Player.Instance.Gate[gateId].CheckGateHero();
            }
            break;
        }
    }
    public virtual void ProceedCanvas()
    {
        Player.Instance.RemoveGold(TotalCost);
        UIHandler.Instance.GetText(UIContent.Content.Gold).RefreshText();
        Player.Instance.SetPlayerOnMenu(false);
        // Player.Instance.SaveData();
    }
    public virtual void DisplayPlayerData() {}
    public virtual void Cancel() {
        Player.Instance.SetPlayerOnMenu(false);
        gameObject.SetActive(false);
   
    }
    #region "UnitHandlerElement Func"
    public void SetUnitHandlerLegacyText(UnitHandlerElement.Content content, string toDisplay)
    {

        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.TextLegacy)
                UIElement[i].TextLegacyComponent.text = toDisplay;

    }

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
    public List<TextMeshProUGUI> GetAllText(UnitHandlerElement.Content content)
    {
        List<TextMeshProUGUI> textList = new List<TextMeshProUGUI>();
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                 & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Text)
                textList.Add(UIElement[i].TextComponent);
        return textList;
    }

    public TextMeshProUGUI GetText(UnitHandlerElement.Content content)
    {
        for (int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                 & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Text)
                return UIElement[i].TextComponent;
        return null;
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
    public List<Toggle> GetToggleList(UnitHandlerElement.Content content)
    {
        List<Toggle> toggleList = new List<Toggle>();
        for(int i = 0; i < UIElement.Length; i++)
            if (UIElement[i].GetElementContent() == content
                   & UIElement[i].GetElementType() == UnitHandlerElement.ElementType.Toggle)
                toggleList.Add(UIElement[i].ToggleComponent);
        return toggleList;
    }
    public static void RemoveAt<T>(ref T[] arr, int index)
    {
        for (int a = index; a < arr.Length - 1; a++)
            arr[a] = arr[a + 1];

        Array.Resize(ref arr, arr.Length - 1);
    }
    #endregion
}
