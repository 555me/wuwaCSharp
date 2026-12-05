using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevRoleViewItemData : IRoleDevRoleViewItemData
{
	public int RoleId { get; set; }

	public int RoleLevel { get; set; }

	public bool RoleLevelIsMax { get; set; }

	public int BreachLevel { get; set; }

	public int RoleGoalUpgradeLevel { get; set; }

	public int RoleGoalBreakLevel { get; set; }

	public string RoleName { get; set; }

	public int GachaId { get; set; }

	public bool IsForecast { get; set; }

	public bool IsCall { get; set; }

	public bool IsCanUpgrade { get; set; }

	public bool IsCanBreach { get; set; }

	public bool IsCanShowUpgradeItem { get; set; }

	public bool IsCanShowBreachItem { get; set; }

	public bool IsFinish { get; set; }

	public bool IsAllMaterialEnough { get; set; }

	public List<IRoleDevDetailItemData> DetailItems { get; set; }
}
