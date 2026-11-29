using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

public class PhantomArenaSkillInteractFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<int, Func<PhantomArenaSkillInteractBase>> SkillInteractMap = new Dictionary<int, Func<PhantomArenaSkillInteractBase>>
	{
		{
			2,
			() => new PhantomArenaSelectSkillInteract()
		},
		{
			7,
			() => new PhantomArenaChooseCardSkillInteract()
		},
		{
			21,
			() => new PhantomArenaSelectSkillInteract()
		},
		{
			23,
			() => new PhantomArenaSelectSkillInteract()
		},
		{
			24,
			() => new PhantomArenaSelectSkillInteract()
		},
		{
			25,
			() => new PhantomArenaSelectSkillInteract()
		},
		{
			27,
			() => new PhantomArenaSelectSkillInteract()
		}
	};

	public static PhantomArenaSkillInteractBase GetSkillInteract(int buffType)
	{
		if (SkillInteractMap.TryGetValue(buffType, out Func<PhantomArenaSkillInteractBase> value))
		{
			return value();
		}
		return new PhantomArenaNormalSkillInteract();
	}

	public static bool HasSkillInteract(int buffType)
	{
		return SkillInteractMap.ContainsKey(buffType);
	}
}
