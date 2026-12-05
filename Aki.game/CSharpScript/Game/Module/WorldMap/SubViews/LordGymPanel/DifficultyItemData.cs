using System.Collections.Generic;

namespace CSharpScript.Game.Module.WorldMap.SubViews.LordGymPanel;

public class DifficultyItemData : IDifficultyItemData
{
	public string NameTextId { get; set; } = "";

	public object[]? NameTextArg { get; set; }

	public List<ELordGymDifficultyState> StateList { get; set; }
}
