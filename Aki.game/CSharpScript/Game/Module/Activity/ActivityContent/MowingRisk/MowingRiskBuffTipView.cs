using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskBuffTipView : GenericPromptFloatTipsBase
{
	private class EComponent
	{
		public const int IconTexture = 0;

		public const int TitleText = 1;
	}

	public MowingRiskBuffTipView(UiViewInfo info)
		: base(info)
	{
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

	protected override void OnStart()
	{
		IMowingRiskInBattleBuffData mowingRiskInBattleBuffData = OpenParam as IMowingRiskInBattleBuffData;
		SetTextureByPath(mowingRiskInBattleBuffData.IconPath, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), mowingRiskInBattleBuffData.TitleTextId);
	}
}
