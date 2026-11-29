using System.Collections.Generic;

public class RouletteListSaveData : IRouletteListSaveData
{
	public ERouletteType RouletteType { get; set; }

	public List<int> RouletteIdList { get; set; }

	public int ExtraItemId { get; set; }

	public int EquipExploreSkillId { get; set; }
}
