using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public interface INewSoundTypeItemData
{
	EUiTabViewName? FromTabViewName { get; set; }

	EDungeonType TypeId { get; set; }
}
