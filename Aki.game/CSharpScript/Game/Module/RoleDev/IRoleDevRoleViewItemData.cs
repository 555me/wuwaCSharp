using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public interface IRoleDevRoleViewItemData
{
	int RoleId { get; set; }

	int RoleLevel { get; set; }

	bool RoleLevelIsMax { get; set; }

	int BreachLevel { get; set; }

	int RoleGoalUpgradeLevel { get; set; }

	int RoleGoalBreakLevel { get; set; }

	string RoleName { get; set; }

	int GachaId { get; set; }

	bool IsForecast { get; set; }

	bool IsCall { get; set; }

	bool IsCanUpgrade { get; set; }

	bool IsCanBreach { get; set; }

	bool IsCanShowUpgradeItem { get; set; }

	bool IsCanShowBreachItem { get; set; }

	bool IsFinish { get; set; }

	bool IsAllMaterialEnough { get; set; }

	List<IRoleDevDetailItemData> DetailItems { get; set; }
}
