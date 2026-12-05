using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchBuffItem : GridProxyAbstract<FloroRanchBuffData>
{
	private class EComponentDefine
	{
		public const int Item = 0;

		public const int CountItem = 1;

		public const int CountNum = 2;

		public const int NameText = 3;

		public const int CurrencyTexture = 4;

		public const int CurrencyText = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(3),
			ViewType = ETermExplanationViewType.Center,
			Style = ETermExplanationViewStyle.FloroRanch,
			ReportType = ETermExplanationReportType.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(3));
	}

	public override void Refresh(FloroRanchBuffData data, bool isSelected, int gridIndex)
	{
		int remindDay = data.RemindDay;
		bool flag = remindDay > 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(remindDay.ToString(), true);
			}
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.ShowTextNew(data.GetBuffName());
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(false);
		}
	}
}
