using AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;
using AkiClient.Game.Aki.Data.Gameplay.SunSpirit;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

public class SunSpiritConfig
{
	public BP_CrowdAiConfig_C? CrowdAiConfig;

	public int CrowdAiSystemIndex;

	public float AroundPlayerPosQueryRadius = 200f;

	public float AroundPlayerPosQueryBoidRadius = 25f;

	public int AroundPlayerPosQueryMaxTryCount = 10;

	public float FlyingEffectMaxDist = 10000f;

	public float FlyingEffectMinDist = 1f;

	public float FlyingEffectUpdateFailMaxTimeSec = 1f;

	public int FlyingEffectUpdateFailMaxCount = 3;

	public float FlyingEffectMaxFlyingDuration = 10f;

	public string FlyingEffectDaPath = "/Game/Aki/Effect/EffectGroup/SA1Riling/DA_Fx_Group_Riling_Trail02.DA_Fx_Group_Riling_Trail02";

	public bool FlyFromPlayerToGearInOrderFromMinToMax = true;

	public float FlyFromPlayerToGearDelayInterval = 0.15f;

	public float FlyFromPlayerToGearWaitTimeBeforeFly = 1f;

	public float FlyFromPlayerToGearSpeedForCalc = 500f;

	public float FlyFromPlayerToGearDefaultDuration = 2f;

	public bool FlyFromGearToPlayerInOrderFromMinToMax;

	public float FlyFromGearToPlayerDelayInterval = 0.15f;

	public float FlyFromGearToPlayerWaitTimeBeforeFly = 1f;

	public float FlyFromGearToPlayerSpeedForCalc = 500f;

	public float FlyFromGearToPlayerDefaultDuration = 2f;

	public float FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc = 400f;

	public Vector2D LauncherHintUiAnchorOffset = Vector2D.Create(50.0, -100.0);

	public Vector2D LauncherHintUiPosLerpSpeed = Vector2D.Create(5.0, 5.0);

	public Vector2D CharacterHintUiAnchorOffset = Vector2D.Create(100.0, -100.0);

	public Vector2D CharacterHintUiPosLerpSpeed = Vector2D.Create(5.0, 5.0);

	public float CharacterHintUiShowDurationWhenUpdate = 3f;

	public void UpdateFromUeData(BP_SunSpiritConfig_C ueData)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		CrowdAiConfig = ueData.CrowdAiConfig;
		CrowdAiSystemIndex = ueData.CrowdAiSystemIndex;
		AroundPlayerPosQueryRadius = ueData.AroundPlayerPosQueryRadius;
		AroundPlayerPosQueryBoidRadius = ueData.AroundPlayerPosQueryBoidRadius;
		AroundPlayerPosQueryMaxTryCount = ueData.AroundPlayerPosQueryMaxTryCount;
		FlyingEffectMaxDist = ueData.FlyingEffectMaxDist;
		FlyingEffectMinDist = ueData.FlyingEffectMinDist;
		FlyingEffectUpdateFailMaxTimeSec = ueData.FlyingEffectUpdateFailMaxTimeSec;
		FlyingEffectUpdateFailMaxCount = ueData.FlyingEffectUpdateFailMaxCount;
		FlyingEffectMaxFlyingDuration = ueData.FlyingEffectMaxFlyingDuration;
		FlyingEffectDaPath = ((FSoftObjectPtr)ueData.FlyingEffectDa).ToAssetPathName();
		FlyFromPlayerToGearInOrderFromMinToMax = ueData.FlyFromPlayerToGearInOrderFromMinToMax;
		FlyFromPlayerToGearDelayInterval = ueData.FlyFromPlayerToGearDelayInterval;
		FlyFromPlayerToGearWaitTimeBeforeFly = ueData.FlyFromPlayerToGearWaitTimeBeforeFly;
		FlyFromPlayerToGearSpeedForCalc = ueData.FlyFromPlayerToGearSpeedForCalc;
		FlyFromPlayerToGearDefaultDuration = ueData.FlyFromPlayerToGearDefaultDuration;
		FlyFromGearToPlayerInOrderFromMinToMax = ueData.FlyFromGearToPlayerInOrderFromMinToMax;
		FlyFromGearToPlayerDelayInterval = ueData.FlyFromGearToPlayerDelayInterval;
		FlyFromGearToPlayerWaitTimeBeforeFly = ueData.FlyFromGearToPlayerWaitTimeBeforeFly;
		FlyFromGearToPlayerSpeedForCalc = ueData.FlyFromGearToPlayerSpeedForCalc;
		FlyFromGearToPlayerDefaultDuration = ueData.FlyFromGearToPlayerDefaultDuration;
		FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc = ueData.FlyFromGearToPlayerMaxOffsetForReQueryTargetLoc;
		LauncherHintUiAnchorOffset.FromUeVector2D((IVector2D)(object)ueData.LauncherHintUiAnchorOffset);
		LauncherHintUiPosLerpSpeed.FromUeVector2D((IVector2D)(object)ueData.LauncherHintUiPosLerpSpeed);
		CharacterHintUiAnchorOffset.FromUeVector2D((IVector2D)(object)ueData.CharacterHintUiAnchorOffset);
		CharacterHintUiPosLerpSpeed.FromUeVector2D((IVector2D)(object)ueData.CharacterHintUiPosLerpSpeed);
		CharacterHintUiShowDurationWhenUpdate = ueData.CharacterHintUiShowDurationWhenUpdate;
	}
}
