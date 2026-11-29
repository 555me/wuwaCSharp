using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class SkillBeginReplaceContext : ISkillBeginReplaceContext
{
	public Skill SourceSkill { get; set; }

	public SSkillInfo SourceSkillInfo { get; set; }

	public ISkillParam SkillParam { get; set; }

	public IReadOnlyList<Skill> SkillsToInterrupt { get; set; }

	public Action InterruptSourceSkillTargets { get; set; }
}
