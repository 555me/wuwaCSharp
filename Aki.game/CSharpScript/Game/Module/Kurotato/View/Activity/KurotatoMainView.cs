using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoMainView : UiViewBase
{
	private enum EComponents
	{
		Caption,
		TeachStageEntrance,
		InfiniteStageEntrance,
		InfiniteStageEntranceLock,
		LimitTimeRewardBtn,
		NormalRewardBtn,
		CollectBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainView kurotatoMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoMainView.CaptionItem = new PopupCaptionItem();
					kurotatoMainView.NormalRewardBtn = new KurotatoNormalRewardButton();
					kurotatoMainView.LimitTimeRewardBtn = new KurotatoLimitTimeRewardButton();
					kurotatoMainView.NormalRewardBtn.ClickCallback = kurotatoMainView.OnNormalRewardBtnClick;
					kurotatoMainView.LimitTimeRewardBtn.ClickCallback = kurotatoMainView.OnLimitTimeRewardBtnClick;
					kurotatoMainView.TeachStageEntrance = new KurotatoStageEntrance();
					kurotatoMainView.InfiniteStageEntrance = new KurotatoStageEntranceEndless();
					kurotatoMainView.InfiniteStageEntranceLock = new KurotatoStageEntranceEndlessLock();
					kurotatoMainView.CollectBtn = new KurotatoCollectBtn();
					kurotatoMainView.TeachStageEntrance.ClickCallback = kurotatoMainView.OnTeachStageEntranceClick;
					kurotatoMainView.InfiniteStageEntrance.ClickCallback = kurotatoMainView.OnInfiniteStageEntranceClick;
					kurotatoMainView.CollectBtn.ClickCallback = kurotatoMainView.OnCollectBtnClick;
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						kurotatoMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(0)).GetOwner()),
						kurotatoMainView.NormalRewardBtn.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(5)).GetOwner()),
						kurotatoMainView.LimitTimeRewardBtn.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(4)).GetOwner()),
						kurotatoMainView.TeachStageEntrance.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(1)).GetOwner()),
						kurotatoMainView.InfiniteStageEntrance.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(2)).GetOwner()),
						kurotatoMainView.InfiniteStageEntranceLock.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(3)).GetOwner()),
						kurotatoMainView.CollectBtn.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainView.GetItem(6)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				kurotatoMainView.ActivityBaseData = KurotatoActivityController.Instance.GetActivityData();
				kurotatoMainView.CaptionItem.SetCloseCallBack(kurotatoMainView.OnCloseClick);
				kurotatoMainView.NormalRewardBtn.SetLimitTimeTextShow(isShow: false);
				kurotatoMainView.TeachStageEntrance?.InitView(EKurotatoLevelMode.Teach);
				kurotatoMainView.InfiniteStageEntrance?.InitView(EKurotatoLevelMode.Endless);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PopupCaptionItem? CaptionItem;

	private KurotatoNormalRewardButton? NormalRewardBtn;

	private KurotatoLimitTimeRewardButton? LimitTimeRewardBtn;

	private KurotatoStageEntrance? TeachStageEntrance;

	private KurotatoStageEntranceEndless? InfiniteStageEntrance;

	private KurotatoStageEntranceEndlessLock? InfiniteStageEntranceLock;

	private KurotatoCollectBtn? CollectBtn;

	protected KurotatoActivityData? ActivityBaseData;

	private TimerHandle? TimerHandle;

	public KurotatoMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		RefreshMainView();
		NormalRewardBtn?.BindRedDot();
		LimitTimeRewardBtn?.BindRedDot();
		ClearTimer();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerTick, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeHide()
	{
		NormalRewardBtn?.UnBindRedDot();
		LimitTimeRewardBtn?.UnBindRedDot();
		ClearTimer();
	}

	private void ClearTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnTimerTick(float delta)
	{
		RefreshInfiniteStageEntrance();
		RefreshBottomTimeText();
	}

	private void RefreshInfiniteStageEntrance()
	{
		bool flag = ActivityBaseData.IsStageEntranceUnLock(EKurotatoLevelMode.Endless);
		GetItem(2).SetUIActive(flag);
		GetItem(3).SetUIActive(!flag);
		if (flag)
		{
			InfiniteStageEntrance?.RefreshView();
		}
		else
		{
			InfiniteStageEntranceLock?.RefreshView();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			RefreshMainView();
		}
	}

	public void RefreshMainView()
	{
		TeachStageEntrance?.RefreshView();
		CollectBtn?.RefreshView();
		if (ActivityBaseData != null)
		{
			var (curNum, totalNum) = ActivityBaseData.GetNormalRewardProgress();
			NormalRewardBtn?.SetProgressNumText(curNum, totalNum);
			var (curNum2, totalNum2) = ActivityBaseData.GetLimitedTimeRewardProgress();
			LimitTimeRewardBtn?.SetProgressNumText(curNum2, totalNum2);
			RefreshInfiniteStageEntrance();
		}
	}

	private void RefreshBottomTimeText()
	{
		bool uIActive = ActivityBaseData.CheckIfInLimitTime();
		GetItem(4).SetUIActive(uIActive);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndRewardTime, "{0}");
		LimitTimeRewardBtn.SetLimitTimeText(remainTimeText ?? "");
	}

	private void OnNormalRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoNormalRewardView);
	}

	private void OnLimitTimeRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoLimitedTimeRewardView);
	}

	private void OnTeachStageEntranceClick()
	{
		int latestUnfinishedLevelId = ActivityBaseData.GetLatestUnfinishedLevelId(1);
		KurotatoLevelSelectViewData param = new KurotatoLevelSelectViewData
		{
			LevelMode = EKurotatoLevelMode.Teach,
			LevelId = latestUnfinishedLevelId
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoLevelSelectView, param);
	}

	private void OnInfiniteStageEntranceClick()
	{
		KurotatoLevelSelectViewData param = new KurotatoLevelSelectViewData
		{
			LevelMode = EKurotatoLevelMode.Endless,
			LevelId = 0
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoLevelSelectView, param);
	}

	private void OnCollectBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoHandBookView);
	}

	private void OnCloseClick()
	{
		CloseMe();
	}
}
