using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InviteNewbieSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int ActivityRootItem = 0;

		public const int RewardRootItem = 1;

		public const int CopyInviteCodeButton = 2;

		public const int InviteCodeText = 3;

		public const int ContentRootItem = 4;

		public const int CopyItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InviteNewbieSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InviteNewbieSubView inviteNewbieSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					inviteNewbieSubView.ActivityItem = new InviteNewbieActivityItem();
					inviteNewbieSubView.RewardItem = new InviteNewbieRewardItem();
					InviteNewbieProtocolContext inviteNewbieProtocolContext = inviteNewbieSubView.ActivityBaseData as InviteNewbieProtocolContext;
					inviteNewbieSubView.RewardItem.SetActivityData(inviteNewbieProtocolContext);
					inviteNewbieSubView.BgItem = new InviteNewbieBgItem();
					string resourceId = inviteNewbieProtocolContext?.BgPath ?? "";
					UniTask[] array = new UniTask[3];
					InviteNewbieActivityItem? activityItem = inviteNewbieSubView.ActivityItem;
					UUIItem? item = inviteNewbieSubView.GetItem(0);
					array[0] = activityItem.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null, inviteNewbieSubView.ActivityBaseData);
					InviteNewbieRewardItem? rewardItem = inviteNewbieSubView.RewardItem;
					UUIItem? item2 = inviteNewbieSubView.GetItem(1);
					array[1] = rewardItem.CreateThenShowByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
					array[2] = inviteNewbieSubView.BgItem.CreateThenShowByResourceIdAsync(resourceId, inviteNewbieSubView.GetItem(4));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				inviteNewbieSubView.RewardItem.SetUiActive(visibility: false);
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

	private InviteNewbieActivityItem? ActivityItem;

	private InviteNewbieRewardItem? RewardItem;

	private InviteNewbieBgItem? BgItem;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCopyInviteCodeButton));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.InviteNewbieInviteCodeChanged, HandleInviteNewbieInviteCodeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InviteNewbieInviteCodeChanged, (Delegate)new Action<string>(HandleInviteNewbieInviteCodeChanged));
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

	private void OnClickCopyInviteCodeButton()
	{
		ActivityInviteNewbieController.Instance.HandleOnCopyInviteCodeClick();
	}

	protected override void OnRefreshView()
	{
		InviteNewbieModel instance = InviteNewbieModel.Instance;
		RefreshTimeText();
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(instance.InviteCode, true);
		}
		RefreshCopyItemState();
	}

	protected override void OnTimer(float delta)
	{
		RefreshTimeText();
	}

	private void RefreshTimeText()
	{
		var (isShow, timeText, _) = GetTimeVisibleAndRemainTime();
		ActivityItem?.RefreshTimerTextByData(isShow, timeText);
	}

	private void RefreshCopyItemState()
	{
		string inviteCode = InviteNewbieModel.Instance.InviteCode;
		UUIItem item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!StringUtils.IsEmpty(inviteCode));
		}
	}

	private void HandleInviteNewbieInviteCodeChanged(string newCode)
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(newCode ?? "", true);
		}
	}
}
