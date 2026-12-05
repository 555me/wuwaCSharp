using System.Collections.Generic;

public interface IRouletteListSaveData
{
	ERouletteType RouletteType { get; set; }

	List<int> RouletteIdList { get; set; }

	int ExtraItemId { get; set; }

	int EquipExploreSkillId { get; set; }
}
