using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public interface ISkillBeginReplaceContext
{
	Skill SourceSkill { get; }

	SSkillInfo SourceSkillInfo { get; }

	ISkillParam SkillParam { get; }

	IReadOnlyList<Skill> SkillsToInterrupt { get; }

	Action InterruptSourceSkillTargets { get; }
}
