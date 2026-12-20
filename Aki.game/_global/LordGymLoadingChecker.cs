using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class LordGymLoadingChecker : ISpecialCustomLoadingTypeChecker
{
	public bool CanHandle(int instanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			return value.InstSubType == 48;
		}
		return false;
	}

	public EUiViewName? GetLoadingViewName(int instanceId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<LordGymEntranceSet> configList = ConfigLordGymEntranceSetAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		Nullable val = null;
		foreach (LordGymEntranceSet item in configList)
		{
			LordGymEntranceSet current = item;
			if (current.DungeonId == instanceId)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			return null;
		}
		LordGymEntranceSet value = val.Value;
		if (value.Id == 200104)
		{
			return EUiViewName.LordGymThird5LoadingView;
		}
		value = val.Value;
		if (value.Id == 200106)
		{
			return EUiViewName.LordGymFourthLoadingView;
		}
		value = val.Value;
		if (value.Id != 200103 && LordGymModel.Instance.LastChallengeEntryFromGuide)
		{
			return null;
		}
		return EUiViewName.LordGymLoadingView;
	}
}
