using System.Collections.Generic;

public class PassiveSkillData
{
	public long SkillId;

	public int TriggerHandle;

	public List<SkillActionData> Actions = new List<SkillActionData>();

	public string? TargetKey;

	public long? CombatMessageId;

	public long InstigatorId;
}
