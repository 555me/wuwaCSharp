using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckRamEnough : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		QuickHackRamManager ramManager = QuickHackModel.Instance.RamManager;
		if (ramManager == null)
		{
			return false;
		}
		float currentRam = ramManager.GetCurrentRam();
		QuickHackSkill config = skill.GetConfig();
		return currentRam >= (float)config.RamCost;
	}
}
