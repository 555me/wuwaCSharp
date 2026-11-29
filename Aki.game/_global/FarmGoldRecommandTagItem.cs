using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FarmGoldRecommandTagItem : GridProxyAbstract<FarmGoldRecommendTag>
{
	private enum EComponents
	{
		Icon,
		Text
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(FarmGoldRecommendTag config, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, config.RecommendText);
		UUITexture texture = GetTexture(0);
		SetTextureByPath(config.RecommendIcon, texture);
	}
}
