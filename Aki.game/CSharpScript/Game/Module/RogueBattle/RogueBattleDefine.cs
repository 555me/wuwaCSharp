using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleDefine : IStaticVariableResetter
{
	public static Dictionary<ERogueResBondEffectType, string> FetterTypeIconMap;

	public const int ROLELEVEL_EFFECTSHOW_TAG = 34;

	public const int SKILLLEVEL_EFFECTSHOW_TAG = 33;

	public const int WEAPONLEVEL_EFFECTSHOW_TAG = 32;

	static RogueBattleDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FetterTypeIconMap = new Dictionary<ERogueResBondEffectType, string>
		{
			{
				ERogueResBondEffectType.Battle,
				"T_RogueFetters_03"
			},
			{
				ERogueResBondEffectType.Explore,
				"T_RogueFetters_02"
			},
			{
				ERogueResBondEffectType.Link,
				"T_RogueFetters_01"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		FetterTypeIconMap = null;
	}

	public static int SortRogueBattleRoleBondInfo(RoleBondInfo aBondInfo, RoleBondInfo bBondInfo)
	{
		if (aBondInfo.Level == bBondInfo.Level)
		{
			if (aBondInfo.CurStar == bBondInfo.CurStar)
			{
				return aBondInfo.ConfigId - bBondInfo.ConfigId;
			}
			return bBondInfo.CurStar - aBondInfo.CurStar;
		}
		return bBondInfo.Level - aBondInfo.Level;
	}

	public static int SortRogueBattleRoleBondUpdateInfo(IRogueBattleRoleBondUpdateInfo a, IRogueBattleRoleBondUpdateInfo b)
	{
		RoleBondInfo newRoleBondInfo = a.NewRoleBondInfo;
		RoleBondInfo newRoleBondInfo2 = b.NewRoleBondInfo;
		if (newRoleBondInfo.Level == newRoleBondInfo2.Level)
		{
			if (newRoleBondInfo.CurStar == newRoleBondInfo2.CurStar)
			{
				return newRoleBondInfo.ConfigId - newRoleBondInfo2.ConfigId;
			}
			return newRoleBondInfo2.CurStar - newRoleBondInfo.CurStar;
		}
		return newRoleBondInfo2.Level - newRoleBondInfo.Level;
	}
}
