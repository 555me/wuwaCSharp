using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckUsageCountEnough : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		return skill.GetUsageCount() != 0;
	}
}
