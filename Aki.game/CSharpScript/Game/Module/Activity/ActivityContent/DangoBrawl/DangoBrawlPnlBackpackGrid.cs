using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPnlBackpackGrid : UiPanelBase
{
	private enum EComponents
	{
		SprGreen,
		SprRed
	}

	private PanelPos PanelPos = new PanelPos(0, 0);

	private EDangoBrawlGridState State;

	public PanelPos MyPanelPos => PanelPos;

	public EDangoBrawlGridState MyState => State;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void BindData(PanelPos panelPos)
	{
		PanelPos = panelPos;
		SetGridState(EDangoBrawlGridState.Default);
	}

	public void SetGridState(EDangoBrawlGridState state)
	{
		State = state;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state == EDangoBrawlGridState.Success);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(state == EDangoBrawlGridState.Fail);
		}
	}
}
