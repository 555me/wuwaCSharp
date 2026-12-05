using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ActivityTagInfoItem : UiPanelBase
{
	private enum EItemComponents
	{
		SprIcon,
		TxtTitle,
		TxtContent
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

	public void SetView(ActivityTitleTags data)
	{
		((UUIItem)GetSprite(0)).SetUIActive(!string.IsNullOrEmpty(data.DescInTip));
		((UUIItem)GetText(1)).SetUIActive(!string.IsNullOrEmpty(data.DescInTip));
		((UUIItem)GetText(2)).SetUIActive(!string.IsNullOrEmpty(data.DescInTip));
		if (!string.IsNullOrEmpty(data.DescInTip))
		{
			SetSpriteByPath(data.TogIcon, GetSprite(0), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TagName);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.DescInTip);
		}
	}
}
