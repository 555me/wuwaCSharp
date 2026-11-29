using AkiClient.Game.Aki.Character.BaseCharacter;

public class SkillTargetImpl : ISkillTarget
{
	public int? LockOnConfigId { get; set; }

	public ESkillTargetPriority? SkillTargetPriority { get; set; }

	public bool? ShowTarget { get; set; }

	public bool? GlobalTarget { get; set; }

	public string? BlackboardKey { get; set; }

	public double? SkillTargetRemainTime { get; set; }
}
