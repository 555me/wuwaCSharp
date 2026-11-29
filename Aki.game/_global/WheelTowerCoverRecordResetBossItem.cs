using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerCoverRecordResetBossItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(IWheelTowerCoverRecordData oldData, IWheelTowerCoverRecordData newData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTowerEndlessFinishedNum", new _003C_003Ez__ReadOnlySingleElementList<object>(oldData.BossRound.ToString()));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTowerEndlessFinishedNum", new _003C_003Ez__ReadOnlySingleElementList<object>(newData.BossRound.ToString()));
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{oldData.BossWave}/{oldData.NeedChallengeBossWaveNum}", true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText($"{newData.BossWave}/{newData.NeedChallengeBossWaveNum}", true);
		}
	}
}
