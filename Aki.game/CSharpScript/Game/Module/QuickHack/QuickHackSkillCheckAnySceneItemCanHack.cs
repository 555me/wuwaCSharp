using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillCheckAnySceneItemCanHack : IQuickHackSkillCondition
{
	public bool Check(QuickHackSkillInstance skill, EQuickHackTargetType? hackType, IEnumerable<EntityHandle>? targets, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (targets == null)
		{
			return false;
		}
		QuickHackSkill config = skill.GetConfig();
		int id = config.Id;
		foreach (EntityHandle target in targets)
		{
			if (target.Valid)
			{
				SceneItemQuickHackComponent component = ((Entity)target.Entity).GetComponent<SceneItemQuickHackComponent>();
				if (component != null && component.CheckCanHack(id))
				{
					return true;
				}
			}
		}
		return false;
	}
}
