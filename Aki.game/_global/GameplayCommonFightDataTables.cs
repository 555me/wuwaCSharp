using System;
using Aki.Protocol;
using UnrealEngine;

public class GameplayCommonFightDataTables : IStaticVariableResetter
{
	public UDataTable? RoleSkillDataTable;

	public UDataTable? BulletDataTable;

	public UDataTable? HitEffectDataTable;

	private static GameplayCommonFightDataTables? _gameplayCommonFightDataTables;

	static GameplayCommonFightDataTables()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_gameplayCommonFightDataTables = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_gameplayCommonFightDataTables = null;
	}

	public static void SetGameplayCommonFightDataTables(GameplayCommonFightDataTables? data)
	{
		_gameplayCommonFightDataTables = data;
	}

	public static UDataTable? GetGameplayCommonSkillInfoTable(EEntityType entityType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)entityType == 0)
		{
			return _gameplayCommonFightDataTables?.RoleSkillDataTable;
		}
		return null;
	}

	public static UDataTable? GetGameplayCommonBulletDataTable()
	{
		return _gameplayCommonFightDataTables?.BulletDataTable;
	}

	public static UDataTable? GetGameplayCommonHitEffectDataTable()
	{
		return _gameplayCommonFightDataTables?.HitEffectDataTable;
	}
}
