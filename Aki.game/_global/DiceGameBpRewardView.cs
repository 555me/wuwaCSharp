using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameBpRewardView : UiTabViewBase
{
	private class EComponents
	{
		public const int PreviewTexture = 0;

		public const int PreviousPreviewButton = 1;

		public const int NextPreviewButton = 2;

		public const int PreviewButton = 3;

		public const int PreviewNavigation = 4;

		public const int PreviewDotsLayout = 5;

		public const int PreviewDotTemplate = 6;

		public const int LevelText = 7;

		public const int ExperienceText = 8;

		public const int ExperienceBar = 9;

		public const int RewardScroll = 10;

		public const int NormalRewardTemplate = 11;

		public const int LimitedRewardLabel = 12;

		public const int StageReward = 13;

		public const int LimitedTimeText = 14;

		public const int ClaimButton = 15;

		public const int GrandRewardTemplate = 16;

		public const int PreviewNameText = 17;

		public const int ClaimButtonContainer = 18;

		public const int RewardTemplateContainer = 19;

		public const int LimitedTimeRoot = 20;
	}

	private readonly record struct PreviewEntry(TItem Item, string PicPath);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass64_0
	{
		public LevelSequencePlayer sequencePlayer;

		public string outSequence;

		public DiceGameBpRewardView _003C_003E4__this;

		public string inSequence;

		internal UniTask _003CSwitchPreviewAsync_003Eb__0()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			return sequencePlayer.PlaySequenceAsync(outSequence, new CustomPromise<bool>());
		}

		internal void _003CSwitchPreviewAsync_003Eb__1()
		{
			_003C_003E4__this.FinishPreviewSwitchOnCancel(outSequence, inSequence);
		}

		internal UniTask _003CSwitchPreviewAsync_003Eb__2()
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			return sequencePlayer.PlaySequenceAsync(inSequence, new CustomPromise<bool>());
		}

		internal void _003CSwitchPreviewAsync_003Eb__3()
		{
			_003C_003E4__this.FinishPreviewSwitchOnCancel(inSequence, inSequence);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimAsync_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView diceGameBpRewardView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0035;
				}
				if (!diceGameBpRewardView.Pending && diceGameBpRewardView.ActivityId > 0)
				{
					diceGameBpRewardView.Pending = true;
					diceGameBpRewardView.RefreshOnDataChanged();
					goto IL_0035;
				}
				goto end_IL_000e;
				IL_0035:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = ActivityController.Instance.ClaimBpRewardsAsync(diceGameBpRewardView.ActivityId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClaimAsync_003Ed__80>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						diceGameBpRewardView.Pending = false;
						if (!diceGameBpRewardView.IsDestroyOrDestroying)
						{
							diceGameBpRewardView.RefreshOnDataChanged();
						}
					}
				}
				end_IL_000e:;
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
	private struct _003COnBeforeHideAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView diceGameBpRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				diceGameBpRewardView.StopPreviewAndTimers();
				if (diceGameBpRewardView.HideForTabSwitch && diceGameBpRewardView.UiViewSequence != null)
				{
					diceGameBpRewardView.HideForTabSwitch = false;
					UniTask val2 = diceGameBpRewardView.UiViewSequence.PlaySequenceAsync("HideView", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0223;
				}
				UUIItem item = CS_0024_003C_003E8__locals21.GetItem(19);
				UniTask val2;
				if (item != null)
				{
					UUISprite? sprite = CS_0024_003C_003E8__locals21.GetSprite(9);
					CS_0024_003C_003E8__locals21.ExperienceBarMaxWidth = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
					CS_0024_003C_003E8__locals21.PreviewSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals21.GetRootItem());
					CS_0024_003C_003E8__locals21.RewardScroll = new DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>(CS_0024_003C_003E8__locals21.GetUIDynScrollViewComponent(10), item, new DiceGameBpRewardSizeItem(), CreateRewardItem);
					UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals21.GetHorizontalLayout(5);
					Func<PageDot<int>> gridProxyCreateFunction = () => new PageDot<int>();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(6)).GetOwner();
					CS_0024_003C_003E8__locals21.PreviewPageDots = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals21.StageReward = new DiceGameBpRewardTemplateItem(isLarge: false);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals21.RewardScroll.Init(),
						CS_0024_003C_003E8__locals21.StageReward.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(13)).GetOwner(), null, usePool: true)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_01a1;
				}
				Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGameBpRewardView] 奖励列表模板容器未注册", new ReadOnlySpan<(string, object)>(("Index", (object)19)));
				goto end_IL_000e;
				IL_01a1:
				val.GetResult();
				CS_0024_003C_003E8__locals21.ClaimButton = new ButtonItem();
				val2 = CS_0024_003C_003E8__locals21.ClaimButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(15)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_0223;
				IL_0223:
				val.GetResult();
				CS_0024_003C_003E8__locals21.ClaimButton.SetLocalTextNew("PrefabTextItem_1923083699_Text");
				CS_0024_003C_003E8__locals21.ClaimButton.SetRedDotVisible(bVisible: false);
				CS_0024_003C_003E8__locals21.ClaimButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals21.ClaimAsync());
				});
				end_IL_000e:;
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
	private struct _003CPlayCloseAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView diceGameBpRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				diceGameBpRewardView.StopPreviewAndTimers();
				if (diceGameBpRewardView.UiViewSequence != null)
				{
					UniTask val2 = diceGameBpRewardView.UiViewSequence.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CRefreshVisibleRewardItemsAfterInitAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView diceGameBpRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (diceGameBpRewardView.RewardScroll != null)
				{
					DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData> rewardScroll = diceGameBpRewardView.RewardScroll;
					UiAsyncTask task = new UiAsyncTask("DiceGameBpRewardView.RefreshVisibleRewards", () =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						return rewardScroll.WaitForInit();
					});
					UniTask val2 = diceGameBpRewardView.RunAsyncTask(task);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVisibleRewardItemsAfterInitAsync_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
				diceGameBpRewardView.UpdateVisibleRewardItems();
				end_IL_000e:;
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
	private struct _003CSwitchPreviewAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		public int direction;

		private _003C_003Ec__DisplayClass64_0 _003C_003E8__1;

		public int nextIndex;

		private UiAsyncTask _003CoutTask_003E5__2;

		private UiAsyncTask _003CinTask_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView diceGameBpRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02af;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass64_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.sequencePlayer = diceGameBpRewardView.PreviewSequencePlayer;
				UniTask val2;
				if (_003C_003E8__1.sequencePlayer != null && !diceGameBpRewardView.IsPreviewSwitching && !diceGameBpRewardView.IsDestroyOrDestroying && diceGameBpRewardView.IsShowOrShowing)
				{
					diceGameBpRewardView.DeferPreviewRefresh = true;
					diceGameBpRewardView.ClearPreviewTimer();
					_003C_003E8__1.outSequence = ((direction < 0) ? "SwitchLeftA" : "SwitchRightA");
					_003C_003E8__1.inSequence = ((direction < 0) ? "SwitchLeftB" : "SwitchRightB");
					_003CoutTask_003E5__2 = new UiAsyncTask("DiceGameBpRewardView.PreviewSwitchOut", () =>
					{
						//IL_001d: Unknown result type (might be due to invalid IL or missing references)
						return _003C_003E8__1.sequencePlayer.PlaySequenceAsync(_003C_003E8__1.outSequence, new CustomPromise<bool>());
					}, () =>
					{
						_003C_003E8__1._003C_003E4__this.FinishPreviewSwitchOnCancel(_003C_003E8__1.outSequence, _003C_003E8__1.inSequence);
					});
					diceGameBpRewardView.PreviewSwitchTask = _003CoutTask_003E5__2;
					val2 = diceGameBpRewardView.RunAsyncTask(_003CoutTask_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchPreviewAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_015a;
				}
				goto end_IL_000e;
				IL_015a:
				val.GetResult();
				if (_003CoutTask_003E5__2.Status == EUiAsyncTaskStatus.Completed && !diceGameBpRewardView.IsDestroyOrDestroying && diceGameBpRewardView.IsShowOrShowing)
				{
					diceGameBpRewardView.PreviewIndex = nextIndex;
					diceGameBpRewardView.DeferPreviewRefresh = false;
					if (diceGameBpRewardView.PreviewRefreshPending)
					{
						diceGameBpRewardView.PreviewRefreshPending = false;
						diceGameBpRewardView.RefreshOnDataChanged();
					}
					else
					{
						diceGameBpRewardView.RefreshPreviewContent();
					}
					_003CinTask_003E5__3 = new UiAsyncTask("DiceGameBpRewardView.PreviewSwitchIn", () =>
					{
						//IL_001d: Unknown result type (might be due to invalid IL or missing references)
						return _003C_003E8__1.sequencePlayer.PlaySequenceAsync(_003C_003E8__1.inSequence, new CustomPromise<bool>());
					}, () =>
					{
						_003C_003E8__1._003C_003E4__this.FinishPreviewSwitchOnCancel(_003C_003E8__1.inSequence, _003C_003E8__1.inSequence);
					});
					diceGameBpRewardView.PreviewSwitchTask = _003CinTask_003E5__3;
					val2 = diceGameBpRewardView.RunAsyncTask(_003CinTask_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchPreviewAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_02af;
				}
				if (diceGameBpRewardView.PreviewSwitchTask == _003CoutTask_003E5__2)
				{
					diceGameBpRewardView.PreviewSwitchTask = null;
					diceGameBpRewardView.DeferPreviewRefresh = false;
					diceGameBpRewardView.PreviewRefreshPending = false;
					if (_003CoutTask_003E5__2.Status != EUiAsyncTaskStatus.Canceled && !diceGameBpRewardView.IsDestroyOrDestroying)
					{
						_003C_003E8__1.sequencePlayer.PlayLevelSequenceByName(_003C_003E8__1.inSequence, blockClick: false, null, bJumpToLastFrame: true);
					}
				}
				goto end_IL_000e;
				IL_02af:
				val.GetResult();
				if (diceGameBpRewardView.PreviewSwitchTask == _003CinTask_003E5__3)
				{
					diceGameBpRewardView.PreviewSwitchTask = null;
					if (_003CinTask_003E5__3.Status == EUiAsyncTaskStatus.Completed && !diceGameBpRewardView.IsDestroyOrDestroying && diceGameBpRewardView.IsShowOrShowing)
					{
						diceGameBpRewardView.StartPreviewTimer();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CoutTask_003E5__2 = null;
				_003CinTask_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CoutTask_003E5__2 = null;
			_003CinTask_003E5__3 = null;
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

	private const int PreviousPreviewOffset = -1;

	private const int NextPreviewOffset = 1;

	private const string SwitchLeftOutSequence = "SwitchLeftA";

	private const string SwitchLeftInSequence = "SwitchLeftB";

	private const string SwitchRightOutSequence = "SwitchRightA";

	private const string SwitchRightInSequence = "SwitchRightB";

	private const string ExperienceTextId = "PrefabTextItem_844414934_Text";

	private const string ClaimAllTextId = "PrefabTextItem_1923083699_Text";

	private const string LimitedRemainTimeTextId = "ActivityDiceRemainingTime";

	private const string RemainTimeRawFormat = "{0}";

	private const string RefreshVisibleRewardsTaskName = "DiceGameBpRewardView.RefreshVisibleRewards";

	private const string PreviewSwitchOutTaskName = "DiceGameBpRewardView.PreviewSwitchOut";

	private const string PreviewSwitchInTaskName = "DiceGameBpRewardView.PreviewSwitchIn";

	private ButtonItem? ClaimButton;

	private float ExperienceBarMaxWidth;

	private readonly List<DiceGameBpRewardData> RewardData = new List<DiceGameBpRewardData>();

	private int LastVisibleRewardIndex = -1;

	private int LoadedRewardCount;

	private DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>? RewardScroll;

	private DiceGameBpRewardTemplateItem? StageReward;

	private GenericLayout<PageDot<int>, int>? PreviewPageDots;

	private readonly List<PreviewEntry> PreviewItems = new List<PreviewEntry>();

	private string CurrentPreviewTexturePath = string.Empty;

	private LevelSequencePlayer? PreviewSequencePlayer;

	private UiAsyncTask? PreviewSwitchTask;

	private bool? LastShowLimitedRewards;

	private TimerHandle? PreviewTimer;

	private TimerHandle? LimitTimeTimer;

	private int ActivityId;

	private int PreviewIndex;

	private bool DeferPreviewRefresh;

	private bool PreviewRefreshPending;

	private bool HasShown;

	private bool HideForTabSwitch;

	private bool Pending;

	private bool IsPreviewSwitching => PreviewSwitchTask != null;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIArtText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, (Action)(() =>
		{
			SelectPreview(-1);
		}));
		num++;
		span2[num] = (2, (Action)(() =>
		{
			SelectPreview(1);
		}));
		num++;
		span2[num] = (3, new Action(OpenPreview));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__40))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		RewardScroll?.BindLateUpdate(RefreshStageReward);
		ActivityId = ((ExtraParams is int num) ? num : 0);
		RefreshOnShow(ActivityId);
		string sequenceName = (HasShown ? "ShowView" : "Start");
		HasShown = true;
		UiViewSequence?.PlaySequence(sequenceName);
	}

	protected override void AddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void RemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	internal void PrepareHideForTabSwitch()
	{
		HideForTabSwitch = true;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__45))]
	internal UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__46))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		RewardScroll?.UnBindLateUpdate();
		ClearTimers();
	}

	protected override void OnBeforeDestroy()
	{
		StopPreviewAndTimers();
		PreviewSequencePlayer?.Clear();
		PreviewSequencePlayer = null;
		RewardScroll?.UnBindLateUpdate();
		RewardScroll?.ClearChildren();
		RewardScroll = null;
		RewardData.Clear();
		PreviewPageDots?.ClearChildren();
		PreviewPageDots = null;
		PreviewItems.Clear();
		CurrentPreviewTexturePath = string.Empty;
		LastShowLimitedRewards = null;
		StageReward = null;
		ClaimButton = null;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId && IsShowOrShowing)
		{
			RefreshOnDataChanged();
		}
	}

	private void RefreshOnShow(int activityId)
	{
		Refresh(activityId, resetScroll: true);
	}

	private void RefreshOnDataChanged()
	{
		Refresh(ActivityId, resetScroll: false);
	}

	private void Refresh(int activityId, bool resetScroll)
	{
		ActivityId = activityId;
		if (!resetScroll && DeferPreviewRefresh)
		{
			PreviewRefreshPending = true;
			return;
		}
		ActivityBpSnapshot activityBpSnapshot = ActivityModel.Instance.GetBpData(activityId)?.Bp;
		ActivityBpRewardConfig activity = ActivityBpConfig.Instance.GetActivity(activityId);
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(activityId);
		bool flag = activityData?.CheckIfInLimitTime() ?? false;
		RewardData.Clear();
		int num = activityBpSnapshot?.BpLevel ?? 0;
		if (activity != null)
		{
			foreach (ActivityBpLevelConfig bpLevel in activity.BpLevels)
			{
				RewardData.Add(new DiceGameBpRewardData(bpLevel, num, flag, activityId));
			}
		}
		if (resetScroll || LoadedRewardCount != RewardData.Count)
		{
			RebuildRewardScrollAndFocus(activityId, activityBpSnapshot, num, flag);
		}
		else
		{
			RefreshVisibleRewardItems();
		}
		LastVisibleRewardIndex = -1;
		RefreshStageReward(0f);
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			artText.SetText(num.ToString());
		}
		long num2 = activityBpSnapshot?.BpExp ?? 0;
		long num3 = activityBpSnapshot?.NextNeedExp ?? 0;
		if (activityBpSnapshot != null && num3 <= 0 && activity != null)
		{
			foreach (ActivityBpLevelConfig bpLevel2 in activity.BpLevels)
			{
				if (bpLevel2.Level == num - 1)
				{
					num2 = (num3 = bpLevel2.NeedExp);
					break;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "PrefabTextItem_844414934_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num3 }));
		float num4 = ((num3 <= 0) ? 0f : Math.Clamp((float)num2 / (float)num3, 0f, 1f));
		UUISprite sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(ExperienceBarMaxWidth * num4);
			((UUIItem)sprite).SetUIActive(num4 > 0f);
		}
		bool flag2 = flag && RewardData.Exists((DiceGameBpRewardData reward) => reward.Config.LimitDropId > 0);
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		RefreshLimitTime(activityData, flag2);
		RefreshPreview(activity, flag);
		bool flag3 = ActivityId > 0 && activityBpSnapshot != null && ActivityModel.Instance.HasClaimableBpReward(ActivityId);
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		ClaimButton?.SetUiActive(flag3);
		ClaimButton?.SetEnableClick(flag3 && !Pending && !ActivityController.Instance.IsBpRewardPending());
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null && rootItem.IsUIActiveSelf())
		{
			StartTimers();
		}
	}

	private static DiceGameBpRewardDynamicItem CreateRewardItem(DiceGameBpRewardData data, UUIItem uiItem, int index)
	{
		return new DiceGameBpRewardDynamicItem();
	}

	private void RebuildRewardScrollAndFocus(int activityId, ActivityBpSnapshot? bp, int currentLevel, bool showLimitedRewards)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CancelAllAsyncTask();
		RewardScroll?.RefreshByData(RewardData, keepContentPosition: false, skipGridAnim: true);
		LoadedRewardCount = RewardData.Count;
		if (bp == null)
		{
			return;
		}
		int defaultFocusRewardIndex = GetDefaultFocusRewardIndex(activityId, currentLevel, showLimitedRewards);
		if (defaultFocusRewardIndex >= 0)
		{
			DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>? rewardScroll = RewardScroll;
			if (rewardScroll != null)
			{
				UniTaskExtensions.Forget(rewardScroll.ScrollToItemIndex(defaultFocusRewardIndex, playGridAnim: false));
			}
		}
	}

	private void RefreshVisibleRewardItems()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (RewardScroll != null && RewardData.Count != 0 && RewardScroll.GetDisplayGridNum() > 0)
		{
			UpdateVisibleRewardItems();
			if (!RewardScroll.CheckIfAllRefreshFinished())
			{
				UniTaskExtensions.Forget(RefreshVisibleRewardItemsAfterInitAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshVisibleRewardItemsAfterInitAsync_003Ed__56))]
	private UniTask RefreshVisibleRewardItemsAfterInitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshVisibleRewardItemsAfterInitAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshVisibleRewardItemsAfterInitAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateVisibleRewardItems()
	{
		if (RewardScroll != null && RewardData.Count != 0 && RewardScroll.GetDisplayGridNum() > 0)
		{
			int num = Math.Clamp(RewardScroll.GetDisplayGridStartIndex(), 0, RewardData.Count - 1);
			int num2 = Math.Clamp(RewardScroll.GetDisplayGridEndIndex(), 0, RewardData.Count - 1);
			for (int i = num; i <= num2; i++)
			{
				RewardScroll.GetScrollItemFromIndex(i)?.Update(RewardData[i], i);
			}
		}
	}

	private int GetDefaultFocusRewardIndex(int activityId, int currentLevel, bool showLimitedRewards)
	{
		int num = RewardData.FindIndex((DiceGameBpRewardData reward) => ActivityModel.Instance.IsBpLevelClaimable(activityId, reward.Config, currentLevel, showLimitedRewards));
		if (num >= 0)
		{
			return num;
		}
		return RewardData.FindLastIndex((DiceGameBpRewardData reward) => reward.Config.Level <= currentLevel);
	}

	private void RefreshStageReward(float _)
	{
		if (RewardScroll == null || StageReward == null || IsDestroyOrDestroying)
		{
			return;
		}
		if (RewardData.Count == 0)
		{
			StageReward.SetUiActive(visibility: false);
		}
		else
		{
			if (RewardScroll.GetDisplayGridNum() == 0)
			{
				return;
			}
			int num = Math.Clamp(RewardScroll.GetDisplayGridEndIndex(), 0, RewardData.Count - 1);
			if (LastVisibleRewardIndex == num)
			{
				return;
			}
			LastVisibleRewardIndex = num;
			DiceGameBpRewardData? diceGameBpRewardData = null;
			int level = RewardData[num].Config.Level;
			foreach (DiceGameBpRewardData rewardDatum in RewardData)
			{
				if (rewardDatum.Config.IsGrand)
				{
					diceGameBpRewardData = rewardDatum;
					if (rewardDatum.Config.Level >= level)
					{
						break;
					}
				}
			}
			StageReward.SetUiActive(diceGameBpRewardData.HasValue);
			if (diceGameBpRewardData.HasValue)
			{
				StageReward.Refresh(diceGameBpRewardData.Value);
			}
		}
	}

	private static long GetLimitedRewardEndTime(DiceGameActivityData? activityData)
	{
		return activityData?.EndLimitTime ?? 0;
	}

	private void RefreshPreview(ActivityBpRewardConfig? rewardConfig, bool showLimitedRewards)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		bool num = LastShowLimitedRewards.HasValue && LastShowLimitedRewards.Value != showLimitedRewards;
		LastShowLimitedRewards = showLimitedRewards;
		PreviewItems.Clear();
		if (rewardConfig != null)
		{
			if (showLimitedRewards)
			{
				AppendPreviewEntries(rewardConfig.PreviewLimitRewardIds, rewardConfig.LimitPreviewPicList);
			}
			AppendPreviewEntries(rewardConfig.PreviewRewardIds, rewardConfig.PreviewPicList);
		}
		if (num || PreviewIndex >= PreviewItems.Count)
		{
			PreviewIndex = 0;
		}
		List<int> list = new List<int>(PreviewItems.Count);
		for (int i = 0; i < PreviewItems.Count; i++)
		{
			list.Add(i);
		}
		PreviewPageDots?.RefreshByData(list, UpdatePreviewPageDots);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(PreviewItems.Count > 1);
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(PreviewItems.Count > 0);
			}
		}
		RefreshPreviewContent();
	}

	private void AppendPreviewEntries(IReadOnlyList<int> dropIds, IReadOnlyList<string> picList)
	{
		for (int i = 0; i < dropIds.Count; i++)
		{
			string picPath = ((i < picList.Count) ? picList[i] : string.Empty);
			foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(dropIds[i]))
			{
				PreviewItems.Add(new PreviewEntry(dropPackagePreviewItem, picPath));
			}
		}
	}

	private void SelectPreview(int offset)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewItems.Count > 1 && !IsPreviewSwitching && !IsDestroyOrDestroying && IsShowOrShowing)
		{
			int nextIndex = (PreviewIndex + offset + PreviewItems.Count) % PreviewItems.Count;
			UniTaskExtensions.Forget(SwitchPreviewAsync(nextIndex, offset));
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchPreviewAsync_003Ed__64))]
	private UniTask SwitchPreviewAsync(int nextIndex, int direction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchPreviewAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nextIndex = nextIndex;
		obj.direction = direction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchPreviewAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPreviewSwitch()
	{
		UiAsyncTask? previewSwitchTask = PreviewSwitchTask;
		PreviewSwitchTask = null;
		DeferPreviewRefresh = false;
		PreviewRefreshPending = false;
		previewSwitchTask?.Cancel();
	}

	private void FinishPreviewSwitchOnCancel(string activeSequence, string inSequence)
	{
		PreviewSequencePlayer?.StopSequenceByKey(activeSequence);
		PreviewSequencePlayer?.PlayLevelSequenceByName(inSequence, blockClick: false, null, bJumpToLastFrame: true);
	}

	private void StopPreviewAndTimers()
	{
		CancelPreviewSwitch();
		ClearTimers();
	}

	private void RefreshPreviewContent()
	{
		RefreshPreviewButtons();
		UUITexture texture = GetTexture(0);
		if (PreviewItems.Count == 0)
		{
			CurrentPreviewTexturePath = string.Empty;
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			UUIText? text = GetText(17);
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
			UpdatePreviewPageDots();
			return;
		}
		PreviewEntry previewEntry = PreviewItems[PreviewIndex];
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(previewEntry.Item.ItemData.ItemId);
		if (string.IsNullOrEmpty(previewEntry.PicPath))
		{
			CurrentPreviewTexturePath = string.Empty;
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
			if (!string.Equals(CurrentPreviewTexturePath, previewEntry.PicPath, StringComparison.Ordinal))
			{
				CurrentPreviewTexturePath = previewEntry.PicPath;
				SetTextureShowUntilLoaded(previewEntry.PicPath, texture);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(17), itemConfigData?.Name);
		UpdatePreviewPageDots();
	}

	private void RefreshPreviewButtons()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = PreviewItems.Count > 1;
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
	}

	private void UpdatePreviewPageDots()
	{
		for (int i = 0; i < PreviewItems.Count; i++)
		{
			PreviewPageDots?.GetLayoutItemByIndex(i)?.UpdateShow(i == PreviewIndex);
		}
	}

	private void OpenPreview()
	{
		if (PreviewItems.Count != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(PreviewItems[PreviewIndex].Item.ItemData.ItemId);
		}
	}

	private void RefreshLimitTime(DiceGameActivityData? activityData, bool hasLimitedRewards)
	{
		long limitedRewardEndTime = GetLimitedRewardEndTime(activityData);
		bool flag = activityData != null && activityData.CheckIfInLimitTime() && limitedRewardEndTime > 0;
		if (!flag)
		{
			ClearLimitTimeTimer();
		}
		bool flag2 = hasLimitedRewards & flag;
		UUIText text = GetText(14);
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag2);
		}
		if (!flag2)
		{
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
		}
		else
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(limitedRewardEndTime, "{0}");
			LguiUtil.Instance.SetLocalTextNew(text, "ActivityDiceRemainingTime", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeText));
		}
	}

	private void StartTimers()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		StartPreviewTimer();
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		long limitedRewardEndTime = GetLimitedRewardEndTime(activityData);
		if (LimitTimeTimer == null && activityData != null && activityData.CheckIfInLimitTime() && limitedRewardEndTime > 0)
		{
			LimitTimeTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLimitTimeTick, 1000f, 1f, (Stat)null, (string)null, false);
		}
	}

	private void StartPreviewTimer()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		ClearPreviewTimer();
		if (PreviewItems.Count > 1 && !IsPreviewSwitching)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null && rootItem.IsUIActiveSelf())
			{
				PreviewTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnPreviewTick, 5000f, 1f, (Stat)null, (string)null, false);
			}
		}
	}

	private void OnPreviewTick(float _)
	{
		if (!IsDestroyOrDestroying)
		{
			SelectPreview(1);
		}
	}

	private void OnLimitTimeTick(float _)
	{
		if (!IsDestroyOrDestroying)
		{
			DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
			long limitedRewardEndTime = GetLimitedRewardEndTime(activityData);
			if (activityData == null || limitedRewardEndTime <= 0)
			{
				ClearLimitTimeTimer();
			}
			else if (!activityData.CheckIfInLimitTime())
			{
				ClearLimitTimeTimer();
				RefreshOnDataChanged();
			}
			else
			{
				UUIItem? item = GetItem(12);
				RefreshLimitTime(activityData, item != null && item.IsUIActiveSelf());
			}
		}
	}

	private void ClearTimers()
	{
		ClearPreviewTimer();
		ClearLimitTimeTimer();
	}

	private void ClearPreviewTimer()
	{
		if (PreviewTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(PreviewTimer);
			PreviewTimer = null;
		}
	}

	private void ClearLimitTimeTimer()
	{
		if (LimitTimeTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(LimitTimeTimer);
			LimitTimeTimer = null;
		}
	}

	[AsyncStateMachine(typeof(_003CClaimAsync_003Ed__80))]
	private UniTask ClaimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimAsync_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimAsync_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
