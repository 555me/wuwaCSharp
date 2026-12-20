public interface IRequestChangeRoleParams
{
	bool? FilterSameRole { get; set; }

	bool? GoDownWaitSkillEnd { get; set; }

	bool? ForceInheritTransform { get; set; }

	bool? GoBattleInvincible { get; set; }

	bool? CanUseGoBattleSkill { get; set; }

	bool? AiPossessWhenGoDown { get; set; }

	EMechaDriverUpdatePoly? MechaDriverPoly { get; set; }
}
