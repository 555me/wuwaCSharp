using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class MoraleOccupiedSuccessView : UiViewBase
{
	private enum EChildType
	{
		LevelText,
		TitleText
	}

	private const float DELAY_CLOSE_TIME = 2000f;

	private UUIArtText? LevelText;

	private TimerHandle? DelayTimer;

	public MoraleOccupiedSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelText = GetArtText(0);
		if (LevelText != null)
		{
			int moraleIndomitableLevel = MoraleBattleModel.Instance.GetMoraleIndomitableLevel();
			LevelText.SetText(moraleIndomitableLevel.ToString());
		}
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAfterShow()
	{
		DelayClose();
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelayTimer();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, OnSequenceNetworkStart);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotNetworkStart, (Delegate)new Action<PlotInfo>(OnSequenceNetworkStart));
	}

	private void OnSequenceNetworkStart(PlotInfo plotInfo)
	{
		TryCloseMe();
	}

	private void TryCloseMe()
	{
		if (!IsHideOrHiding)
		{
			CloseMe();
		}
	}

	private void DelayClose()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearDelayTimer();
		DelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			DelayTimer = null;
			TryCloseMe();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}
}
