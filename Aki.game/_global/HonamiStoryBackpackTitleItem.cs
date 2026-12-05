using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryBackpackTitleItem : UiPanelBase
{
	private enum EItem
	{
		Sprite,
		TxtName,
		TxtNum
	}

	protected EHonamiStoryBackpack Backpack = EHonamiStoryBackpack.Inventory;

	public HonamiStoryBackpackTitleItem(EHonamiStoryBackpackType backpackType)
	{
		Backpack = HonamiStoryDefine.Instance.HonamiBackpackTypeMap[backpackType];
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		string textStringId = Backpack switch
		{
			EHonamiStoryBackpack.Inventory => "HonamiStory_WareHouse", 
			EHonamiStoryBackpack.Backpack => "HonamiStory_BackPack", 
			EHonamiStoryBackpack.PickUpBox => "HonamiStory_FallingPile", 
			_ => "HonamiStory_BackPack", 
		};
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		string resourceId = Backpack switch
		{
			EHonamiStoryBackpack.Inventory => "SP_TipsTitleIcon2", 
			EHonamiStoryBackpack.Backpack => "SP_TipsTitleIcon1", 
			EHonamiStoryBackpack.PickUpBox => "SP_TipsTitleIcon3", 
			_ => "SP_TipsTitleIcon1", 
		};
		string path = UiResourceConfig.Instance.GetResourcePath(resourceId) ?? string.Empty;
		SetSpriteByPath(path, GetSprite(0), setSize: false);
		Refresh();
	}

	public void Refresh()
	{
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData((int)Backpack);
		int capacity = backPackData.GetCapacity();
		int occupy = backPackData.GetOccupy();
		if (Backpack == EHonamiStoryBackpack.Inventory && backPackData.GetOverflowCapacity() > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "HonamiStory_OverflowCapacity", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { occupy, capacity }));
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{occupy}/{capacity}", true);
		}
	}
}
