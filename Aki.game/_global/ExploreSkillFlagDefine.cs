using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

public class ExploreSkillFlagDefine : IStaticVariableResetter
{
	public static Dictionary<EExploreSkillType, bool>? levelExploreSkillFlagDefaultVal;

	public static EExploreSkillType[]? levelOperationRestrictExploreSkillTypes;

	static ExploreSkillFlagDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected I4, but got Unknown
		levelExploreSkillFlagDefaultVal = new Dictionary<EExploreSkillType, bool>
		{
			{
				(EExploreSkillType)210001,
				true
			},
			{
				(EExploreSkillType)210002,
				true
			},
			{
				(EExploreSkillType)210003,
				true
			},
			{
				(EExploreSkillType)210004,
				true
			},
			{
				(EExploreSkillType)210008,
				true
			},
			{
				(EExploreSkillType)210012,
				true
			},
			{
				(EExploreSkillType)210015,
				true
			},
			{
				(EExploreSkillType)210016,
				true
			},
			{
				(EExploreSkillType)210017,
				true
			},
			{
				(EExploreSkillType)210020,
				true
			},
			{
				(EExploreSkillType)210030,
				true
			},
			{
				(EExploreSkillType)800001,
				true
			},
			{
				(EExploreSkillType)800002,
				true
			},
			{
				(EExploreSkillType)10001007,
				true
			}
		};
		Dictionary<EExploreSkillType, bool>.KeyCollection keys = levelExploreSkillFlagDefaultVal.Keys;
		int num = 0;
		EExploreSkillType[] array = new EExploreSkillType[5 + keys.Count];
		foreach (EExploreSkillType item in keys)
		{
			array[num] = (EExploreSkillType)(int)item;
			num++;
		}
		array[num] = (EExploreSkillType)10001027;
		num++;
		array[num] = (EExploreSkillType)10001006;
		num++;
		array[num] = (EExploreSkillType)71014501;
		num++;
		array[num] = (EExploreSkillType)71014502;
		num++;
		array[num] = (EExploreSkillType)71014601;
		levelOperationRestrictExploreSkillTypes = array;
	}

	public static void ResetStaticDefaultValue()
	{
		levelExploreSkillFlagDefaultVal = null;
		levelOperationRestrictExploreSkillTypes = null;
	}
}
