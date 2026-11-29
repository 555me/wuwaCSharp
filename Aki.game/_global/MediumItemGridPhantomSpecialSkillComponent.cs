using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridPhantomSpecialSkillComponent : MediumItemGridComponent
{
	private class EComponent
	{
		public const int SpriteTag = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_VisionTag";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is EMediumItemGridPhantomSpecialSkill eMediumItemGridPhantomSpecialSkill)
		{
			bool flag = eMediumItemGridPhantomSpecialSkill != EMediumItemGridPhantomSpecialSkill.Hide;
			SetActive(flag);
			if (flag)
			{
				string text = null;
				text = ((eMediumItemGridPhantomSpecialSkill != EMediumItemGridPhantomSpecialSkill.ShowAvailable) ? "/Game/Aki/UI/UIResources/Common/Atlas/SP_ItemVisionB.SP_ItemVisionB" : "/Game/Aki/UI/UIResources/Common/Atlas/SP_ItemVision.SP_ItemVision");
				UUISprite sprite = GetSprite(0);
				SetSpriteByPath(text, sprite, setSize: false);
			}
		}
	}
}
