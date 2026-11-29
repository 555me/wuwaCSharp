using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewSoundTeachItem : UiPanelBase, INewSoundItem
{
	private enum EChildType
	{
		NameText,
		IconTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Update(NewSoundDetectItemData sourceData)
	{
		SoundAreaDetectionRecord detectRecordData = sourceData.DetectRecordData;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, detectRecordData.Name);
		UUITexture texture = GetTexture(1);
		SetTextureShowUntilLoaded(detectRecordData.BigIcon, texture);
	}
}
