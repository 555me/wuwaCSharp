public class ChangeRoleParams : IChangeRoleParams
{
	public bool? UseGoBattleSkill { get; set; }

	public double? CoolDown { get; set; }

	public bool? GoDownWaitSkillEnd { get; set; }

	public bool? AllowRefreshTransform { get; set; }

	public bool? ForceInheritTransform { get; set; }

	public bool? ForceChangeRole { get; set; }
}
