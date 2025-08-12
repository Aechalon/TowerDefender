using UnityEngine;

public class GameSettings : MonoBehaviour
{
    #region MemorySettings
    public static int MaxMemory = 200_000_000;
    #endregion

    #region GateSettings
    public static Vector3 GateColliderOffset = new Vector3(0, -.3f, 0);
    public static Vector3 CannonScaleOffset = new Vector3(2, 2, 2);
    public static Vector3 ArcherScaleOffset = new Vector3(.2f, .2f, .2f);
    public static Vector3[] CannonPositionOffset = new Vector3[2]
    {
        new Vector3(-14f, 10, -1.5f),
        new Vector3(14f, 10, -1.5f)
    };
    public static float GateArcherSpacing = .3f;
    public static float MovementSpeedMultiplier = .6f;
    public static Vector2 GateArcherSpawnMargin = new Vector2(1.3f, .15f);

    #endregion

    #region GameColorSettings
    public static int[] UnitTargetLevel = { 2, 4, 6, 8, 10, 12 };
    public static int[] FlagTargetLevel = { 1, 2, 3, 4, 5, 6 };
    public static int TargetFrameRate = 60;
    public static Color32 ColorHint = Color.green;
    #endregion

    #region HealthbarSettings
    public static Vector3 GateHealthBarScale = new Vector3(.15f, .1f, .1f);
    public static Vector3 LargeGateHealthBarPositionOffset = new Vector3(0.1f, 1.63f, -1.2f);
    public static Vector3 SmallGateHealthBarPositionOffset = new Vector3(0, 2f, 0f);
    public static Vector3 MobHealthBarScale = new Vector3(.2f, .3f, .2f);
    public static Vector3 MobHealthBarPositionOffset = new Vector3(0, 1, 0);
    #endregion

    #region SpellSettings
    public static Vector3 BaseLightningDir = new Vector3(0, 0, 35);
    public static Vector3 BaseLightningSpawn = new Vector3(-.85f, 2f, -5f);
    public static Vector3 BaseMistSpawn = new Vector3(-.8f, 1.7f, 17);
    #endregion

    #region ManaSettings
    public static Vector2 MinBarVector = new Vector2(-0.1f, 0.6f);
    public static Vector2 MaxBarVector = new Vector2(0.06f, 0.48f);
    public static float ManaMultiplier = .1f;
    public static float BarSpeed = .3f;
    public static int MaxManaParticles = 10;
    public static int MinManaParticles = 0;
    #endregion

    #region ModelViewer
    public static float ModelViewerSpeed = 20f;
    #endregion

    #region SceneSettings
    public static float SceneTransitionSpeed = 1.5f;
    #endregion

}
