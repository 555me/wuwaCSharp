public interface IChangeRoleParams
{
	bool? UseGoBattleSkill { get; set; }

	double? CoolDown { get; set; }

	bool? GoDownWaitSkillEnd { get; set; }

	bool? AllowRefreshTransform { get; set; }

	bool? ForceInheritTransform { get; set; }

	bool? ForceChangeRole { get; set; }
}
