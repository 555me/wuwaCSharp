using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevelopPhantomVisionSuitItemData
{
	string Name { get; set; }

	string ButtonName { get; set; }

	EPhantomSuitItemType ItemType { get; set; }

	string TypeIcon { get; set; }

	List<PhantomMonsterItemData> MonsterDataList { get; set; }

	List<DropRewardItemData> RewardDataList { get; set; }

	int DungeonId { get; set; }

	int FetterGroupId { get; set; }

	int RoleId { get; set; }

	int? LogRoleId { get; set; }

	ERoleDevelopCategoryType? LogMainPage { get; set; }

	ERoleDevelopLogSubPage? LogSubPage { get; set; }
}
