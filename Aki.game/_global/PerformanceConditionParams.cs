using System;
using System.Collections.Generic;
using Aki.Config;

public class PerformanceConditionParams
{
	public List<HashSet<int>> DisableTagIds = new List<HashSet<int>>();

	public CharacterAnimationComponent AnimComp;

	public PerformanceCondition Config;

	public PerformanceConditionParams(CharacterAnimationComponent animComp, PerformanceCondition config)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		AnimComp = animComp;
		Config = config;
		for (int i = 0; i < 3; i++)
		{
			DisableTagIds.Add(new HashSet<int>());
			Nullable val = config.DisableTags(i);
			int num = 0;
			while (true)
			{
				int num2 = num;
				GameplayTagArray value = val.Value;
				if (num2 >= value.ArrayStringLength)
				{
					break;
				}
				value = val.Value;
				int tagIdByName = GameplayTagUtils.GetTagIdByName(value.ArrayString(num));
				if (tagIdByName != 0)
				{
					DisableTagIds[i].Add(tagIdByName);
				}
				num++;
			}
		}
	}
}
