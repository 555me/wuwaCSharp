public interface ICooperationParams
{
	ECooperationActionSource? Source { get; set; }

	bool? ForceInheritTransform { get; set; }

	bool? UseGoBattleSkill { get; set; }

	bool? ShouldAiPossess { get; set; }

	bool? IgnoreDistance { get; set; }
}
