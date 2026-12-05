using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;

public class DangoBrawlPlayRateButton : UiPanelBase
{
	private enum EComp
	{
		BtnSpeed,
		PanelOn,
		PanelOff,
		TxtSpeed
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedSpeed));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RefreshPlayRateShow();
	}

	public void RefreshPlayRateShow()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		float playRate = DangoBrawlModel.Instance.GetPlayRate();
		UUIText text = GetText(3);
		if (text != null)
		{
			text.SetText(playRate.ToString("F1") + "X", true);
		}
		bool flag = playRate != 1f;
		if (text != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void OnClickedSpeed()
	{
		DangoBrawlModel.Instance.SetPlayRate();
		RefreshPlayRateShow();
	}
}
