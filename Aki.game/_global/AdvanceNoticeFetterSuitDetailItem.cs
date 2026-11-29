using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class AdvanceNoticeFetterSuitDetailItem : GridProxyAbstract<IAdvanceNoticeFetterSuitDetailItemData>
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int DescText = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IAdvanceNoticeFetterSuitDetailItemData data, bool isSelected, int gridIndex)
	{
		if (!string.IsNullOrEmpty(data.TitleTextData.TextKey))
		{
			((UUIItem)GetText(0)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.TitleTextData.TextKey, data.TitleTextData.Params);
		}
		else
		{
			((UUIItem)GetText(0)).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(data.DescTextData.TextKey))
		{
			((UUIItem)GetText(1)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.DescTextData.TextKey, data.DescTextData.Params);
		}
		else
		{
			((UUIItem)GetText(1)).SetUIActive(false);
		}
	}
}
