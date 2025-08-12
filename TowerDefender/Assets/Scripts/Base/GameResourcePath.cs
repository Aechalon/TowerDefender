public class GameResourcePath
{ 
    public static readonly string Folder3DPath = "Assets/Prefabs/3D/";
    public static readonly string Folder2DPath = "Assets/Prefabs/2D/";
    public static readonly string FolderUIPath = "Assets/Prefabs/UI/";
    public static readonly string FolderProjectilePath = "Assets/Prefabs/3D/Projectiles/";
    public static readonly string FolderSkillPath = $"{Folder3DPath}Skill/";
    public static readonly string FolderSpellPath = $"{Folder3DPath}Spell/";
    public static readonly string FolderUnitPath = $"{Folder3DPath}Unit/";
    public static readonly string FolderSpritePath = $"{FolderUIPath}Sprite/";
    public static readonly string FolderLayerLabPath = $"{FolderUIPath}LayerLab/";
    public static readonly string FolderAudioPath = "Assets/Prefabs/Audio/Clips/";
    public static readonly string FolderVFXPath = "Assets/Prefabs/VFX/";

    // 2D 

    public static readonly string HealthBarPPath = $"{Folder2DPath}HealthBar.prefab";

    #region 3D Prefab Folder

    // Floating Texts
    public static readonly string FloatingTextPoolPath = $"{Folder3DPath}FloatingTextParent.prefab";
    public static readonly string FloatingTextPPath = $"{Folder3DPath}FloatingText.prefab";

    // Hero
    public static readonly string HeroPPath = $"{Folder3DPath}Hero/";

    // GateMesh
    public static readonly string LargeGateMeshPPath = $"{Folder3DPath}LargeGateMesh/";
    public static readonly string SmallGateMeshPPath = $"{Folder3DPath}SmallGateMesh/";

    // Mobs
    public static string MobPPath(string mobName)
    {
        return $"{Folder3DPath}Mobs/{mobName}.prefab";
    }

    // Projectiles
    public static readonly string ArrowProjectilePPath = $"{FolderProjectilePath}Arrow.prefab";
    public static readonly string CannonballProjectilePPath = $"{FolderProjectilePath}CannonBall.prefab";
    public static readonly string EnemyArrowProjectilePPath = $"{FolderProjectilePath}EnemyArrow.prefab";
    public static readonly string FireBallPPath = $"{FolderProjectilePath}FireBall.prefab";
    public static readonly string FireWallPPath = $"{FolderProjectilePath}FireWall.prefab";

    public static readonly string PassiveColliderPPath = $"{FolderProjectilePath}PassiveCollider.prefab";
    public static readonly string GateColliderPPath = $"{FolderProjectilePath}GateCollider.prefab";
 
    // Skill
    public static readonly string SkillExplosionPPath = $"{FolderSkillPath}SkillAOEExplosion.prefab";
    public static readonly string SkillSleepPPath = $"{FolderSkillPath}SkillAOESleep.prefab";
    public static readonly string SkillTargetFireArrowPPath = $"{FolderSkillPath}SkillTargetFireArrow.prefab";
    public static readonly string SkillSoulStealPPath = $"{FolderSkillPath}SkillSoulSteal.prefab";
    public static readonly string SkillFrozenArrowPPath = $"{FolderSkillPath}SkillFrozenArrow.prefab";

    // Spell
    public static readonly string SpellLightningPPath = $"{FolderSpellPath}SpellLightning.prefab";
    public static readonly string SpellMystPPath = $"{FolderSpellPath}SpellMyst.prefab";
    public static readonly string SpellSinkHolePPath = $"{FolderSpellPath}SpellSinkHole.prefab";

    // Unit
    public static readonly string ArcherUnitPPath = $"{FolderUnitPath}ArcherUnit.prefab";
    public static readonly string ArcherGateUnitPPath = $"{FolderUnitPath}ArcherGateUnit.prefab";
    public static readonly string CannonPPath = $"{FolderUnitPath}Cannon.prefab";
    #endregion

    #region Audio
    //  Audio
    public static readonly string BGMBattlePath = $"{FolderAudioPath}BGMBattle.ogg";
    public static readonly string BGMIdlePath = $"{FolderAudioPath}BGMIdle.ogg";
    public static readonly string BGMFaithRegen = $"{FolderAudioPath}BGMFaithRegen.ogg";
    public static readonly string BGMGameOverPath = $"{FolderAudioPath}BGMGameOver.ogg";
    public static readonly string BGMGameClearPath = $"{FolderAudioPath}BGMGameClear.ogg";

    // SFX
    public static readonly string SFXArcherDiePath = $"{FolderAudioPath}SFXArcherDie.ogg";
    public static readonly string SFXArcherShootPath = $"{FolderAudioPath}SFXArcherShoot.ogg";
    public static readonly string SFXArrowHit1Path = $"{FolderAudioPath}SFXArrowHit1.ogg";
    public static readonly string SFXArrowHit2Path = $"{FolderAudioPath}SFXArrowHit2.ogg";
    public static readonly string SFXArrowHit3Path = $"{FolderAudioPath}SFXArrowHit3.ogg";
    public static readonly string SFXCannonShootPath = $"{FolderAudioPath}SFXCannonShoot.ogg";
    public static readonly string SFXCoinPath = $"{FolderAudioPath}SFXCoin.ogg";
    public static readonly string SFXGameClearPath = $"{FolderAudioPath}SFXGameClear.ogg";
    public static readonly string SFXGameOverPath = $"{FolderAudioPath}SFXGameOver.ogg";
    public static readonly string SFXGateDestructionPath = $"{FolderAudioPath}SFXGateDestruction.ogg";
    public static readonly string SFXHornPath = $"{FolderAudioPath}SFXHorn.ogg";
    public static readonly string SFXKnightScreamPath = $"{FolderAudioPath}SFXKnightScream.ogg";
    public static readonly string SFXLightningPath = $"{FolderAudioPath}SFXLightning.ogg";
    public static readonly string SFXMeleeDiePath = $"{FolderAudioPath}SFXMeleeDie.ogg";
    public static readonly string SFXSinkHolePath = $"{FolderAudioPath}SFXSinkHole.ogg";
    public static readonly string SFXSmokePath = $"{FolderAudioPath}SFXSmoke.ogg";
    public static readonly string SFXSwordSwingPath = $"{FolderAudioPath}SFXSwordSwing.ogg";
    public static readonly string SFXTankDiePath = $"{FolderAudioPath}SFXTankDie.ogg";
    public static readonly string SFXTankHitPath = $"{FolderAudioPath}SFXTankHit.ogg";
    public static readonly string SFXTowerHit1Path = $"{FolderAudioPath}SFXTowerHit1.ogg";
    public static readonly string SFXTowerHit2Path = $"{FolderAudioPath}SFXTowerHit2.ogg";
    #endregion

    #region VFX

    public static readonly string VFXAttackPPath = $"{FolderVFXPath}VFXAttack.prefab";
    public static readonly string VFXBuffPPath = $"{FolderVFXPath}VFXBuff.prefab";
    public static readonly string VFXExplosionPPath = $"{FolderVFXPath}VFXFire.prefab";
    public static readonly string VFXCannonShootPPath = $"{FolderVFXPath}VFXCannonShoot.prefab";
    public static readonly string VFXFirePPath = $"{FolderVFXPath}VFXFire.prefab";
    public static readonly string VFXFireTrailPPath = $"{FolderVFXPath}VFXFireTrail.prefab";
    public static readonly string VFXGateDestructionPPath = $"{FolderVFXPath}VFXGateDestruction.prefab";
    public static readonly string VFXMeditatePPath = $"{FolderVFXPath}VFXMeditate.prefab";
    public static readonly string VFXSleepPPath = $"{FolderVFXPath}VFXSleep.prefab";
    public static readonly string VFXStunPPath = $"{FolderVFXPath}VFXStun.prefab";
    public static readonly string VFXFaithPPath = $"{FolderVFXPath}VFXFaith.prefab";

    #endregion

    // VFX
    #region UI

    // UI
    public static readonly string HistoryItemPPath = $"{FolderUIPath}HistoryItem.prefab";
    public static readonly string StagePPath = $"{FolderUIPath}Stage.prefab";

    #endregion

    #region Sprites

    // Sprites
    public static readonly string MapName_HomelandInvasion = $"{FolderSpritePath}Background/HomelandInvasion.png";
    public static readonly string MapIcon_HomelandInvasion = $"{FolderSpritePath}Icon/Image_HomelandInvasion.png";
    public static readonly string MapIcon_DarkenKingdom = $"{FolderSpritePath}Icon/Image_DarkenKingdom.png";
    public static readonly string MapIcon_SkullKingdom = $"{FolderSpritePath}Icon/Image_SkullKingdom.png";
    public static readonly string UnitUpgradeFramePath = $"{FolderLayerLabPath}Sprites/Components/Frame/Phase";
    public static readonly string StarEmptyPath = $"{FolderLayerLabPath}Components/IconMisc/Icon_EmptyStar.png";
    public static readonly string StarPath = $"{FolderLayerLabPath}Components/IconMisc/Icon_Star.png";
    public static readonly string Cursor_Circle = $"{FolderSpritePath}Cursor/Circle.png";

    #endregion

}
public static class GateMesh
{
    public static readonly string[] SmallGateDamageLevel = new string[3]
    {
        "SmallGateA.mesh",
        "SmallGateB.mesh",
        "SmallGateC.mesh",
    };
    public static readonly string[] LargeGateDamageLevel = new string[3]
    {
        "GateStateA.mesh",
        "GateStateB.mesh",
        "GateStateC.mesh"
    };
}
