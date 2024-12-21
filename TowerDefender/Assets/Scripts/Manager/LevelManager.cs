using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Level[] Level;

    private string _levelPath = "Data/Level";
    private string _ordinatePath = "Data/Coordinates/Ordinate";

    public static LevelManager Instance;
    public int TotalMobsKilled;
    public int TotalMobsDied;
    public int MobsKilled;
    public int MobsDied;
    public ObjectOrdinate ObjectOrdinate { get; private set; }


    private void Awake()
    {
        #region Singleton
        if (Instance != null && Instance == this)
        {
            Destroy(this.gameObject);
            return;
        }
        else { Instance = this; }
        #endregion
        Level = Resources.LoadAll<Level>(_levelPath);
        ObjectOrdinate = Resources.Load<ObjectOrdinate>(_ordinatePath);
    }
    public Level GetLevel(int level) => Level[level];

    public void MobKilled()
    {
        MobsKilled += 1;
        TotalMobsKilled += 1;
        Player.Instance.AddCoin(DefaultGameSettings.DefaultGoldPerMob);
        Player.Instance.GoldText.RefreshText();

    }
    public void MobDied()
    {
        MobsDied += 1;
        TotalMobsDied += 1;
    }

    public void LevelComplete()
    {
        ResetMobCount();
    }

    public void ResetMobCount() => MobsKilled = 0;

}
