using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseWaveTipView : GenericPromptFloatTipsBase
{
	private class EComponent
	{
		public const int WaveText = 0;
	}

	public TowerDefenseWaveTipView(UiViewInfo info)
		: base(info)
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
		IPromptParamHub promptParamHub = OpenParam as IPromptParamHub;
		TableTextArgNew promptMainTextObj = GenericPromptConfig.Instance.GetPromptMainTextObj(promptParamHub.PromptId.Value);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), promptMainTextObj.TextKey ?? "");
	}
}
