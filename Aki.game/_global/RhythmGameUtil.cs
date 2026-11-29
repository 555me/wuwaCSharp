using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using UnrealEngine;

public class RhythmGameUtil
{
	public static TArray<FKuroRhythmSkillEffectParam> GetRhythmGameSkillEffectParam(int roleId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		TArray<FKuroRhythmSkillEffectParam> val = new TArray<FKuroRhythmSkillEffectParam>();
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(roleId);
		if (!rhythmRoleById.HasValue)
		{
			return val;
		}
		RhythmRole value = rhythmRoleById.Value;
		foreach (int item in value.SkillEffectListIter())
		{
			Nullable rhythmRoleEffectById = RhythmShipConfig.Instance.GetRhythmRoleEffectById(item);
			if (rhythmRoleEffectById.HasValue)
			{
				FKuroRhythmSkillEffectParam val2 = new FKuroRhythmSkillEffectParam();
				RhythmEffect value2 = rhythmRoleEffectById.Value;
				val2.EffectType = value2.Type;
				TArray<string> val3 = new TArray<string>();
				value2 = rhythmRoleEffectById.Value;
				if (value2.Param1 != "")
				{
					value2 = rhythmRoleEffectById.Value;
					val3.Add(value2.Param1);
				}
				value2 = rhythmRoleEffectById.Value;
				if (value2.Param2 != "")
				{
					value2 = rhythmRoleEffectById.Value;
					val3.Add(value2.Param2);
				}
				value2 = rhythmRoleEffectById.Value;
				if (value2.Param3 != "")
				{
					value2 = rhythmRoleEffectById.Value;
					val3.Add(value2.Param3);
				}
				val2.EffectParams = val3;
				val.Add(val2);
			}
		}
		return val;
	}
}
