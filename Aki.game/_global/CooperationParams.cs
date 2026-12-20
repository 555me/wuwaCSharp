public class CooperationParams : ICooperationParams
{
	public ECooperationActionSource? Source { get; set; }

	public bool? ForceInheritTransform { get; set; }

	public bool? UseGoBattleSkill { get; set; }

	public bool? ShouldAiPossess { get; set; }

	public bool? IgnoreDistance { get; set; }
}
