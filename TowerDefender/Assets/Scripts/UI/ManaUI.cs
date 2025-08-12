using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ManaUI : MonoBehaviour
{
    [HideInInspector] public Slider ManaSlider;
    [HideInInspector] public UIText ManaText;
    public BaseSpell[] BaseAttributes { get; set; }
    public bool OnUpdate { get; private set; }
    public bool ManaSpent { get; private set; }
    private RawImage RawWave { get; set; }

    private IEnumerator regenManaCoroutine;
    private IEnumerator deductManaCoroutine;
    private IEnumerator manaUpdateCoroutine;

    private void Awake()
    {
        RawWave = GetComponent<RawImage>();
    }
    private void Start()
    {
        ManaSlider = UIHandler.Instance
        .GetSlider(UIContent.Content.PlayerMana).Slider;
        ManaSlider.value = Player.Instance.PlayerMana.GetManaNormalized();
        BaseAttributes = new BaseSpell[3]
        {
            MistSpell.Attribute,
            SinkHoleSpell.Attribute,
            LightningSpell.Attribute
        };
        ManaText = UIHandler.Instance.GetText(UIContent.Content.PlayerMana);
    }

    public void UpdateSlider(BaseSpell.Type spell, bool deduct)
    {
        float playerMana = Player.Instance.PlayerMana.Mana;
        float manaCost = spell == BaseSpell.Type.None ? 0 :
        BaseAttributes[(int)spell].Cost;
        ManaSpent = deduct;

        if (regenManaCoroutine != null) StopCoroutine(regenManaCoroutine);
        if (deductManaCoroutine != null) StopCoroutine(deductManaCoroutine);

        if (manaCost <= playerMana && deduct)
        {
            deductManaCoroutine = IEDeductMana(spell);
            StartCoroutine(deductManaCoroutine);
        }
        else if (!deduct)
        {
            regenManaCoroutine = IERegenMana();
            StartCoroutine(regenManaCoroutine);
        }
    }
    private IEnumerator IERegenMana()
    {
        float mana = Player.Instance.PlayerMana.Mana;
        float maxMana = Player.Instance.PlayerMana.MaxMana;
        if (Castle.Instance.Attribute.IsDead) yield break;

        if (mana >= maxMana) yield break;
        OnManaUpdate();
        Castle.Instance.OnManaRegen(true);
        while (mana < maxMana && !ManaSpent)
        {
            float faith = Castle.Instance.Attribute.Population * .1f;
            mana += (1 * faith * Time.deltaTime) *  GameSettings.ManaMultiplier;
            Player.Instance.PlayerMana.RegenMana(Mathf.RoundToInt(mana));
            ManaSlider.value = mana / maxMana;
            PlayerSpellManager.Instance.DisplaySpell();
            ManaText.RefreshText();
            yield return new WaitForEndOfFrame();
        }
        if (mana >= maxMana)
            Castle.Instance.OnManaRegen(false);
        ManaUpdateComplete();
    }
    private IEnumerator IEDeductMana(BaseSpell.Type spell)
    {
        float playerMana = Player.Instance.PlayerMana.Mana;
        float manaCost = BaseAttributes[(int)spell].Cost;
        float difference = playerMana - manaCost;
        float targetValue = (difference <= 0 ? 0 : difference)
            / Player.Instance.PlayerMana.MaxMana;
        OnManaUpdate();
        while (ManaSlider.value > targetValue)
        {
            ManaSlider.value -= 1f * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        ManaUpdateComplete();
        ManaSpent = false;
        UpdateSlider(BaseSpell.Type.None, false);
    }


    public void OnManaUpdate() => ManaUpdate();
    public void ManaUpdateComplete() => OnUpdate = false;

    private void ManaUpdate()
    {
        if (OnUpdate) return;
        OnUpdate = true;

        if (manaUpdateCoroutine != null) StopCoroutine(manaUpdateCoroutine);
        manaUpdateCoroutine = IEManaUpdate();
        StartCoroutine(manaUpdateCoroutine);
    }
    private IEnumerator IEManaUpdate()
    {
        Rect uvRect = RawWave.uvRect;
        float time =  GameSettings.MaxBarVector.x;
        float maxVectorY =  GameSettings.MaxBarVector.y;
        while (true)
        {
            maxVectorY = OnUpdate ? maxVectorY :  GameSettings.MinBarVector.y;
            time += 1 *  GameSettings.BarSpeed * Time.deltaTime;
            if (time > maxVectorY && OnUpdate)
                time =  GameSettings.MaxBarVector.x;
            else if (time > maxVectorY && !OnUpdate)
            {
                uvRect.x =  GameSettings.MaxBarVector.x;
                break;
            }

            uvRect.x = time;
            RawWave.uvRect = uvRect;
            yield return new WaitForEndOfFrame();

        }

    }

}

