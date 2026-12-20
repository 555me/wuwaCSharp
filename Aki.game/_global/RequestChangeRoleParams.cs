public class RequestChangeRoleParams : IRequestChangeRoleParams
{
	public bool? FilterSameRole { get; set; }

	public bool? GoDownWaitSkillEnd { get; set; }

	public bool? ForceInheritTransform { get; set; }

	public bool? GoBattleInvincible { get; set; }

	public bool? CanUseGoBattleSkill { get; set; }

	public bool? AiPossessWhenGoDown { get; set; }

	public EMechaDriverUpdatePoly? MechaDriverPoly { get; set; }
}
