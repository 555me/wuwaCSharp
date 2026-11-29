using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingGetTagItem : UiPanelBase
{
	private class ETagComponents
	{
		public const int SpriteBg = 0;

		public const int Txt = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshTag(EFishingQteGetItemTagType tagType)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		string text2 = null;
		string text3 = null;
		switch (tagType)
		{
		case EFishingQteGetItemTagType.Extra:
			text = "Reward_Tag_Extra";
			text2 = ConfigCommonParamById.GetStringConfig("Reward_Tag_Extra_Bg_Color");
			text3 = ConfigCommonParamById.GetStringConfig("Reward_Tag_Extra_Text_Color");
			break;
		case EFishingQteGetItemTagType.Multiply:
			text = "Reward_Tag_Magnification";
			text2 = ConfigCommonParamById.GetStringConfig("Reward_Tag_Magnification_Bg_Color");
			text3 = ConfigCommonParamById.GetStringConfig("Reward_Tag_Magnification_Text_Color");
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			GetText(1).ShowTextNew(text);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			((UUIItem)GetText(1)).SetColor(FColor.FromHex(text3));
		}
		if (!string.IsNullOrEmpty(text2))
		{
			((UUIItem)GetSprite(0)).SetColor(FColor.FromHex(text2));
		}
	}
}
