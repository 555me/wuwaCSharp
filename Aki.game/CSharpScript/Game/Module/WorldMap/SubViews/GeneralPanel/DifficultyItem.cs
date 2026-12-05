using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.GeneralPanel;

public class DifficultyItem : UiPanelBase, IGridProxy<DarkCoastDeliveryLevelData>
{
	public IScrollViewDelegate<IGridProxy<DarkCoastDeliveryLevelData>, DarkCoastDeliveryLevelData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(DarkCoastDeliveryLevelData data, bool isSelected, int gridIndex)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = ((data.GetDarkCoastDeliveryGuardState() == MingSuDefine.EDarkCoastDeliveryLevelDataState.Received) ? "T_MapDifficultyTick" : "T_MapDifficultyEmpty");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			SetTextureByPath(resourcePath, GetTexture(1));
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "DarkShoreBossFirst_Text");
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			DarkCoastDelivery config = data.Config;
			defaultInterpolatedStringHandler.AppendFormatted(config.RewardCount);
			defaultInterpolatedStringHandler.AppendLiteral("x");
			text3.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DarkCoastDeliveryLevelData data, int gridIndex)
	{
		return GridIndex;
	}
}
