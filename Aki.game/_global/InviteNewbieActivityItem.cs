using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InviteNewbieActivityItem : UiPanelBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionalItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InviteNewbieActivityItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InviteNewbieActivityItem inviteNewbieActivityItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					inviteNewbieActivityItem.ActivityDataCache = inviteNewbieActivityItem.OpenParam as ActivityBaseData;
					UUIItem item = inviteNewbieActivityItem.GetItem(0);
					inviteNewbieActivityItem.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = inviteNewbieActivityItem.GetItem(1);
					inviteNewbieActivityItem.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = inviteNewbieActivityItem.GetItem(2);
					inviteNewbieActivityItem.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = inviteNewbieActivityItem.GetItem(3);
					inviteNewbieActivityItem.FunctionalComponent = new ActivityFunctionalTypeA(inviteNewbieActivityItem.ActivityDataCache);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						inviteNewbieActivityItem.TitleComponent.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null),
						inviteNewbieActivityItem.DescriptionComponent.CreateThenShowByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null),
						inviteNewbieActivityItem.RewardListComponent.CreateThenShowByActorAsync((item3 != null) ? ((UActorComponent)item3).GetOwner() : null),
						inviteNewbieActivityItem.FunctionalComponent.CreateThenShowByActorAsync((item4 != null) ? ((UActorComponent)item4).GetOwner() : null)
					});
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

	private ActivityBaseData? ActivityDataCache;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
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
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivityDataCache.LocalConfig.Value;
		TitleComponent.SetActivityBaseData(ActivityDataCache);
		TitleComponent.SetTitleByText(ActivityDataCache.GetTitle());
		TitleComponent.SetSubTitleVisible(!StringUtils.IsEmpty(value.DescTheme));
		if (!StringUtils.IsEmpty(value.DescTheme))
		{
			TitleComponent.SetSubTitleByTextId(value.DescTheme);
		}
		DescriptionComponent.SetContentVisible(!StringUtils.IsEmpty(value.Desc));
		if (!StringUtils.IsEmpty(value.Desc))
		{
			DescriptionComponent.SetContentByTextId(value.Desc);
		}
		List<TItem> previewReward = ActivityDataCache.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		RewardListComponent.SetTitleByTextId("Activity_104600001_Reward");
		FunctionalComponent.FunctionButton.SetFunction(OnClickEnter);
		FunctionalComponent.FunctionButton.SetLocalTextNew("Activity_104600001_GObutton");
	}

	private void OnClickEnter()
	{
		ActivityController.Instance.JumpAndLog(ActivityDataCache, () =>
		{
			InviteNewbieProtocolContext activityData = ActivityDataCache as InviteNewbieProtocolContext;
			ActivityInviteNewbieController.Instance.HandleOnEnterClick(activityData);
		});
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		FunctionalComponent.FunctionButton.BindRedDot(ERedDotName.InviteNewbie);
	}

	protected override void OnAfterHide()
	{
		base.OnAfterHide();
		FunctionalComponent.FunctionButton.UnBindGivenUid(0);
	}

	public void RefreshTimerTextByData(bool isShow, string timeText)
	{
		TitleComponent.SetTimeTextVisible(isShow);
		if (isShow)
		{
			TitleComponent.SetTimeTextByText(timeText);
		}
	}
}
