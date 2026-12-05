using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SevenHillsMainView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int LayoutRewardBox = 1;

		public const int ItemRewardBox = 2;

		public const int TextCount = 3;

		public const int TextTotal = 4;

		public const int LayoutStage = 5;

		public const int ItemStage = 6;

		public const int ListAnimController = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SevenHillsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SevenHillsMainView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a8;
					}
					CS_0024_003C_003E8__locals22.ActivityBaseData = CS_0024_003C_003E8__locals22.OpenParam as ActivityLongShanData;
					CS_0024_003C_003E8__locals22.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals22.GetItem(0));
					CS_0024_003C_003E8__locals22.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals22.CloseMe();
					});
					CS_0024_003C_003E8__locals22.CaptionItem.SetTitle(CS_0024_003C_003E8__locals22.ActivityBaseData.GetTitle());
					CS_0024_003C_003E8__locals22.RefreshTitleIcon();
					CS_0024_003C_003E8__locals22.RewardBoxLayout = new GenericLayout<SevenHillsRewardBoxItem, LongShanScoreRewardData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals22.GetHorizontalLayout(1), CS_0024_003C_003E8__locals22.CreateRewardBoxItem);
					val2 = CS_0024_003C_003E8__locals22.RewardBoxLayout.RefreshByDataAsync(CS_0024_003C_003E8__locals22.ActivityBaseData.GetAllScoreRewardData());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals22.StageLayout = new GenericLayout<SevenHillsStageItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals22.GetHorizontalLayout(5), CS_0024_003C_003E8__locals22.CreateStageItem);
				if (CS_0024_003C_003E8__locals22.ActivityBaseData.StageIds != null)
				{
					val2 = CS_0024_003C_003E8__locals22.StageLayout.RefreshByDataAsync(CS_0024_003C_003E8__locals22.ActivityBaseData.StageIds);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01a8;
				}
				goto IL_01af;
				IL_01a8:
				val.GetResult();
				goto IL_01af;
				IL_01af:
				CS_0024_003C_003E8__locals22.RewardPopup = new CommonRewardPopup(CS_0024_003C_003E8__locals22.GetRootItem());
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

	protected ActivityLongShanData? ActivityBaseData;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<SevenHillsRewardBoxItem, LongShanScoreRewardData>? RewardBoxLayout;

	private GenericLayout<SevenHillsStageItem, int>? StageLayout;

	private CommonRewardPopup? RewardPopup;

	public SevenHillsMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIInturnAnimController));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void RefreshTitleIcon()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("SevenHillsIconPath");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			CaptionItem?.SetTitleIcon(stringConfig);
		}
	}

	protected override void OnBeforeShow()
	{
		int scoreItemCount = ActivityBaseData.GetScoreItemCount();
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(scoreItemCount.ToString(), true);
		}
		int scoreItemTotal = ActivityBaseData.ScoreItemTotal;
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText($"/{scoreItemTotal}", true);
		}
		RewardBoxLayout.RefreshByData(ActivityBaseData.GetAllScoreRewardData());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RewardPopupData>(EEventName.RefreshRewardPopUp, OnRefreshRewardPopUp);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRewardLayout);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshRewardPopUp, (Delegate)new Action<RewardPopupData>(OnRefreshRewardPopUp));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRewardLayout));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private SevenHillsRewardBoxItem CreateRewardBoxItem()
	{
		return new SevenHillsRewardBoxItem
		{
			ActivityData = ActivityBaseData
		};
	}

	private SevenHillsStageItem CreateStageItem()
	{
		return new SevenHillsStageItem
		{
			ActivityData = ActivityBaseData,
			OnClickStageItem = OnClickStageItem
		};
	}

	private void OnRefreshRewardPopUp(RewardPopupData data)
	{
		RewardPopup.Refresh(data);
	}

	private void OnRefreshRewardLayout(int activityId)
	{
		if (ActivityBaseData != null && ActivityBaseData.Id == activityId)
		{
			RewardBoxLayout.RefreshByData(ActivityBaseData.GetAllScoreRewardData());
		}
	}

	protected virtual void OnClickStageItem(int stageId)
	{
		UiManager.Instance.OpenView(EUiViewName.SevenHillsStageTaskView, new object[2] { ActivityBaseData, stageId });
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Start" || param == "showviewStart")
		{
			UUIInturnAnimController? uiInturnAnimController = GetUiInturnAnimController(7);
			if (uiInturnAnimController != null)
			{
				uiInturnAnimController.Play("", -1, false);
			}
		}
	}
}
