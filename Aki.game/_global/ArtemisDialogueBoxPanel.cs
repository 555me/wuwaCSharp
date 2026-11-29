using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisDialogueBoxPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ChatView = 0;

		public const int DiglogueItem = 1;

		public const int PnlReward = 2;

		public const int RewardTitle = 3;

		public const int RewardItemLayout = 4;

		public const int RewardItem = 5;

		public const int ChatScrollBar = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisDialogueBoxPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisDialogueBoxPanel artemisDialogueBoxPanel = _003C_003E4__this;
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
						goto IL_0103;
					}
					artemisDialogueBoxPanel.ChatParentItem = new ArtemisDialogueParentItem();
					AActor owner = ((UActorComponent)artemisDialogueBoxPanel.GetVerticalLayout(1)).GetOwner();
					val2 = artemisDialogueBoxPanel.ChatParentItem.CreateThenShowByActorAsync(owner);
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
				artemisDialogueBoxPanel.ChatParentItem.WaitCallback = artemisDialogueBoxPanel.DelayScrollToBotttom;
				val2 = ((UiPanelBase)artemisDialogueBoxPanel).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0103;
				IL_0103:
				val.GetResult();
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

	private ArtemisDialogueParentItem? ChatParentItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ItemLayout;

	private bool IsRewarded;

	private TimerHandle? ScrollTimer;

	private bool IsScrollToTop;

	public UUIScrollViewWithScrollbarComponent UiScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIScrollbarComponent))
		};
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

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(4), InitGridItem);
		UiScrollView = GetScrollViewWithScrollbar(0);
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollTimer != null && ScrollTimer.Valid())
		{
			ScrollTimer.Remove();
			ScrollTimer = null;
		}
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsRewarded
		};
	}

	public void SetShowRewardItems(bool isShow)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	public void SetRewardItems(List<TItem> rewardItems, bool isRewarded)
	{
		IsRewarded = isRewarded;
		ItemLayout?.SetActive(rewardItems == null || rewardItems.Count != 0);
		if (rewardItems != null && rewardItems.Count != 0)
		{
			ItemLayout?.RefreshByData(rewardItems);
		}
	}

	public void ShowDialogue(int[] ids, bool isLockStatus, bool isShowEffect)
	{
		ChatParentItem?.RefreshChatUiItem(ids, isLockStatus, isShowEffect);
	}

	public void ScrollToTop(bool isTop)
	{
		IsScrollToTop = isTop;
	}

	public void DelayScrollToBotttom()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		ScrollTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UUIItem val = ((!IsScrollToTop) ? ChatParentItem?.GetLastItem() : ChatParentItem?.GetFirstItem());
			if (val != null)
			{
				UUIScrollViewWithScrollbarComponent uiScrollView = UiScrollView;
				if (uiScrollView != null)
				{
					((UUIScrollViewComponent)uiScrollView).StopMovement();
				}
				UiScrollView.ScrollTo(val, false);
			}
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	public void PlayFixDoneSequence()
	{
		ChatParentItem?.LeftPlayFixDoneLevelSequence();
	}
}
