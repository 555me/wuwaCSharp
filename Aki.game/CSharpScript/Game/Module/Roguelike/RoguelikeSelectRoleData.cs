using System.Collections.Generic;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSelectRoleData
{
	public ERoguelikeSelectRoleType Type = ERoguelikeSelectRoleType.Open;

	public List<RoleDataBase> RoleIdList = new List<RoleDataBase>();

	public List<int> LimitRoleList = new List<int>();

	public List<int> RecommendedRoleList = new List<int>();

	public int AddRoleLevel;

	public int AddWeaponLevel;

	public int MaxLevel;

	public RoguelikeSelectRoleData(ERoguelikeSelectRoleType roleType, List<RoleDataBase> roleIdList, int addRoleLevel, int addWeaponLevel, int maxLevel, List<int> limitRoleList = null, List<int> recommendedRoleList = null)
	{
		Type = roleType;
		RoleIdList = roleIdList;
		AddRoleLevel = addRoleLevel;
		AddWeaponLevel = addWeaponLevel;
		MaxLevel = maxLevel;
		if (limitRoleList != null)
		{
			LimitRoleList = limitRoleList;
		}
		if (recommendedRoleList != null)
		{
			RecommendedRoleList = recommendedRoleList;
		}
	}
}
