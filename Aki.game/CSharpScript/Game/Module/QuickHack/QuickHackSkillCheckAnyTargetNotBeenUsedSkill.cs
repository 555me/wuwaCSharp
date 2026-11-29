using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckAnyTargetNotBeenUsedSkill : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (targets == null)
		{
			return false;
		}
		Dictionary<int, HashSet<int>> targetBeenUsedSkillRecordMap = QuickHackModel.Instance.TargetBeenUsedSkillRecordMap;
		if (targetBeenUsedSkillRecordMap == null)
		{
			return true;
		}
		QuickHackSkill config = skill.GetConfig();
		int id = config.Id;
		foreach (EntityHandle target in targets)
		{
			if (target.Valid)
			{
				if (!targetBeenUsedSkillRecordMap.TryGetValue(target.Id, out var value))
				{
					return true;
				}
				if (!value.Contains(id))
				{
					return true;
				}
			}
		}
		return false;
	}
}
