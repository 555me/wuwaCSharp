using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevProsProjectConfig : IRoleDevProsProjectConfig
{
	public int Id { get; set; }

	public int ElementId { get; set; }

	public string RoleName { get; set; } = string.Empty;

	public int RoleExperience { get; set; }

	public int RoleGoalLevel { get; set; }

	public int WeaponGoalLevel { get; set; }

	public int WeaponExperience { get; set; }

	public List<int> RoleItemGroup { get; set; } = new List<int>();

	public List<int> WeaponBreachItemGroup { get; set; } = new List<int>();

	public int WeaponType { get; set; }

	public List<int> SkillItemGroup { get; set; } = new List<int>();

	public List<int> PrefectSkillLevel { get; set; } = new List<int>();

	public string RoleHeadIcon { get; set; } = string.Empty;

	public string RoleHeadIconSmall { get; set; } = string.Empty;

	public string FormationRoleCard { get; set; } = string.Empty;
}
