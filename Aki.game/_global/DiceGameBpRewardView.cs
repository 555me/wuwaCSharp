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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimAsync_003Ed__64 : IAsyncStateMachine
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
					diceGameBpRewardView.RefreshCurrent();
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClaimAsync_003Ed__64>(ref val, ref this);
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
							diceGameBpRewardView.RefreshCurrent();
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
	private struct _003COnBeforeHideAsync_003Ed__38 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__38>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBpRewardView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0190;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0212;
				}
				UUIItem item = CS_0024_003C_003E8__locals19.GetItem(19);
				UniTask val2;
				if (item != null)
				{
					UUISprite? sprite = CS_0024_003C_003E8__locals19.GetSprite(9);
					CS_0024_003C_003E8__locals19.ExperienceBarMaxWidth = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
					CS_0024_003C_003E8__locals19.RewardScroll = new DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>(CS_0024_003C_003E8__locals19.GetUIDynScrollViewComponent(10), item, new DiceGameBpRewardSizeItem(), CreateRewardItem);
					UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals19.GetHorizontalLayout(5);
					Func<PageDot<int>> gridProxyCreateFunction = () => new PageDot<int>();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(6)).GetOwner();
					CS_0024_003C_003E8__locals19.PreviewPageDots = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals19.StageReward = new DiceGameBpRewardTemplateItem(isLarge: false);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals19.RewardScroll.Init(),
						CS_0024_003C_003E8__locals19.StageReward.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(13)).GetOwner(), null, usePool: true)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0190;
				}
				Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGameBpRewardView] 奖励列表模板容器未注册", new ReadOnlySpan<(string, object)>(("Index", (object)19)));
				goto end_IL_000e;
				IL_0190:
				val.GetResult();
				CS_0024_003C_003E8__locals19.ClaimButton = new ButtonItem();
				val2 = CS_0024_003C_003E8__locals19.ClaimButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(15)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val, ref this);
					return;
				}
				goto IL_0212;
				IL_0212:
				val.GetResult();
				CS_0024_003C_003E8__locals19.ClaimButton.SetLocalTextNew("PrefabTextItem_1923083699_Text");
				CS_0024_003C_003E8__locals19.ClaimButton.SetRedDotVisible(bVisible: false);
				CS_0024_003C_003E8__locals19.ClaimButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals19.ClaimAsync());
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
	private struct _003CPlayCloseAsync_003Ed__37 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__37>(ref val, ref this);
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
	private struct _003CSwitchPreviewAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBpRewardView _003C_003E4__this;

		public int direction;

		public int nextIndex;

		private int _003Cgeneration_003E5__2;

		private string _003CinSequence_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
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
					goto IL_00fe;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cf;
				}
				UniTask val2;
				if (diceGameBpRewardView.UiViewSequence != null && !diceGameBpRewardView.IsPreviewSwitching)
				{
					diceGameBpRewardView.IsPreviewSwitching = true;
					diceGameBpRewardView.DeferPreviewRefresh = true;
					_003Cgeneration_003E5__2 = ++diceGameBpRewardView.PreviewSwitchGeneration;
					diceGameBpRewardView.ClearPreviewTimer();
					string sequenceName = ((direction < 0) ? "SwitchLeftA" : "SwitchRightA");
					_003CinSequence_003E5__3 = ((direction < 0) ? "SwitchLeftB" : "SwitchRightB");
					val2 = diceGameBpRewardView.UiViewSequence.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchPreviewAsync_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				}
				goto end_IL_000e;
				IL_00fe:
				val.GetResult();
				if (_003Cgeneration_003E5__2 == diceGameBpRewardView.PreviewSwitchGeneration && !diceGameBpRewardView.IsDestroyOrDestroying && diceGameBpRewardView.IsShowOrShowing)
				{
					diceGameBpRewardView.PreviewIndex = nextIndex;
					diceGameBpRewardView.DeferPreviewRefresh = false;
					if (diceGameBpRewardView.PreviewRefreshPending)
					{
						diceGameBpRewardView.PreviewRefreshPending = false;
						diceGameBpRewardView.RefreshCurrent();
					}
					else
					{
						diceGameBpRewardView.RefreshPreviewContent();
					}
					val2 = diceGameBpRewardView.UiViewSequence.PlaySequenceAsync(_003CinSequence_003E5__3, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchPreviewAsync_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_01cf;
				}
				goto end_IL_000e;
				IL_01cf:
				val.GetResult();
				if (_003Cgeneration_003E5__2 == diceGameBpRewardView.PreviewSwitchGeneration && !diceGameBpRewardView.IsDestroyOrDestroying && diceGameBpRewardView.IsShowOrShowing)
				{
					diceGameBpRewardView.IsPreviewSwitching = false;
					diceGameBpRewardView.StartPreviewTimer();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinSequence_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinSequence_003E5__3 = null;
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

	private const string ExperienceTextId = "FateDice_Reward_Exp";

	private const string ClaimAllTextId = "PrefabTextItem_1923083699_Text";

	private const string LimitedRemainTimeTextId = "ActivityDiceRemainingTime";

	private const string RemainTimeRawFormat = "{0}";

	private ButtonItem? ClaimButton;

	private float ExperienceBarMaxWidth;

	private readonly List<DiceGameBpRewardData> RewardData = new List<DiceGameBpRewardData>();

	private int LastVisibleRewardIndex = -1;

	private bool ResetRewardScroll = true;

	private DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>? RewardScroll;

	private DiceGameBpRewardTemplateItem? StageReward;

	private GenericLayout<PageDot<int>, int>? PreviewPageDots;

	private readonly List<TItem> PreviewItems = new List<TItem>();

	private TimerHandle? PreviewTimer;

	private TimerHandle? LimitTimeTimer;

	private int ActivityId;

	private int PreviewIndex;

	private int PreviewSwitchGeneration;

	private bool IsPreviewSwitching;

	private bool DeferPreviewRefresh;

	private bool PreviewRefreshPending;

	private bool HasShown;

	private bool HideForTabSwitch;

	private bool Pending;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		ResetRewardScroll = true;
		RewardScroll?.BindLateUpdate(RefreshStageReward);
		ActivityId = ((ExtraParams is int num) ? num : 0);
		RefreshCurrent();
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

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__37))]
	internal UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__38))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__38>(ref obj);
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
		RewardScroll?.UnBindLateUpdate();
		RewardScroll?.ClearChildren();
		RewardScroll = null;
		RewardData.Clear();
		PreviewPageDots?.ClearChildren();
		PreviewPageDots = null;
		PreviewItems.Clear();
		StageReward = null;
		ClaimButton = null;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId && IsShowOrShowing)
		{
			RefreshCurrent();
		}
	}

	private void RefreshCurrent()
	{
		Refresh(ActivityId);
	}

	private void Refresh(int activityId)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = activityId;
		if (DeferPreviewRefresh)
		{
			PreviewRefreshPending = true;
			return;
		}
		ActivityBpSnapshot activityBpSnapshot = ActivityModel.Instance.GetBpData(activityId)?.Bp;
		ActivityBpRewardConfig activity = ActivityBpConfig.Instance.GetActivity(activityId);
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(activityId);
		bool showLimitedRewards = activityData?.CheckIfInLimitTime() ?? false;
		RewardData.Clear();
		int currentLevel = activityBpSnapshot?.BpLevel ?? 0;
		if (activity != null)
		{
			foreach (ActivityBpLevelConfig bpLevel in activity.BpLevels)
			{
				RewardData.Add(new DiceGameBpRewardData(bpLevel, currentLevel, showLimitedRewards, activityId));
			}
		}
		bool resetRewardScroll = ResetRewardScroll;
		RewardScroll?.RefreshByData(RewardData, !ResetRewardScroll, skipGridAnim: true);
		ResetRewardScroll = false;
		if (resetRewardScroll && activityBpSnapshot != null)
		{
			int num = RewardData.FindIndex((DiceGameBpRewardData reward) => ActivityModel.Instance.IsBpLevelClaimable(activityId, reward.Config, currentLevel, showLimitedRewards));
			if (num >= 0)
			{
				DynamicScrollView<DiceGameBpRewardDynamicItem, DiceGameBpRewardSizeItem, DiceGameBpRewardData>? rewardScroll = RewardScroll;
				if (rewardScroll != null)
				{
					UniTaskExtensions.Forget(rewardScroll.ScrollToItemIndex(num, playGridAnim: false));
				}
			}
		}
		LastVisibleRewardIndex = -1;
		RefreshStageReward(0f);
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			artText.SetText(currentLevel.ToString());
		}
		long num2 = activityBpSnapshot?.BpExp ?? 0;
		long num3 = activityBpSnapshot?.NextNeedExp ?? 0;
		if (activityBpSnapshot != null && num3 <= 0 && activity != null)
		{
			foreach (ActivityBpLevelConfig bpLevel2 in activity.BpLevels)
			{
				if (bpLevel2.Level == currentLevel - 1)
				{
					num2 = (num3 = bpLevel2.NeedExp);
					break;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "FateDice_Reward_Exp", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num3 }));
		float num4 = ((num3 <= 0) ? 0f : Math.Clamp((float)num2 / (float)num3, 0f, 1f));
		UUISprite sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(ExperienceBarMaxWidth * num4);
			((UUIItem)sprite).SetUIActive(num4 > 0f);
		}
		bool flag = showLimitedRewards && RewardData.Exists((DiceGameBpRewardData reward) => reward.Config.LimitDropId > 0);
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RefreshLimitTime(activityData, flag);
		RefreshPreview(activity, showLimitedRewards);
		bool flag2 = ActivityId > 0 && activityBpSnapshot != null && ActivityModel.Instance.HasClaimableBpReward(ActivityId);
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		ClaimButton?.SetUiActive(flag2);
		ClaimButton?.SetEnableClick(flag2 && !Pending && !ActivityController.Instance.IsBpRewardPending());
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
		if (activityData != null && activityData.OpenType == 0)
		{
			return activityData.EndOpenTime;
		}
		return activityData?.EndLimitTime ?? 0;
	}

	private void RefreshPreview(ActivityBpRewardConfig? rewardConfig, bool showLimitedRewards)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		PreviewItems.Clear();
		if (rewardConfig != null)
		{
			if (showLimitedRewards)
			{
				PreviewItems.AddRange(RewardConfig.Instance.GetDropPackagePreviewItemListByIdList(rewardConfig.PreviewLimitRewardIds));
			}
			PreviewItems.AddRange(RewardConfig.Instance.GetDropPackagePreviewItemListByIdList(rewardConfig.PreviewRewardIds));
		}
		if (PreviewIndex >= PreviewItems.Count)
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

	private void SelectPreview(int offset)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewItems.Count > 1 && !IsPreviewSwitching)
		{
			int nextIndex = (PreviewIndex + offset + PreviewItems.Count) % PreviewItems.Count;
			UniTaskExtensions.Forget(SwitchPreviewAsync(nextIndex, offset));
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchPreviewAsync_003Ed__49))]
	private UniTask SwitchPreviewAsync(int nextIndex, int direction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchPreviewAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nextIndex = nextIndex;
		obj.direction = direction;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchPreviewAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPreviewSwitch()
	{
		PreviewSwitchGeneration++;
		IsPreviewSwitching = false;
		DeferPreviewRefresh = false;
		PreviewRefreshPending = false;
		UiViewSequence?.StopPrevSequence(needEvent: false);
	}

	private void StopPreviewAndTimers()
	{
		CancelPreviewSwitch();
		ClearTimers();
	}

	private void RefreshPreviewContent()
	{
		RefreshPreviewButtons();
		if (PreviewItems.Count == 0)
		{
			UUITexture? texture = GetTexture(0);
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
		}
		else
		{
			TItem tItem = PreviewItems[PreviewIndex];
			CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(tItem.ItemData.ItemId);
			UUITexture? texture2 = GetTexture(0);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(17), itemConfigData?.Name);
			UpdatePreviewPageDots();
		}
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
			ItemController.Instance.OpenItemTipsByItemId(PreviewItems[PreviewIndex].ItemData.ItemId);
		}
	}

	private void RefreshLimitTime(DiceGameActivityData? activityData, bool hasLimitedRewards)
	{
		long limitedRewardEndTime = GetLimitedRewardEndTime(activityData);
		bool flag = hasLimitedRewards && limitedRewardEndTime > 0;
		UUIText text = GetText(14);
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (!flag)
		{
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
			ClearLimitTimeTimer();
		}
		else
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(limitedRewardEndTime, "{0}");
			LguiUtil.Instance.SetLocalTextNew(text, "ActivityDiceRemainingTime", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeText));
		}
	}

	private void StartTimers()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		StartPreviewTimer();
		long limitedRewardEndTime = GetLimitedRewardEndTime(DiceGameController.Instance.GetActivityData(ActivityId));
		if (LimitTimeTimer == null)
		{
			UUIItem? item = GetItem(12);
			if (item != null && item.IsUIActiveSelf() && limitedRewardEndTime > 0)
			{
				LimitTimeTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLimitTimeTick, 1000f, 1f, (Stat)null, (string)null, false);
			}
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
				RefreshCurrent();
				ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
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

	[AsyncStateMachine(typeof(_003CClaimAsync_003Ed__64))]
	private UniTask ClaimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
