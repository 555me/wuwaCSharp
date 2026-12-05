using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewCheckInReward : ActivitySubViewBase
{
	private enum EComponents
	{
		PnlTime,
		TxtTime,
		BtnWelfare37Card1,
		BtnWelfare37Card2,
		TxtTitle,
		TxtTip,
		TextActivityIcon,
		TexBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowSelfAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewCheckInReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewCheckInReward activitySubViewCheckInReward = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activitySubViewCheckInReward.RefreshRewardLayout();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowSelfAsync_003Ed__12>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewCheckInReward _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewCheckInReward activitySubViewCheckInReward = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					activitySubViewCheckInReward.CheckInRewardCards = new CheckInRewardCard[activitySubViewCheckInReward.CardComponentIds.Length];
					List<UniTask> list = new List<UniTask>(activitySubViewCheckInReward.CardComponentIds.Length);
					for (int i = 0; i < activitySubViewCheckInReward.CardComponentIds.Length; i++)
					{
						UUIButtonComponent? button = activitySubViewCheckInReward.GetButton(activitySubViewCheckInReward.CardComponentIds[i]);
						AActor val = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
						if (val == null)
						{
							Log.Instance.Error((ELogModule)199, (ELogAuthor)113, "[ActivitySubViewCheckInReward] 卡片组件缺失", new ReadOnlySpan<(string, object)>(("ComponentId", (object)activitySubViewCheckInReward.CardComponentIds[i])));
							continue;
						}
						CheckInRewardCard checkInRewardCard = new CheckInRewardCard();
						activitySubViewCheckInReward.CheckInRewardCards[i] = checkInRewardCard;
						CheckInRewardCard obj = activitySubViewCheckInReward.CheckInRewardCards[i];
						obj.OnClickAction = (Action)Delegate.Combine(obj.OnClickAction, new Action(activitySubViewCheckInReward.OnClickedButton));
						list.Add(checkInRewardCard.CreateThenShowByActorAsync(val));
					}
					string resourceId = ((PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Sex).Value == 0) ? "T_Welfare37A" : "T_Welfare37B");
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					list.Add(activitySubViewCheckInReward.SetTextureAsync(resourcePath, activitySubViewCheckInReward.GetTexture(7)));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRewardLayout_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewCheckInReward _003C_003E4__this;

		private void MoveNext()
		{
			ActivitySubViewCheckInReward activitySubViewCheckInReward = _003C_003E4__this;
			try
			{
				for (int i = 0; i < activitySubViewCheckInReward.CardComponentIds.Length; i++)
				{
					activitySubViewCheckInReward.CheckInRewardCards[i].SetItemTexturePath(i);
					activitySubViewCheckInReward.CheckInRewardCards[i].Refresh(activitySubViewCheckInReward.ActivityTimePointRewardData.GetRewardDataList()[i]);
				}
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

	private readonly int[] CardComponentIds = new int[2] { 2, 3 };

	protected ActivityTimePointRewardData? ActivityTimePointRewardData;

	private CheckInRewardCard[]? CheckInRewardCards;

	private UiPanelBase? BgItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityTimePointRewardData = ActivityBaseData as ActivityTimePointRewardData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetStaticText();
		RefreshTimerText();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowSelfAsync_003Ed__12))]
	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowSelfAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowSelfAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRewardLayout_003Ed__13))]
	private UniTask RefreshRewardLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRewardLayout_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRewardLayout_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData.Id == id)
		{
			RefreshRewardLayout();
		}
	}

	private void SetStaticText()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivityConfig.Instance.GetActivityConfig(102000009).Value;
		string title = value.Title;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), title);
		value = ActivityConfig.Instance.GetActivityConfig(102000009).Value;
		string desc = value.Desc;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), desc);
	}

	private void RefreshTimerText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UActorComponent)GetText(1)).SetActive(flag, false);
		if (flag)
		{
			GetText(1).SetText(text, true);
		}
	}

	private void OnClickedButton()
	{
		List<int> list = new List<int>();
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		for (int i = 0; i < CardComponentIds.Length; i++)
		{
			if (rewardDataList[i].RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				list.Add(rewardDataList[i].Id);
			}
		}
		if (list.Count != 0)
		{
			ActivityTimePointRewardController.Instance.GetBatchRewardById(102000009, list);
		}
	}
}
