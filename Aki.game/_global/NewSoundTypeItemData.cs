using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class NewSoundTypeItemData : INewSoundTypeItemData
{
	public EUiTabViewName? FromTabViewName { get; set; }

	public EDungeonType TypeId { get; set; }
}
