using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.BattleBubble;
using Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.Mecha;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill;

public static class CodeSkillDefine
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<FName, Func<SpecialSkillBase, CodeSkillBase>> codeSkillConstructors = new Dictionary<FName, Func<SpecialSkillBase, CodeSkillBase>>
	{
		[FName.op_Implicit("Mecha_RangedCollect")] = (SpecialSkillBase specialSkill) => new CodeSkill_Mecha_RangedCollect(specialSkill),
		[FName.op_Implicit("Mecha_Hook")] = (SpecialSkillBase specialSkill) => new CodeSkill_Mecha_Hook(specialSkill),
		[FName.op_Implicit("Mecha_BurrowHook")] = (SpecialSkillBase specialSkill) => new CodeSkill_Mecha_Burrow_Hook(specialSkill),
		[FName.op_Implicit("Mecha_PreInteractTransform")] = (SpecialSkillBase specialSkill) => new CodeSkill_Mecha_PreInteractTransform(specialSkill),
		[FName.op_Implicit("SummonBattleBubble")] = (SpecialSkillBase specialSkill) => new CodeSkill_SummonBattleBubble(specialSkill),
		[FName.op_Implicit("DismissBattleBubble")] = (SpecialSkillBase specialSkill) => new CodeSkill_DismissBattleBubble(specialSkill)
	};

	public static Func<SpecialSkillBase, CodeSkillBase>? GetCodeSkillConstructor(FName codeId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return codeSkillConstructors.GetValueOrDefault(codeId);
	}

	static CodeSkillDefine()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
	}
}
