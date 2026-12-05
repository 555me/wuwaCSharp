using CSharpScript.Game.Module.AdventureGuide;

public class NewSoundDetectTabItemDungeonData : MultiTemplateGridDataBase<NewSoundDetectTabItemData, NewSoundDetectTabItemDungeonItem>
{
	public NewSoundDetectTabItemDungeonData(NewSoundDetectTabItemData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override NewSoundDetectTabItemDungeonItem CreateProxy()
	{
		return new NewSoundDetectTabItemDungeonItem();
	}
}
