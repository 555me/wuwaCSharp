namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public interface IRoleDevelopProjectWeaponRecommendListItemData
{
	int DevelopRoleId { get; set; }

	int RecommendWeaponId { get; set; }

	int? LogRoleId { get; set; }

	ERoleDevelopCategoryType? LogMainPage { get; set; }

	ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
