using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.GameMainView.TrapDefense;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseRoundTips : UiViewBase
{
	private static class EComponentDefine
	{
		public const int CurrentRoundNum = 0;

		public const int EnemyItem = 1;

		public const int WarningTips = 2;
	}

	protected ITrapDefenseRoundTipsData? Data;

	private TimerHandle? TimerHandle;

	public TrapDefenseRoundTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Data = OpenParam as ITrapDefenseRoundTipsData;
		UUIArtText artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(Data.Round.ToString());
		}
		Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
		TrapDefenseWave value = currentBatchData.Value;
		bool flag = !StringUtils.IsBlank(value.WaveWarningTips);
		UUIItem item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = currentBatchData.Value;
			instance.SetLocalTextNew(text, value.WaveWarningTips);
		}
		StartTimer();
	}

	protected override void OnBeforeDestroy()
	{
		(Data?.Callback)?.Invoke();
		StopTimer();
	}

	private void StartTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
		{
			TimerHandle = null;
			CloseMe();
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void StopTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
