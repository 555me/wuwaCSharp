using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckAnyMonsterTypeMatch : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		if (targets == null)
		{
			return false;
		}
		if (extraParams == null || paramsLength <= 0)
		{
			return false;
		}
		int num = 0;
		using (IEnumerator<string> enumerator = extraParams.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = int.Parse(enumerator.Current);
			}
		}
		foreach (EntityHandle target in targets)
		{
			if (target.Valid)
			{
				Nullable monsterMatchType = ((Entity)target.Entity).GetComponent<CreatureDataComponent>().GetMonsterMatchType();
				if (monsterMatchType.HasValue && (int)monsterMatchType.Value == num)
				{
					return true;
				}
			}
		}
		return false;
	}
}
