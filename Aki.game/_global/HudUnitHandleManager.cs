using System;
using System.Collections.Generic;

public class HudUnitHandleManager
{
	public static void Init()
	{
		HudUnitManager.Instance.HudUnitHandleClassArray = new Type[11]
		{
			typeof(LockCursorHandle),
			typeof(StrengthHandle),
			typeof(AimHandle),
			typeof(MonsterCursorHandle),
			typeof(ManipulateCursorHandle),
			typeof(ManipulateAimHandle),
			typeof(LockExecutionHandle),
			typeof(CameraAimHandle),
			typeof(LockPredictedHandle),
			typeof(RoleSideEnergyHandle),
			typeof(SlowTimeHandle)
		};
		HudUnitManager.Instance.HudUnitHandleClassMap = new Dictionary<EHudUnitType, Type>
		{
			{
				EHudUnitType.MigrationStrength,
				typeof(MigrationStrengthHandle)
			},
			{
				EHudUnitType.FollowShootAim,
				typeof(FollowShootAimHandle)
			},
			{
				EHudUnitType.FollowShootAutoAim,
				typeof(FollowShootAutoAimHandle)
			},
			{
				EHudUnitType.FollowShootOnlyAutoAim,
				typeof(FollowShootAutoAimHandle)
			},
			{
				EHudUnitType.FollowShootVisionCar,
				typeof(FollowShootAutoAimHandle)
			},
			{
				EHudUnitType.TreasureCompass,
				typeof(TreasureCompassHandle)
			},
			{
				EHudUnitType.FlyRaceStrength,
				typeof(FlyRaceStrengthHandle)
			},
			{
				EHudUnitType.LuPaAim,
				typeof(LuPaAimHandle)
			},
			{
				EHudUnitType.WeeklyRogue,
				typeof(WeeklyRogueHandle)
			},
			{
				EHudUnitType.TDFollowShootAim,
				typeof(TDFollowShootAimHandle)
			},
			{
				EHudUnitType.AiMiSiHud,
				typeof(AiMiSiHudHandle)
			},
			{
				EHudUnitType.FollowShootAutoAimNoRing,
				typeof(FollowShootAutoAimHandle)
			},
			{
				EHudUnitType.RoverlikeMonsterCursor,
				typeof(RoverlikeMonsterCursorHandle)
			}
		};
	}
}
