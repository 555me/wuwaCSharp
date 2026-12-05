using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

internal class RoguelikeResultRecordItem : UiPanelBase
{
	private class ERoguelikeResultRecordComponent
	{
		public const int TxtTitle = 0;

		public const int TxtNum = 1;

		public const int NewTagItem = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IRoguelikeBossChallengeData data)
	{
		GetText(1).SetText(TimeUtil.Instance.GetTimeString(data.PassTime), true);
		GetItem(2).SetUIActive(data.IsNewRecord);
	}
}
