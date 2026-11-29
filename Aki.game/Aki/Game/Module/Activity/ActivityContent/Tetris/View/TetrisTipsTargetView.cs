using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsTargetView : TetrisTipsBaseView
{
	private static class EComponents
	{
		public const int List = 0;

		public const int Item = 1;
	}

	private Dictionary<int, int>? Param;

	private GenericLayout<TetrisTipsTargetGrid, TetrisTargetData> TargetsList;

	public TetrisTipsTargetView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		Param = OpenParam as Dictionary<int, int>;
		TargetsList = new GenericLayout<TetrisTipsTargetGrid, TetrisTargetData>((UUILayoutBase)(object)GetHorizontalLayout(0), UpdateItem);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	private void Refresh()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		List<TetrisTargetData> list = new List<TetrisTargetData>();
		foreach (KeyValuePair<int, int> item in Param)
		{
			TetrisTargetData tetrisTargetData = new TetrisTargetData();
			TetrisGem value = ActivityTetrisConfig.Instance.GetGemConfig(item.Key).Value;
			tetrisTargetData.Icon = value.TargetIconPath;
			tetrisTargetData.Num = item.Value;
			tetrisTargetData.Tip = ((item.Key == 0) ? "Tetristext_09" : "Tetristext_10");
			list.Add(tetrisTargetData);
		}
		TargetsList.RefreshByData(list);
	}

	private TetrisTipsTargetGrid UpdateItem()
	{
		return new TetrisTipsTargetGrid();
	}
}
