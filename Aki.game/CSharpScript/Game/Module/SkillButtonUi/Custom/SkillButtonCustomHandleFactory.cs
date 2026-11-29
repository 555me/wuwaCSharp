using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public static class SkillButtonCustomHandleFactory
{
	[StaticVariableRuleIgnore]
	public static Dictionary<ESkillButtonCustomHandle, Type> Map = new Dictionary<ESkillButtonCustomHandle, Type>
	{
		[ESkillButtonCustomHandle.KeLaiTaUltimate] = typeof(SkillButtonCustomHandleKeLaiTaUltimate),
		[ESkillButtonCustomHandle.HackFollowAttack] = typeof(SkillButtonCustomHandleHackFollowAttach),
		[ESkillButtonCustomHandle.ZanNiUltimate] = typeof(SkillButtonCustomHandleZanNiUltimate),
		[ESkillButtonCustomHandle.AimisiMobileUpDown] = typeof(SkillButtonCustomHandleAimisiMobileUpDown),
		[ESkillButtonCustomHandle.DotIndicator] = typeof(SkillButtonCustomHandleDotIndicator),
		[ESkillButtonCustomHandle.SharedHoldRingFx] = typeof(SkillButtonCustomHandleSharedHoldRingFx),
		[ESkillButtonCustomHandle.HoldRingFxSimulateRestore] = typeof(SkillButtonCustomHandleHoldRingFxSimulateRestore),
		[ESkillButtonCustomHandle.OverrideAttributeColorByTag] = typeof(SkillButtonCustomHandleOverrideAttributeColorByTag),
		[ESkillButtonCustomHandle.ExploreAsFight] = typeof(SkillButtonCustomHandleExploreAsFight),
		[ESkillButtonCustomHandle.ButtonDisappear] = typeof(SkillButtonCustomHandleButtonDisappear)
	};

	public static SkillButtonCustomHandleBase? GetSkillButtonCustomHandleById(int customHandleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (customHandleId == 0)
		{
			return null;
		}
		Nullable config = ConfigSkillButtonCustomById.GetConfig(customHandleId, true);
		if (!config.HasValue)
		{
			return null;
		}
		SkillButtonCustom value = config.Value;
		SkillButtonCustomHandleBase skillButtonCustomHandleByType = GetSkillButtonCustomHandleByType((ESkillButtonCustomHandle)value.Type);
		if (skillButtonCustomHandleByType != null)
		{
			SkillButtonCustom value2 = config.Value;
			skillButtonCustomHandleByType.TagIds.AddRange(value2.GetTagIdsArray() ?? Array.Empty<int>());
			skillButtonCustomHandleByType.BuffIds.AddRange(value2.GetBuffIdsArray() ?? Array.Empty<long>());
			for (int i = 0; i < value2.ParamsLength; i++)
			{
				skillButtonCustomHandleByType.Params.Add(value2.Params(i));
			}
		}
		return skillButtonCustomHandleByType;
	}

	public static SkillButtonCustomHandleBase? GetSkillButtonCustomHandleByType(ESkillButtonCustomHandle customHandleType)
	{
		if (Map.TryGetValue(customHandleType, out Type value) && value != null)
		{
			SkillButtonCustomHandleBase obj = Activator.CreateInstance(value) as SkillButtonCustomHandleBase;
			obj.HandleType = customHandleType;
			return obj;
		}
		return null;
	}
}
