using AkiClient.Game.Aki.Character.BaseCharacter;

public interface ISkillTarget
{
	int? LockOnConfigId { get; set; }

	ESkillTargetPriority? SkillTargetPriority { get; set; }

	bool? ShowTarget { get; set; }

	bool? GlobalTarget { get; set; }

	string? BlackboardKey { get; set; }

	double? SkillTargetRemainTime { get; set; }
}
