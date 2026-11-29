using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackConditionInfo(EQuickHackSkillCondition type, IEnumerable<string>? extraParams, int paramsLength)
{
	public readonly EQuickHackSkillCondition Type = type;

	public readonly IEnumerable<string>? ExtraParams = extraParams;

	public readonly int ParamsLength = paramsLength;
}
