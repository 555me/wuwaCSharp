using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public interface IQuickHackSkillCondition
{
	bool Check(QuickHackSkillInstance skillConfig, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0);
}
