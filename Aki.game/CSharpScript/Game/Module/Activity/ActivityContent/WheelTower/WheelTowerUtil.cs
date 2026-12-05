using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public static class WheelTowerUtil
{
	public static Nullable GetLastMedalConfigByGroupId(int groupId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewTowerMedal> medalConfigListByGroupId = WheelTowerConfig.Instance.GetMedalConfigListByGroupId(groupId);
		if (medalConfigListByGroupId == null || medalConfigListByGroupId.Count == 0)
		{
			return null;
		}
		NewTowerMedal value = medalConfigListByGroupId[0];
		for (int i = 1; i < medalConfigListByGroupId.Count; i++)
		{
			NewTowerMedal val = medalConfigListByGroupId[i];
			if (val.Target > value.Target)
			{
				value = medalConfigListByGroupId[i];
			}
		}
		return value;
	}
}
