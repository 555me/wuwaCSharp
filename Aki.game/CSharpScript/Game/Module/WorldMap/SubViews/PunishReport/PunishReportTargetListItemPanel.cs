using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.PunishReport;

public class PunishReportTargetListItemPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int TxtL = 0;

		public const int TexState = 1;

		public const int PnlGift = 2;

		public const int TxtLNum = 3;
	}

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

	public void SetDescLocalNewTxt(string txtKey)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, txtKey);
	}

	public void SetDescTxt(string txt)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}

	public void SetNumTxt(string txt)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(txt, true);
		}
	}

	public void SetState(EPunishReportTargetListItemPanelState state)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(state switch
		{
			EPunishReportTargetListItemPanelState.Lock => "T_MapDifficultyLock", 
			EPunishReportTargetListItemPanelState.Empty => "T_MapDifficultyEmpty", 
			EPunishReportTargetListItemPanelState.Selected => "T_MapDifficultyTick", 
			_ => "", 
		});
		SetTextureByPath(resourcePath, GetTexture(1));
	}
}
