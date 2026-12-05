using System;
using CSharpScript.Game.Module.AdventureGuide;

public class NewSoundDetectTabItemTitleData : MultiTemplateGridDataBase<NewSoundDetectTabItemData, NewSoundDetectTabItemTitleItem>
{
	public Action<int, bool>? OnClickCallBack;

	public NewSoundDetectTabItemTitleData(NewSoundDetectTabItemData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override NewSoundDetectTabItemTitleItem CreateProxy()
	{
		return new NewSoundDetectTabItemTitleItem
		{
			OnClickCallBack = OnClickCallBack
		};
	}
}
