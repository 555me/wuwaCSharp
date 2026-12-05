using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDungeonTypes : LevelConditionBase, IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly string[][] paramList;

	private static HashSet<int> typeSet;

	private static HashSet<int> subTypeSet;

	static LevelConditionCheckDungeonTypes()
	{
		paramList = new string[8][]
		{
			new string[2] { "Type1", "SubType1" },
			new string[2] { "Type2", "SubType2" },
			new string[2] { "Type3", "SubType3" },
			new string[2] { "Type4", "SubType4" },
			new string[2] { "Type5", "SubType5" },
			new string[2] { "Type6", "SubType6" },
			new string[2] { "Type7", "SubType7" },
			new string[2] { "Type8", "SubType8" }
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		typeSet.Clear();
		subTypeSet.Clear();
		string[][] array = paramList;
		foreach (string[] array2 in array)
		{
			string limitParams = inConditionInfo.GetLimitParams(array2[0]);
			if (limitParams != null)
			{
				break;
			}
			string limitParams2 = inConditionInfo.GetLimitParams(array2[1]);
			if (limitParams2 != null)
			{
				break;
			}
			int result = 0;
			int result2 = 0;
			bool flag = int.TryParse(limitParams, out result);
			bool flag2 = int.TryParse(limitParams2, out result2);
			if (flag & flag2)
			{
				typeSet.Add(result);
				subTypeSet.Add(result2);
			}
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instanceId);
		if (!val.HasValue)
		{
			return false;
		}
		HashSet<int> hashSet = typeSet;
		InstanceDungeon value = val.Value;
		if (!hashSet.Contains(value.InstType))
		{
			return false;
		}
		HashSet<int> hashSet2 = subTypeSet;
		value = val.Value;
		if (!hashSet2.Contains(value.InstSubType))
		{
			return false;
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		typeSet = new HashSet<int>();
		subTypeSet = new HashSet<int>();
	}

	public static void ResetStaticDefaultValue()
	{
		typeSet = null;
		subTypeSet = null;
	}
}
