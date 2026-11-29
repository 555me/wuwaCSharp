using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class QuickNavigateItemPanelA : UiPanelBase
{
	public static class EComponent
	{
		public const int UiItemStripF2 = 0;

		public const int TxtName = 1;

		public const int TexIcon = 2;

		public const int SprArrow = 3;
	}

	private QuickNavigateDynamicData? NavigateDynamicData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public void RefreshByData(QuickNavigateDynamicData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		NavigateDynamicData = data;
		Nullable config = ConfigCountryById.GetConfig(data.CountryId, true);
		if (config.HasValue)
		{
			UUIText text = GetText(1);
			LguiUtil instance = LguiUtil.Instance;
			Country value = config.Value;
			instance.SetLocalTextNew(text, value.Title);
			UUITexture texture = GetTexture(2);
			value = config.Value;
			SetTextureByPath(value.Logo, texture);
			bool hasState = NavigateDynamicData.HasState;
			UpdateToggleSetState();
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(hasState);
			}
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		UpdateToggleSetState();
		if (NavigateDynamicData != null)
		{
			EventSystem.Instance?.Emit(EEventName.WorldMapFirstNavigateSelect, NavigateDynamicData);
		}
	}

	private void UpdateToggleSetState()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null && NavigateDynamicData != null)
		{
			if (NavigateDynamicData.HasState)
			{
				extendToggle.SetToggleState((EToggleState)(NavigateDynamicData.IsExpand ? 1 : 0), false, false, false);
			}
			else
			{
				extendToggle.SetToggleState((EToggleState)(NavigateDynamicData.IsSelected ? 1 : 0), false, false, false);
			}
		}
	}
}
