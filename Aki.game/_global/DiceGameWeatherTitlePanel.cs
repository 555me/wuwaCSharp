using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

internal sealed class DiceGameWeatherTitlePanel : SyncGridProxyAbstract<DiceGameWeatherText>
{
	private enum EComponents
	{
		WeatherIconSprite,
		WeatherNameText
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

	public override void Refresh(DiceGameWeatherText data)
	{
		string text = ConfigMultiTextLang.GetLocalTextNew(data.NameTextKey, (string)null) ?? string.Empty;
		if (data.Current.HasValue && data.Current.Value != 0)
		{
			text = text + " (" + data.Current.Value + ")";
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(data.Icon);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (flag)
		{
			SetSpriteByPath(data.Icon, GetSprite(0), setSize: false);
		}
	}
}
