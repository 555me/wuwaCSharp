using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class HonamiStoryRoleItemData
{
	public int RoleId;

	public int ItemSubType;

	public bool BuffActive;

	public List<int>? SuitIdList;

	public List<HonamiStoryWeaponSuitActiveData>? SuitDataList;
}
