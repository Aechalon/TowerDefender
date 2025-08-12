using System.Collections.Generic;
using System.Collections;
using UnityEngine;


public class PlayerSpellManager : MonoBehaviour
{
    public static PlayerSpellManager Instance;
    [HideInInspector] public List <PlayerSpell> SpellList;
    [HideInInspector] public BaseSpell[] BaseAttributes {  get; private set; }
    [HideInInspector] public UIButton[] SpellButton { get; private set; }
    [HideInInspector] public UIText[] SpellText { get; private set; }


    [HideInInspector] public ManaUI ManaUI;
    [HideInInspector] public bool[] OnCooldown { get; private set; }
    [HideInInspector] public bool UsedTargetSpell = false;

    public UIContent.Content[] CooldownContent { get; private set; }
    public UIContent.Content[] SpellContent { get; private set; }
    public OnSkillActivated OnSkillUpdate;
    public delegate void OnSkillActivated();
    private void Awake()
    {
        Instance = this;

        OnCooldown = new bool[3];

        BaseAttributes = new BaseSpell[3]
        {
            MistSpell.Attribute,
            SinkHoleSpell.Attribute,
            LightningSpell.Attribute
        };
        CooldownContent 
           = new UIContent.Content[]
           {
                UIContent.Content.CooldownA,
                UIContent.Content.CooldownB,
                UIContent.Content.CooldownC,
           };
        SpellContent
        = new UIContent.Content[]
        {
                UIContent.Content.SpellA,
                UIContent.Content.SpellB,
                UIContent.Content.SpellC,
        };
    }
    private void Start()
    {
        SpellButton = new UIButton[3]
        {
            UIHandler.Instance.GetButton(UIContent.Content.SpellA),
            UIHandler.Instance.GetButton(UIContent.Content.SpellB),
            UIHandler.Instance.GetButton(UIContent.Content.SpellC)
        };
        SpellText = new UIText[3]
        {
            UIHandler.Instance.GetText(UIContent.Content.SpellA),
            UIHandler.Instance.GetText(UIContent.Content.SpellB),
            UIHandler.Instance.GetText(UIContent.Content.SpellC),
        };
       

        ManaUI = UIHandler.Instance
        .GetSlider(UIContent.Content.PlayerMana).GetComponentInChildren<ManaUI>();
        OnSkillUpdate += DisplaySpell;
        OnSkillUpdate();
    }
    public void DisplaySpell()
    {
        for (int i = 0; i < BaseAttributes.Length; i++)
            SpellButton[i].ButtonComponent.interactable = !OnCooldown[i]
                    && Player.Instance.PlayerMana.Mana >= BaseAttributes[i].Cost; 
    }
    private IEnumerator SpellCooldown(BaseSpell.Type spell)
    {
        int spellIndex = (int)spell;
        float time = BaseAttributes[spellIndex].Cooldown;

        OnCooldown[(int)spell] = true;
        UIHandler.Instance
            .GetPanel(CooldownContent[spellIndex])
            .gameObject.SetActive(true);
        Castle.Instance.OnManaRegen(true);
        while (time > 0 )
        {
            UIHandler.Instance
                .GetText(CooldownContent[spellIndex])
                .TextComponent.text = Mathf.RoundToInt(time).ToString();
            time -= 1 * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        UIHandler.Instance
            .GetPanel(CooldownContent[spellIndex])
            .gameObject.SetActive(false);
        OnCooldown[(int)spell] = false;
  
    }

    public PlayerSpell GetSpell(BaseSpell.Type spell)
    {
        foreach(PlayerSpell playerSpell in SpellList)
            if(playerSpell.SpellType == spell)
                return playerSpell;

        return null;
    }
    public void UseSpell(BaseSpell.Type spell)
    {
        if (OnCooldown[(int)spell]) return;

        ManaUI.UpdateSlider(spell, true);
        if (!Player.Instance
            .PlayerMana.UseMana(BaseAttributes[(int)spell].Cost)) return;

       StartCoroutine(SpellCooldown(spell));
        switch(spell)
        {
            case BaseSpell.Type.Mist:
                GetSpell(BaseSpell.Type.Mist).gameObject.SetActive(false);
                GetSpell(BaseSpell.Type.Mist).gameObject.SetActive(true);
           
                break;

            case BaseSpell.Type.Lightning:
                GetSpell(BaseSpell.Type.Lightning).gameObject.SetActive(false);
                GetSpell(BaseSpell.Type.Lightning).gameObject.SetActive(true);
                break;

            case BaseSpell.Type.SinkHole:
                UsedTargetSpell = !UsedTargetSpell;
                GameSceneManager.Instance.CursorIndicator.SetActive(UsedTargetSpell);
                PlayerController.Instance.SkillActivated = true;
                break;
        }
        OnSkillUpdate();
    }
}
