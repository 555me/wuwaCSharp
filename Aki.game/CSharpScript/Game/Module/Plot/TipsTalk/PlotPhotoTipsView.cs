using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.TipsTalk;

public class PlotPhotoTipsView : PlotTipsViewBase
{
	private static class EChildCom
	{
		public const int Icon = 0;

		public const int Text = 1;
	}

	public PlotPhotoTipsView()
	{
		ResourceId = "UiView_PhotoTips_Prefab";
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnInit()
	{
		IconItem = GetTexture(0);
		SubtitleItem = GetText(1);
	}

	protected override UUIItem? GetParentItem()
	{
		return UiLayer.Instance.GetLayerRootUiItem(ELayerType.BattleFloat);
	}
}
