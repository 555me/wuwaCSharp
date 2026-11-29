using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengeOccupiedSuccessView : UiViewBase
{
	private enum EComponentType
	{
		LevelText,
		TitleText,
		ClearTipsItem
	}

	private const float DELAY_CLOSE_TIME = 2000f;

	private const float ROLLING_DURATION = 500f;

	private UUIArtText? LevelText;

	private TimerHandle? DelayTimer;

	private TimerHandle? RollingTimer;

	public new FlagChallengeOccupiedSuccessViewParams? OpenParam => base.OpenParam as FlagChallengeOccupiedSuccessViewParams;

	public FlagChallengeOccupiedSuccessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		int activityId = OpenParam.ActivityId;
		LevelText = GetArtText(0);
		if (LevelText != null)
		{
			AActor owner = ((UActorComponent)LevelText).GetOwner();
			((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
			int preCalculatedLevel = FlagChallengeBattleModel.Instance.GetPreCalculatedLevel();
			LevelText.SetText(preCalculatedLevel.ToString());
		}
		int strongholdId = OpenParam.StrongholdId;
		FlagChallengeStrongholdData strongholdData = FlagChallengeModel.Instance.GetFlagChallengeData(activityId).GetStrongholdData(strongholdId);
		GetItem(2).SetUIActive(strongholdData.IsBossStronghold());
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAfterShow()
	{
		UUIArtText? levelText = LevelText;
		AActor obj = ((levelText != null) ? ((UActorComponent)levelText).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((FScriptDelegate)((AUIBaseActor)obj2).OnSequencePlayEvent).Unbind();
		}
		DelayClose();
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelayTimer();
		ClearRollingTimer();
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

	private void ClearRollingTimer()
	{
		if (RollingTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RollingTimer);
			RollingTimer = null;
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Level_Switch")
		{
			PlayLevelRolling();
		}
	}

	private void PlayLevelRolling()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		float elapsedTime = 0f;
		int startValue = FlagChallengeBattleModel.Instance.GetPreCalculatedLevel();
		int targetValue = FlagChallengeBattleModel.Instance.GetCalculatedLevel();
		RollingTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			elapsedTime += delta;
			if (elapsedTime >= 500f)
			{
				ClearRollingTimer();
				UUIArtText? levelText = LevelText;
				if (levelText != null)
				{
					levelText.SetText(targetValue.ToString());
				}
			}
			else
			{
				float num = MathF.Min(elapsedTime / 500f, 1f);
				num = 1f - MathF.Pow(1f - num, 3f);
				float x = MathUtils.Instance.Lerp((float)startValue, (float)targetValue, num);
				UUIArtText? levelText2 = LevelText;
				if (levelText2 != null)
				{
					levelText2.SetText(MathF.Round(x).ToString(CultureInfo.InvariantCulture));
				}
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
	}
}
