using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckTargetMatch : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		QuickHackSkill config = skill.GetConfig();
		int targetType = config.TargetType;
		if (targetType == 2)
		{
			return true;
		}
		if (hackType.HasValue)
		{
			return targetType == (int)hackType.Value;
		}
		return false;
	}
}
