namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectWeaponRecommendListItemData : IRoleDevelopProjectWeaponRecommendListItemData
{
	public int DevelopRoleId { get; set; }

	public int RecommendWeaponId { get; set; }

	public int? LogRoleId { get; set; }

	public ERoleDevelopCategoryType? LogMainPage { get; set; }

	public ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
