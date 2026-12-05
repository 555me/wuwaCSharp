using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionFetterDescItem : GridProxyAbstract<VisionFetterDescData>
{
	private class EVisionFetterDescItem
	{
		public const int TitleText = 0;

		public const int ContentTextOne = 1;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(VisionFetterDescData data, bool isSelected, int gridIndex)
	{
		int value = data.Value;
		RefreshContent(value);
		RefreshName(value, data.Key);
	}

	private void RefreshName(int fetterId, int needNum)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(fetterId);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(phantomFetterById.Name, (string)null);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(localTextNew ?? "", true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "VisionFetterDetailViewName", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			localTextNew,
			needNum.ToString()
		}));
	}

	private void RefreshContent(int fetterId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(fetterId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), phantomFetterById.EffectDescription, phantomFetterById.EffectDescriptionParam());
	}
}
