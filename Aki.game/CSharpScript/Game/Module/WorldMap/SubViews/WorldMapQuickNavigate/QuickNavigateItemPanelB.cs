using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class QuickNavigateItemPanelB : UiPanelBase
{
	public static class EComponent
	{
		public const int TogList = 0;

		public const int TxtList = 1;
	}

	private QuickNavigateDynamicData? NavigateDynamicData;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		NavigateDynamicData = data;
		Nullable config = ConfigStateByStateId.GetConfig(data.StateId, true);
		if (config.HasValue)
		{
			UUIText text = GetText(1);
			LguiUtil instance = LguiUtil.Instance;
			State value = config.Value;
			instance.SetLocalTextNew(text, value.StateName);
			UUIExtendToggle extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				EToggleState val = (EToggleState)(data.IsSelected ? 1 : 0);
				extendToggle.SetToggleState(val, false, false, false);
			}
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (NavigateDynamicData != null)
		{
			EventSystem.Instance?.Emit(EEventName.WorldMapFirstNavigateSelect, NavigateDynamicData);
		}
	}
}
