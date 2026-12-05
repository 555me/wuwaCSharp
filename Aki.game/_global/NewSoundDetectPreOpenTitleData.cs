using System;
using CSharpScript.Game.Module.AdventureGuide;

public class NewSoundDetectPreOpenTitleData : MultiTemplateGridDataBase<NewSoundDetectTabItemData, NewSoundDetectPreOpenTitleItem>
{
	public Action<int, bool>? OnClickCallBack;

	public NewSoundDetectPreOpenTitleData(NewSoundDetectTabItemData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override NewSoundDetectPreOpenTitleItem CreateProxy()
	{
		return new NewSoundDetectPreOpenTitleItem
		{
			OnClickCallBack = OnClickCallBack
		};
	}
}
