using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameMapTipsPanel : UiPanelBase
{
	private class EComponents
	{
		public const int CloseButton = 0;

		public const int Title = 1;

		public const int NpcName = 2;

		public const int ModeLayout = 3;

		public const int ModeTemplate = 4;

		public const int RankPanel = 5;

		public const int DetailLayout = 6;

		public const int Description = 7;

		public const int TipsPanel = 8;

		public const int RewardScroll = 9;

		public const int RewardTemplate = 10;

		public const int GoButton = 11;

		public const int LockPanel = 12;

		public const int TipsText = 13;

		public const int RewardTitle = 14;

		public const int DynamicTipsText = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClosePanelAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapTipsPanel _003C_003E4__this;

		private int _003Cgeneration_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapTipsPanel diceGameMapTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = diceGameMapTipsPanel.PlayMotionAsync("Close");
					_003Cgeneration_003E5__2 = diceGameMapTipsPanel.MotionGeneration;
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClosePanelAsync_003Ed__40>(ref val2, ref this);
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
				if (_003Cgeneration_003E5__2 == diceGameMapTipsPanel.MotionGeneration && !diceGameMapTipsPanel.IsVisible && !diceGameMapTipsPanel.IsDestroyOrDestroying)
				{
					diceGameMapTipsPanel.SetUiActive(visibility: false);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapTipsPanel diceGameMapTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				diceGameMapTipsPanel.HostVisible = false;
				UUIItem? rootItem = diceGameMapTipsPanel.GetRootItem();
				if (rootItem != null && rootItem.IsUIActiveInHierarchy())
				{
					UniTask val2 = diceGameMapTipsPanel.PlayMotionAsync("Close");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				diceGameMapTipsPanel.StopMotion();
				goto end_IL_000e;
				IL_0085:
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

		public DiceGameMapTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapTipsPanel CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e8;
				}
				CS_0024_003C_003E8__locals26.SwitchSequence = new UiSequencePlayer(CS_0024_003C_003E8__locals26.GetRootItem());
				UUIHorizontalLayout horizontalLayout = CS_0024_003C_003E8__locals26.GetHorizontalLayout(3);
				UUIItem? item = CS_0024_003C_003E8__locals26.GetItem(4);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor val2 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = CS_0024_003C_003E8__locals26.GetScrollViewWithScrollbar(9);
				UUIItem? item2 = CS_0024_003C_003E8__locals26.GetItem(10);
				AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				AUIBaseActor val3 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
				UUIButtonComponent? button = CS_0024_003C_003E8__locals26.GetButton(11);
				AActor val4 = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
				UUIItem? item3 = CS_0024_003C_003E8__locals26.GetItem(12);
				AActor val5 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
				UUIItem? item4 = CS_0024_003C_003E8__locals26.GetItem(5);
				AActor val6 = ((item4 != null) ? ((UActorComponent)item4).GetOwner() : null);
				if (horizontalLayout != null && val2 != null && scrollViewWithScrollbar != null && val3 != null && val4 != null && val5 != null && val6 != null)
				{
					CS_0024_003C_003E8__locals26.Modes = new GenericLayout<DiceGameMapModeItem, DiceGameMapModeData>((UUILayoutBase)(object)horizontalLayout, () => new DiceGameMapModeItem(), val2);
					CS_0024_003C_003E8__locals26.Rewards = new GenericScrollViewNew<DiceGameTipsRewardGrid, TItem>(scrollViewWithScrollbar, () => new DiceGameTipsRewardGrid
					{
						ShowReceivedCallBack = (TItem item5) => CS_0024_003C_003E8__locals26.ReceivedRewards.Contains(item5),
						RightTopTextCallBack = (int index) => (index < CS_0024_003C_003E8__locals26.EasyMergedRewardStart) ? string.Empty : DiceGameEntryController.GetChallengeName((DiceGameChallengeType)0),
						Clicked = (int index) =>
						{
							DiceGameUiDialog.OpenDropTips(CS_0024_003C_003E8__locals26.RewardItems, index);
						}
					}, val3);
					CS_0024_003C_003E8__locals26.GoButton = new ButtonItem();
					CS_0024_003C_003E8__locals26.LockPanel = new DiceGameMapLockPanel();
					CS_0024_003C_003E8__locals26.RankPanel = new DiceGameEntryRankPanel();
					UniTask val7 = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals26.GoButton.CreateThenShowByActorAsync(val4),
						CS_0024_003C_003E8__locals26.LockPanel.CreateThenShowByActorAsync(val5),
						CS_0024_003C_003E8__locals26.RankPanel.CreateThenShowByActorAsync(val6)
					});
					val = val7.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_02e8;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer = default;
				buffer[0] = ("ModeLayout", horizontalLayout != null);
				buffer[1] = ("ModeTemplate", val2 != null);
				buffer[2] = ("RewardScroll", scrollViewWithScrollbar != null);
				buffer[3] = ("RewardTemplate", val3 != null);
				buffer[4] = ("GoButton", val4 != null);
				buffer[5] = ("LockPanel", val5 != null);
				buffer[6] = ("RankPanel", val6 != null);
				instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameMapTipsPanel] 注册组件缺失", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_02e8:
				val.GetResult();
				CS_0024_003C_003E8__locals26.GoButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals26.OnGoClicked();
				});
				CS_0024_003C_003E8__locals26.GoButton.SetLocalTextNew("FateDice_Map_Go");
				CS_0024_003C_003E8__locals26.LockPanel.OpenRankRequested = CS_0024_003C_003E8__locals26.OpenRank;
				CS_0024_003C_003E8__locals26.HidePanel();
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
	private struct _003COnShowAsyncImplementImplement_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapTipsPanel diceGameMapTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				diceGameMapTipsPanel.HostVisible = true;
				if (diceGameMapTipsPanel.IsVisible)
				{
					UniTask val2 = diceGameMapTipsPanel.PlayMotionAsync("Start");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				diceGameMapTipsPanel.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_0079:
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
	private struct _003CPlayMotionAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMapTipsPanel _003C_003E4__this;

		public string sequence;

		private int _003Cgeneration_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMapTipsPanel diceGameMapTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				diceGameMapTipsPanel.StopMotion();
				if (diceGameMapTipsPanel.SwitchSequence != null && !diceGameMapTipsPanel.IsDestroyOrDestroying)
				{
					_003Cgeneration_003E5__2 = diceGameMapTipsPanel.MotionGeneration;
					CustomPromise<bool> stopPromise = (diceGameMapTipsPanel.MotionStop = new CustomPromise<bool>());
					UniTask val2 = diceGameMapTipsPanel.SwitchSequence.PlaySequenceAsync(sequence, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMotionAsync_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				goto end_IL_000e;
				IL_00b5:
				val.GetResult();
				if (_003Cgeneration_003E5__2 == diceGameMapTipsPanel.MotionGeneration)
				{
					diceGameMapTipsPanel.MotionStop = null;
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

	private GenericLayout<DiceGameMapModeItem, DiceGameMapModeData>? Modes;

	private GenericScrollViewNew<DiceGameTipsRewardGrid, TItem>? Rewards;

	private IReadOnlyList<TItem> RewardItems = Array.Empty<TItem>();

	private ButtonItem? GoButton;

	private DiceGameMapLockPanel? LockPanel;

	private DiceGameEntryRankPanel? RankPanel;

	private DiceGameMapNpcData? Npc;

	private Nullable SelectedType;

	private Nullable RequestedType;

	private bool UserSelectedMode;

	private UiSequencePlayer? SwitchSequence;

	private readonly HashSet<TItem> ReceivedRewards = new HashSet<TItem>();

	private int EasyMergedRewardStart = int.MaxValue;

	private bool HostVisible;

	private int MotionGeneration;

	private CustomPromise<bool>? MotionStop;

	internal Action? CloseRequested;

	internal Action<DiceGameMapNpcData>? GoRequested;

	internal bool IsVisible { get; private set; }

	internal int CurrentNpcId => Npc?.NpcId ?? 0;

	internal Nullable CurrentMode => SelectedType;

	internal UUIButtonComponent? GoButtonComponent => GetButton(11);

	internal IReadOnlyList<DiceGameTipsRewardGrid> RewardGrids
	{
		get
		{
			IReadOnlyList<DiceGameTipsRewardGrid> readOnlyList = Rewards?.GetScrollItemList();
			return readOnlyList ?? Array.Empty<DiceGameTipsRewardGrid>();
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			CloseRequested?.Invoke();
		}));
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

	internal void ShowNpc(DiceGameMapNpcData npc, Nullable requestedType = null, bool resetSelection = false)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		bool isVisible = IsVisible;
		bool flag = Npc?.NpcId != npc.NpcId;
		Npc = npc;
		if ((!isVisible | flag | resetSelection) || requestedType.HasValue)
		{
			RequestedType = requestedType;
			UserSelectedMode = false;
		}
		SelectedType = DiceGameMapData.GetDefaultChallenge(npc.Snapshot, UserSelectedMode ? SelectedType : RequestedType)?.ChallengeType;
		RefreshNpc();
		IsVisible = true;
		if (HostVisible)
		{
			SetUiActive(visibility: true);
			if (!isVisible)
			{
				UniTaskExtensions.Forget(PlayMotionAsync("Start"));
			}
			else if (flag)
			{
				UniTaskExtensions.Forget(PlayMotionAsync("Switch"));
			}
		}
	}

	internal void HidePanel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (IsVisible)
		{
			IsVisible = false;
			if (HostVisible)
			{
				UniTaskExtensions.Forget(ClosePanelAsync());
			}
			else
			{
				SetUiActive(visibility: false);
			}
		}
	}

	internal void RefreshOccupation()
	{
		if (IsVisible)
		{
			RefreshChallenge();
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__36))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		SetUiActive(IsVisible);
		if (IsVisible)
		{
			RefreshNpc();
		}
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

	protected override void OnBeforeDestroy()
	{
		StopMotion();
		SwitchSequence?.Clear();
		SwitchSequence = null;
	}

	[AsyncStateMachine(typeof(_003CClosePanelAsync_003Ed__40))]
	private UniTask ClosePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClosePanelAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClosePanelAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayMotionAsync_003Ed__41))]
	private UniTask PlayMotionAsync(string sequence)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMotionAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequence = sequence;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMotionAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopMotion()
	{
		MotionGeneration++;
		MotionStop?.SetResult(true);
		MotionStop = null;
		SwitchSequence?.StopPrevSequence(needEvent: false, toLastFrame: true);
	}

	private void RefreshNpc()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (Npc == null)
		{
			return;
		}
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(Npc.ActivityId);
		if (activityData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), activityData.GetTitleTextId());
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		DiceGameNpc config = Npc.Config;
		instance.SetLocalTextNew(text, config.NpcName);
		List<DiceGameMapModeData> list = new List<DiceGameMapModeData>();
		if (Npc.Snapshot != null)
		{
			int playerRankLevel = GetPlayerRankLevel();
			for (int i = 0; i < Npc.Snapshot.DungeonInfo.Count; i++)
			{
				DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = Npc.Snapshot.DungeonInfo[i];
				bool showLine = i > 0 && (int)diceGameNpcDungeonSnapshot.ChallengeType == 2;
				list.Add(new DiceGameMapModeData(Npc.ActivityId, playerRankLevel, diceGameNpcDungeonSnapshot, (Nullable)diceGameNpcDungeonSnapshot.ChallengeType == SelectedType, showLine, SelectMode));
			}
		}
		Modes?.RefreshByData(list);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 1);
			}
		}
		RefreshChallenge();
	}

	private void SelectMode(DiceGameChallengeType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedType != (Nullable)type)
		{
			SelectedType = type;
			UserSelectedMode = true;
			RefreshNpc();
		}
	}

	private void RefreshChallenge()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = ((Npc?.Snapshot == null || !SelectedType.HasValue) ? null : DiceGameMapData.FindChallenge(Npc.Snapshot, SelectedType.Value));
		bool flag = (int)(diceGameNpcDungeonSnapshot?.ChallengeStatus).GetValueOrDefault() == 2;
		bool flag2 = DiceGameMapData.IsChallengeCompleted(diceGameNpcDungeonSnapshot);
		bool flag3 = Npc?.IsOccupied ?? false;
		bool flag4 = !flag3 && DiceGameMapData.CanGoToChallenge(diceGameNpcDungeonSnapshot);
		GoButton?.SetUiActive(flag4);
		GoButton?.SetEnableClick(flag4);
		bool flag5 = diceGameNpcDungeonSnapshot != null && (int)diceGameNpcDungeonSnapshot.ChallengeType == 2;
		Nullable val = ((Npc == null || diceGameNpcDungeonSnapshot == null) ? ((Nullable)null) : DiceGameEntryController.GetChallengeGroup(Npc.NpcId, diceGameNpcDungeonSnapshot));
		LockPanel?.SetUiActive(flag | flag3);
		DiceGameDungeonGroup valueOrDefault;
		if (flag)
		{
			DiceGameMapLockPanel? lockPanel = LockPanel;
			if (lockPanel != null)
			{
				object obj;
				if (!val.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = val.GetValueOrDefault();
					obj = valueOrDefault.UnlockDesc;
				}
				if (obj == null)
				{
					obj = string.Empty;
				}
				lockPanel.Refresh((string)obj, !flag5);
			}
		}
		else if (flag3)
		{
			LockPanel?.RefreshOccupied(Npc.OccupiedReason);
		}
		int playerRankLevel = GetPlayerRankLevel();
		LguiUtil.Instance.SetLocalTextNew(GetText(14), flag5 ? "FateDice_Map_NpcDetail_CapsLeft" : "FateDice_Map_NpcDetail_NormalReward");
		int num;
		DiceGameNpc config;
		if (diceGameNpcDungeonSnapshot == null)
		{
			DiceGameMapNpcData? npc = Npc;
			if (npc == null)
			{
				num = 0;
			}
			else
			{
				config = npc.Config;
				num = config.RankLevel;
			}
		}
		else
		{
			num = diceGameNpcDungeonSnapshot.RankLevel;
		}
		int num2 = num;
		int rankLevel = ((flag5 && Npc != null && diceGameNpcDungeonSnapshot != null) ? DiceGameEntryController.GetSparringRankLevel(Npc.NpcId, diceGameNpcDungeonSnapshot, playerRankLevel) : num2);
		RankPanel?.Refresh(Npc?.ActivityId ?? 0, rankLevel, useSmallIcon: true);
		RefreshDynamicTips(flag5);
		RefreshBossTips(diceGameNpcDungeonSnapshot);
		RefreshHintText(diceGameNpcDungeonSnapshot, flag | flag3, flag2, playerRankLevel, num2);
		ReceivedRewards.Clear();
		EasyMergedRewardStart = int.MaxValue;
		if (flag5 && Npc != null && diceGameNpcDungeonSnapshot != null)
		{
			int id = DiceGameEntryController.ResolveInstanceId(Npc.NpcId, diceGameNpcDungeonSnapshot);
			Nullable dungeon = DiceGameConfig.Instance.GetDungeon(id);
			int num3;
			if (!dungeon.HasValue)
			{
				num3 = 0;
			}
			else
			{
				DiceGameDungeon valueOrDefault2 = dungeon.GetValueOrDefault();
				num3 = valueOrDefault2.ChallengeCostItemId;
			}
			int num4 = num3;
			if (num4 <= 0)
			{
				int num5;
				if (!val.HasValue)
				{
					num5 = 0;
				}
				else
				{
					valueOrDefault = val.GetValueOrDefault();
					num5 = valueOrDefault.ChallengeCostItemId;
				}
				num4 = num5;
			}
			if (num4 > 0)
			{
				int num6;
				if (!flag2 && (!flag || diceGameNpcDungeonSnapshot.RewardPool > 0))
				{
					num6 = (int)Math.Clamp(diceGameNpcDungeonSnapshot.RewardPool, 0L, 2147483647L);
				}
				else
				{
					config = Npc.Config;
					num6 = Math.Max(0, config.BaseCash);
				}
				int count = num6;
				TItem tItem = new TItem(new InventoryDefine.GetItemData(num4, 0), count);
				RewardItems = new TItem[1] { tItem };
				if (flag2)
				{
					ReceivedRewards.Add(tItem);
				}
			}
			else
			{
				RewardItems = Array.Empty<TItem>();
			}
		}
		else
		{
			RewardItems = BuildFirstClearRewards(diceGameNpcDungeonSnapshot, val);
		}
		Rewards?.RefreshByData(RewardItems);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		DiceGameMapNpcData? npc2 = Npc;
		object obj2;
		if (npc2 == null)
		{
			obj2 = null;
		}
		else
		{
			config = npc2.Config;
			obj2 = config.Desc;
		}
		if (obj2 == null)
		{
			obj2 = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj2);
	}

	private IReadOnlyList<TItem> BuildFirstClearRewards(DiceGameNpcDungeonSnapshot? challenge, Nullable group)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		List<TItem> list = new List<TItem>();
		if (challenge == null || Npc?.Snapshot == null)
		{
			return list;
		}
		AddFirstClearRewards(list, challenge, group);
		if ((int)challenge.ChallengeType == 1)
		{
			DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = DiceGameMapData.FindChallenge(Npc.Snapshot, (DiceGameChallengeType)0);
			if (diceGameNpcDungeonSnapshot != null && (int)diceGameNpcDungeonSnapshot.ChallengeStatus != 1)
			{
				EasyMergedRewardStart = list.Count;
				AddFirstClearRewards(list, diceGameNpcDungeonSnapshot, DiceGameEntryController.GetChallengeGroup(Npc.NpcId, diceGameNpcDungeonSnapshot));
			}
		}
		return list;
	}

	private void AddFirstClearRewards(List<TItem> items, DiceGameNpcDungeonSnapshot challenge, Nullable group)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		int num;
		if (!group.HasValue)
		{
			num = 0;
		}
		else
		{
			DiceGameDungeonGroup valueOrDefault = group.GetValueOrDefault();
			num = valueOrDefault.FirstClearDropId;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return;
		}
		bool flag = (int)challenge.ChallengeStatus == 1;
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(num2))
		{
			items.Add(dropPackagePreviewItem);
			if (flag)
			{
				ReceivedRewards.Add(dropPackagePreviewItem);
			}
		}
	}

	private int GetPlayerRankLevel()
	{
		if (Npc != null)
		{
			return (DiceGameModel.Instance.GetViewData(Npc.ActivityId)?.RankInfo?.RankLevel).GetValueOrDefault();
		}
		return 0;
	}

	private void RefreshDynamicTips(bool isFree)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(6);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isFree);
			}
		}
		if (isFree)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(15), "FateDice_Map_NpcDetail_DynamicDifficulty");
		}
	}

	private void RefreshBossTips(DiceGameNpcDungeonSnapshot? challenge)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		DiceGameMapNpcData? npc = Npc;
		int num;
		if (npc != null)
		{
			DiceGameNpc config = npc.Config;
			if (config.IsBoss)
			{
				config = Npc.Config;
				if (config.Visible != 1 && challenge != null && (int)challenge.ChallengeType == 0)
				{
					num = (((int)challenge.ChallengeStatus != 1) ? 1 : 0);
					goto IL_004c;
				}
			}
		}
		num = 0;
		goto IL_004c;
		IL_004c:
		bool uIActive = (byte)num != 0;
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshHintText(DiceGameNpcDungeonSnapshot? challenge, bool locked, bool completed, int playerRank, int challengeRank)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (challenge != null && Npc != null && !locked)
		{
			if ((int)challenge.ChallengeType == 2)
			{
				text = (IsBetNotEnough(challenge) ? "FateDice_Map_NpcDetail_InsufficientBet" : null);
			}
			else if (!completed)
			{
				Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(Npc.NpcId, challenge);
				int num;
				if (!challengeGroup.HasValue)
				{
					num = 0;
				}
				else
				{
					DiceGameDungeonGroup valueOrDefault = challengeGroup.GetValueOrDefault();
					num = valueOrDefault.RecommandRank;
				}
				int num2 = num;
				text = ((playerRank < num2) ? "FateDice_Map_NpcDetail_FoeAlert" : null);
			}
		}
		UUIText text2 = GetText(13);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(text != null);
		}
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, text);
		}
	}

	private bool IsBetNotEnough(DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!challenge.HasCost || challenge.RewardPool <= 0)
		{
			return false;
		}
		int num = DiceGameEntryController.ResolveInstanceId(Npc.NpcId, challenge);
		int? npcMinimumBet = DiceGamePresentationConfig.GetNpcMinimumBet(Npc.NpcId, num);
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(num);
		int num2;
		if (!dungeon.HasValue)
		{
			num2 = 0;
		}
		else
		{
			DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
			num2 = valueOrDefault.ChallengeCostItemId;
		}
		int num3 = num2;
		if (num3 == 0)
		{
			Nullable challengeGroup = DiceGameEntryController.GetChallengeGroup(Npc.NpcId, challenge);
			int num4;
			if (!challengeGroup.HasValue)
			{
				num4 = 0;
			}
			else
			{
				DiceGameDungeonGroup valueOrDefault2 = challengeGroup.GetValueOrDefault();
				num4 = valueOrDefault2.ChallengeCostItemId;
			}
			num3 = num4;
		}
		if (!npcMinimumBet.HasValue || num3 <= 0)
		{
			return false;
		}
		int num5 = Math.Min(npcMinimumBet.Value, (int)Math.Min(challenge.RewardPool, 2147483647L));
		return (InventoryModel.Instance?.GetItemCountByConfigId(num3) ?? 0) < num5;
	}

	private void OnGoClicked()
	{
		if (Npc != null)
		{
			GoRequested?.Invoke(Npc);
		}
	}

	private void OpenRank()
	{
		UiManager.Instance.OpenView(EUiViewName.DiceGameBossListView, Npc?.ActivityId ?? 0);
	}
}
