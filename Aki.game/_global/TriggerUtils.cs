using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public static class TriggerUtils
{
	public static int[] GetSkillTypes(IReadOnlyList<ESkillGenre>? skillGenres)
	{
		if (skillGenres == null || skillGenres.Count == 0)
		{
			return Array.Empty<int>();
		}
		int[] array = new int[skillGenres.Count];
		for (int i = 0; i < skillGenres.Count; i++)
		{
			array[i] = (int)skillGenres[i];
		}
		return array;
	}

	public static string[] GetBattleFlags(IReadOnlyList<string>? battleFlags)
	{
		if (battleFlags == null || battleFlags.Count == 0)
		{
			return Array.Empty<string>();
		}
		string[] array = new string[battleFlags.Count];
		for (int i = 0; i < battleFlags.Count; i++)
		{
			array[i] = battleFlags[i];
		}
		return array;
	}

	public static object? GetTarget(Entity? owner, ETriggerTargetType targetType)
	{
		return targetType switch
		{
			ETriggerTargetType.Self => owner, 
			ETriggerTargetType.LocalFormation => SceneTeam.Local, 
			ETriggerTargetType.AllFormation => SceneTeam.All, 
			ETriggerTargetType.Enemy => null, 
			_ => null, 
		};
	}
}
