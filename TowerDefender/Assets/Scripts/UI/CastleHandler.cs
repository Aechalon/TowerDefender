using System.Collections;
using UnityEngine;

public class CastleHandler : UnitUIHandler
{
    public StructureAttribute NewAttribute { get; private set; }
    public override void Start()
    {
        UIElement = GetComponentsInChildren<UnitHandlerElement>();
        SetAction(UnitHandlerElement.Content.ElementL, () => Cancel());
        SetAction(UnitHandlerElement.Content.AddElementD, () => ModifyLevel(true));
        SetAction(UnitHandlerElement.Content.RemoveElementD, () => ModifyLevel(false));
        SetAction(UnitHandlerElement.Content.ElementC, () => ProceedCanvas());
        OnCostChanged += UpdateCanvas;
        Player.Instance.OnPurchase += UpdateCanvas;
    }

    public void ModifyLevel(bool state)
    {
        NewAttribute.Level += state ? 1 : -1;
        NewAttribute.MaxHealth = DefaultGameSettings.DefaultCastleHealth * NewAttribute.Level;
        NewAttribute.Health = NewAttribute.MaxHealth;
        NewAttribute.Population = Castle.Instance.CalculatePopulation(NewAttribute.Health);

        int totalLevel = Castle.Instance.Attribute.Level + NewAttribute.Level;
        int upgradeCost = Castle.Instance.GetUpgradeCost(Player.Instance.CurrentLevel + NewAttribute.Level);
        upgradeCost = upgradeCost == Castle.Instance.GetUpgradeCost(Player.Instance.CurrentLevel) ? 0
            : upgradeCost;
        TotalCost = upgradeCost;
        OnCostChanged();
    }

    public override void StartCanvas(Gate gate)
    {
        base.StartCanvas(null);
        NewAttribute = new StructureAttribute();
        GameSceneManager.Instance.CastleMV.SetState(true);
        StartCoroutine(SetupCanvas());
    }

    private IEnumerator SetupCanvas()
    {
        yield return new WaitUntil(() => UIElement != null);
        UpdateCanvas();
    }

    public override void ProceedCanvas()
    {
        Player.Instance.CastleHealth += NewAttribute.Level * DefaultGameSettings.DefaultCastleHealth;
        Player.Instance.CastleLevel += NewAttribute.Level;
        Castle.Instance.RetrieveAttribute();

        base.ProceedCanvas();

        Player.Instance.SetPlayerOnMenu(false);
        gameObject.SetActive(false);
        ResetCanvas();
    }

    public override void UpdateCanvas()
    {
        int playerGold = Player.Instance.PlayerGold.Gold;

        int level = Player.Instance.CastleLevel + NewAttribute.Level;
        int maxHealth = (Player.Instance.CastleLevel + NewAttribute.Level) * DefaultGameSettings.DefaultCastleHealth;
        int health = Castle.Instance.Attribute.Health + NewAttribute.Health;

        int population = Castle.Instance.Attribute.Population + NewAttribute.Population;

        int difference = playerGold - TotalCost;
        bool checkBalance = playerGold >= TotalCost && playerGold >= 0 && difference >= 0;

        SetUnitHandlerText(UnitHandlerElement.Content.AddElementD,
          level.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementB,
          maxHealth.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementA,
          health.ToString());
        SetUnitHandlerText(UnitHandlerElement.Content.ElementC, 
          population.ToString());

        int potCost = Castle.Instance.GetUpgradeCost((Player.Instance.CurrentLevel + NewAttribute.Level) + 1);
        SetUnitHandlerText(UnitHandlerElement.Content.ElementCostF,
        potCost.ToString());

        SetUnitHandlerText(UnitHandlerElement.Content.ElementF,
          TotalCost.ToString());

        GetButton(UnitHandlerElement.Content.ElementC).interactable = checkBalance;
        int potentialLevel = NewAttribute.Level > 0 ? NewAttribute.Level : 1;
        GetButton(UnitHandlerElement.Content.AddElementD).interactable = difference >
             Castle.Instance.GetUpgradeCost(Player.Instance.CurrentLevel + potentialLevel);
        GetButton(UnitHandlerElement.Content.RemoveElementD).interactable = NewAttribute.Level > 0;
    }

    public void ResetCanvas()
    {
        SetUnitHandlerText(UnitHandlerElement.Content.ElementI, string.Empty);
        GetButton(UnitHandlerElement.Content.ElementC).interactable = false;
        CurrentGate = null;
        GameSceneManager.Instance.CastleMV.SetState(false);
    }

    public override void Cancel()
    {
        ResetCanvas();
        base.Cancel();
    }
}
