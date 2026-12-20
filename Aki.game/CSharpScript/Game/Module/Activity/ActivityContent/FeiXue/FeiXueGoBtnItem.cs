using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXueGoBtnItem : UiPanelBase
{
	private UUIInteractionGroup? GoBtnInteraction;

	private ActivityFeiXuePreheatData? ActivityData;

	private FeiXuePreheatTaskData? Data;

	private TimerHandle? RefreshTimer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickGoButton)) };
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		GoBtnInteraction = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
	}

	protected override void OnBeforeDestroy()
	{
		TryDisableRefreshTimer();
	}

	public void RefreshBtnView(FeiXuePreheatTaskData data, ActivityFeiXuePreheatData activityData)
	{
		Data = data;
		ActivityData = activityData;
		bool isLock = data.IsLock;
		((UUIItem)GetSprite(4)).SetUIActive(isLock);
		((UUIItem)GetSprite(3)).SetUIActive(!isLock);
		GoBtnInteraction.SetInteractable(!isLock);
		if (isLock)
		{
			RefreshRemainTimeText(0f);
			TryEnableRefreshTimer();
		}
		else
		{
			TryDisableRefreshTimer();
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.QuestName);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "FeiXueWarmup_1001", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			ActivityData.GetClaimableOrFinishedTaskNum(),
			ActivityData.GetTotalTaskNum()
		}));
		GetItem(5).SetUIActive(ActivityData.IsFirstDoingTaskIsUnClick());
	}

	private void TryEnableRefreshTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (RefreshTimer == null)
		{
			RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)RefreshRemainTimeText, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	private void TryDisableRefreshTimer()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	public void RefreshRemainTimeText(float delta)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(0.0, (double)(Data.UnlockTime / TimeUtil.Instance.InverseMillisecond) - TimeUtil.Instance.GetServerTime());
		if (num <= 0.0)
		{
			Log instance = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral("剩余时间显示失败，绯雪任务解锁时间戳小于当前时间戳，Id");
			FeiXuePreheat value = Data.Config.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value.Id);
			defaultInterpolatedStringHandler.AppendLiteral("，时间戳");
			defaultInterpolatedStringHandler.AppendFormatted(Data.UnlockTime);
			instance.Error((ELogModule)202, (ELogAuthor)44, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			TryDisableRefreshTimer();
		}
		else
		{
			string multiText = TextConfig.Instance.GetMultiText("FeiXueWarmup_1002");
			string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3(num).CountDownText;
			GetText(1).SetText(multiText + countDownText, true);
		}
	}

	private void OnClickGoButton()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && ActivityData.GetFirstDoingTaskIndex() != -1)
		{
			ActivityData.CancelFirstDoingTaskRedDot();
			EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityData.Id);
			object[] array = new object[2];
			FeiXuePreheat value = Data.Config.Value;
			array[0] = value.QuestId;
			array[1] = "0";
			SkipTaskManager.Run(ESkipName.SkipToQuest, array);
		}
	}
}
