using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.TipsTalk;

public class PlotBattleTipsView : PlotTipsViewBase
{
	private static class EChildCom
	{
		public const int Prefab = 0;

		public const int Icon = 1;

		public const int Name = 2;

		public const int Text = 3;
	}

	public PlotBattleTipsView()
	{
		ResourceId = "UiView_BattleTips_Prefab";
		OverrideAudioEventName = "play_external_vo_subtitle_assist";
		OverrideAudioSrcName = "external_plot_voice_assist";
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnInit()
	{
		IconItem = GetTexture(1);
		SubtitleItem = GetText(3);
		NameItem = GetText(2);
	}

	protected override UUIItem? GetParentItem()
	{
		return UiLayer.Instance.GetBattleViewUnit(3);
	}
}
