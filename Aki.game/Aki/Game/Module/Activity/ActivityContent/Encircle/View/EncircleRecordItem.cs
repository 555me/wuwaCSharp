using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncircleRecordItem : UiPanelBase
{
	private const string RECORD_TEXT_ID = "Encircle_FewestSteps";

	private const string CURRENT_TEXT_ID = "Encircle_CurrentSteps";

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
	}

	public void Refresh(IEncircleRewardInfo rewardInfo)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		string textStringId = "Encircle_CurrentSteps";
		if (rewardInfo.IsSuccess && rewardInfo.Score.HasValue && (!rewardInfo.RecordScore.HasValue || rewardInfo.Score < rewardInfo.RecordScore))
		{
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			textStringId = "Encircle_FewestSteps";
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(rewardInfo.Score));
	}
}
