using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.GreatSword;

public class GreatSwordMarkTargetListItemPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int TxtDesc = 0;

		public const int TexState = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void SetDescTxt(string txt)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), txt);
	}

	public void SetState(bool completed)
	{
		string text = "";
		text = (completed ? "T_MapDifficultyTick" : "T_MapDifficultyEmpty");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		SetTextureByPath(resourcePath, GetTexture(1));
	}
}
