using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffStartTrackPopupView : UiViewBase
{
	private static class EComponents
	{
		public const int TitleText = 0;
	}

	public SheriffStartTrackPopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is SheriffStartTrackPopupViewData sheriffStartTrackPopupViewData)
		{
			Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(sheriffStartTrackPopupViewData.AnomalyId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			object textStringId;
			if (!anomalyConfigById.HasValue)
			{
				textStringId = null;
			}
			else
			{
				SheriffAnomaly valueOrDefault = anomalyConfigById.GetValueOrDefault();
				textStringId = valueOrDefault.Name;
			}
			instance.SetLocalTextNew(text, (string?)textStringId);
		}
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}
