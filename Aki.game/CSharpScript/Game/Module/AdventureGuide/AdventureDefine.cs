using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.AdventureGuide;

public class AdventureDefine : IStaticVariableResetter
{
	public const int Monster062DetectConfID = 10010053;

	public const int BigWorldID = 8;

	public const int EDEFAULTCATEGORY = 16;

	public const int WORLD_LEVEL_MIN = 1;

	public const int WORLD_LEVEL_MAX = 8;

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EPeriodicityChallengeType, int> periodicityChallengeTypeToTarget;

	public static Dictionary<EDungeonType, CheckDungeonTypeCanShowHandlerBase> checkDungeonTypeCanShowHandlerMap;

	static AdventureDefine()
	{
		periodicityChallengeTypeToTarget = new Dictionary<EPeriodicityChallengeType, int>
		{
			{
				EPeriodicityChallengeType.None,
				0
			},
			{
				EPeriodicityChallengeType.TowerLow,
				1
			},
			{
				EPeriodicityChallengeType.TowerHigh,
				2
			},
			{
				EPeriodicityChallengeType.TowerVariation,
				3
			},
			{
				EPeriodicityChallengeType.TowerOverLoad,
				4
			},
			{
				EPeriodicityChallengeType.ShipTowerNormal,
				0
			},
			{
				EPeriodicityChallengeType.ShipTowerPeriodicity,
				0
			},
			{
				EPeriodicityChallengeType.WeeklyRogue,
				0
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		checkDungeonTypeCanShowHandlerMap = new Dictionary<EDungeonType, CheckDungeonTypeCanShowHandlerBase> { 
		{
			EDungeonType.WheelTower,
			new CheckWheelTowerCanShowHandler()
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		checkDungeonTypeCanShowHandlerMap = null;
	}
}
