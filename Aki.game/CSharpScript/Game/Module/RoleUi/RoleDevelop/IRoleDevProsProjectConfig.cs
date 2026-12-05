using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevProsProjectConfig
{
	int Id { get; set; }

	int ElementId { get; set; }

	string RoleName { get; set; }

	int RoleExperience { get; set; }

	int RoleGoalLevel { get; set; }

	int WeaponGoalLevel { get; set; }

	int WeaponExperience { get; set; }

	List<int> RoleItemGroup { get; set; }

	List<int> WeaponBreachItemGroup { get; set; }

	int WeaponType { get; set; }

	List<int> SkillItemGroup { get; set; }

	List<int> PrefectSkillLevel { get; set; }

	string RoleHeadIcon { get; set; }

	string RoleHeadIconSmall { get; set; }

	string FormationRoleCard { get; set; }
}
