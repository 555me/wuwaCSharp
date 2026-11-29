using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleBossSkillTips : PinballBattleTipsBase
{
	public PinballBattleBossSkillTips(UiViewInfo viewInfo)
		: base(viewInfo)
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
		base.OnStart();
		IPinballBattleBossSkillTipsParam pinballBattleBossSkillTipsParam = OpenParam as IPinballBattleBossSkillTipsParam;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(pinballBattleBossSkillTipsParam.TextId);
		}
	}
}
