using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepChosenItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextContent = 0;

		public const int ImageIcon = 1;
	}

	private LevelSequencePlayer? SeqPlayer;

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

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnAfterShow()
	{
		SeqPlayer?.PlayLevelSequenceByName("Start");
	}

	public void Refresh(CiacconaGalChoiceData choiceData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), choiceData.Content);
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath("T_PlotReasoningIcon03"), GetTexture(1));
	}
}
