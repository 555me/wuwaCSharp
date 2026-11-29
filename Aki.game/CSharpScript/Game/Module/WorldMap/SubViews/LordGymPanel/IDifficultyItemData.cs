using System.Collections.Generic;

namespace CSharpScript.Game.Module.WorldMap.SubViews.LordGymPanel;

public interface IDifficultyItemData
{
	string NameTextId { get; set; }

	object[]? NameTextArg { get; set; }

	List<ELordGymDifficultyState> StateList { get; set; }
}
