using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevelopPhantomVisionSuitItemData : IRoleDevelopPhantomVisionSuitItemData
{
	public string Name { get; set; }

	public string ButtonName { get; set; }

	public EPhantomSuitItemType ItemType { get; set; }

	public string TypeIcon { get; set; }

	public List<PhantomMonsterItemData> MonsterDataList { get; set; }

	public List<DropRewardItemData> RewardDataList { get; set; }

	public int DungeonId { get; set; }

	public int FetterGroupId { get; set; }

	public int RoleId { get; set; }

	public int? LogRoleId { get; set; }

	public ERoleDevelopCategoryType? LogMainPage { get; set; }

	public ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
