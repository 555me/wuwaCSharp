using System;
using CSharpScript.Game.NewWorld.Common.Component;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.BattleBubble;

public abstract class CodeSkill_BattleBubbleBase : CodeSkillBase
{
	protected CodeSkill_BattleBubbleBase(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	protected Entity? GetBubbleEntity(global::Skill skill)
	{
		Entity? val = FindBubbleCustomEntity();
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("SkillId", skill.SkillId);
			instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 未找到带战斗罩子的伴生物", (ReadOnlySpan<(string, object)>)buffer);
		}
		return val;
	}

	protected void SetBubbleEntityEnable(Entity bubbleEntity, bool enable)
	{
		CreatureController.Instance.SetEntityEnable(bubbleEntity, enable, GetType().Name, sync: true);
	}

	private Entity? FindBubbleCustomEntity()
	{
		int num = Entity.GetComponent<CreatureDataComponent>()?.CustomServerEntityIds.Count ?? 0;
		for (int i = 1; i <= num; i++)
		{
			int customEntityId = WorldController.Instance.GetCustomEntityId(((ObjectBase)Entity).Id, i);
			if (customEntityId != 0)
			{
				Entity val = EntitySystem.Instance.Get(customEntityId);
				if (((val != null) ? val.GetComponent<BattleBubbleComponent>() : null) != null)
				{
					return val;
				}
			}
		}
		return null;
	}
}
