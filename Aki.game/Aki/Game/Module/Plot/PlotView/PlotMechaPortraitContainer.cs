using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.Plot.PlotView;

public class PlotMechaPortraitContainer : UiPanelBase
{
	private const int PNL_OFFSET = 0;

	private const string ResourceId = "UiItem_MechaPhoneCallContent";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	public UniTask CreateForPlotViewHudAsync(UUIItem plotRoot)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByResourceIdAsync("UiItem_MechaPhoneCallContent", plotRoot);
	}

	public UUIItem? GetPlotCommunicationParent()
	{
		if (WaitToDestroy || IsDestroyOrDestroying)
		{
			return null;
		}
		UUIItem item = GetItem(0);
		if (!ObjectUtils.IsValid((UObject)(object)item))
		{
			return null;
		}
		return item;
	}
}
