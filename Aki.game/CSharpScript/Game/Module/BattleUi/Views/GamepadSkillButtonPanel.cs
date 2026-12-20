using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GamepadSkillButtonPanel : BattleChildViewPanel
{
	private enum EChildType
	{
		SkillItemY,
		SkillItemX,
		SkillItemA,
		SkillItemB,
		SkillItemSecondContainer,
		SkillItemSecondY,
		SkillItemSecondX,
		SkillItemSecondA,
		SkillItemSecondB,
		CombineItem,
		SkillItemDPadContainer,
		SkillItemUp,
		SkillItemLeft,
		SkillItemDown,
		SkillItemRight,
		DPadItem,
		SkillItemSub1,
		SkillItemSub2,
		SkillItemSub3,
		SkillItemSub4,
		RouletteItem,
		SecondShow,
		SecondHide,
		DivingItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						gamepadSkillButtonPanel.NewCombineItem(),
						gamepadSkillButtonPanel.NewDpadItem(),
						gamepadSkillButtonPanel.NewRouletteItem(),
						gamepadSkillButtonPanel.NewAllBattleSkillItems(),
						gamepadSkillButtonPanel.NewDivingItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__24>(ref val2, ref this);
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
				gamepadSkillButtonPanel.InitKeyName();
				gamepadSkillButtonPanel.RefreshGamepadData();
				gamepadSkillButtonPanel.RefreshAllBattleSkillItems();
				gamepadSkillButtonPanel.RefreshCombineItem();
				gamepadSkillButtonPanel.RefreshRouletteItem();
				gamepadSkillButtonPanel.RefreshInteractButton();
				gamepadSkillButtonPanel.InitLevelSequencePlayer();
				gamepadSkillButtonPanel.RefreshDpadPosition();
				gamepadSkillButtonPanel.RefreshDpadKeyItemEnable();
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
	private struct _003CNewAllBattleSkillItems_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter<BattleSkillGamepadItem[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				Awaiter<BattleSkillGamepadItem[]> val;
				if (num != 0)
				{
					AActor[] array = new AActor[16]
					{
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(0)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(1)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(2)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(3)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(5)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(6)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(7)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(8)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(11)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(12)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(13)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(14)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(16)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(17)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(18)).GetOwner(),
						((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(19)).GetOwner()
					};
					for (int i = CS_0024_003C_003E8__locals19.BattleSkillItemList.Count; i < array.Length; i++)
					{
						CS_0024_003C_003E8__locals19.BattleSkillItemList.Add(null);
					}
					val = UniTask.WhenAll<BattleSkillGamepadItem>(EnumerableAsyncExtensions.Select<AActor, BattleSkillGamepadItem>((IEnumerable<AActor>)array, (Func<AActor, int, UniTask<BattleSkillGamepadItem>>)((AActor rootActor, int index) =>
					{
						//IL_0003: Unknown result type (might be due to invalid IL or missing references)
						return CS_0024_003C_003E8__locals19.NewBattleSkillItem(rootActor, index);
					}))).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillGamepadItem[]>, _003CNewAllBattleSkillItems_003Ed__40>(ref val, ref this);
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
	private struct _003CNewBattleSkillItem_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleSkillGamepadItem> _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		public AActor rootActor;

		public int inputIndex;

		private Awaiter<BattleSkillGamepadItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			BattleSkillGamepadItem result2;
			try
			{
				Awaiter<BattleSkillGamepadItem> val;
				if (num != 0)
				{
					val = gamepadSkillButtonPanel.NewStaticChildViewAsync<BattleSkillGamepadItem>(rootActor, inputIndex).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BattleSkillGamepadItem>, _003CNewBattleSkillItem_003Ed__45>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				BattleSkillGamepadItem result = val.GetResult();
				result.GamepadData = gamepadSkillButtonPanel.GamepadData;
				gamepadSkillButtonPanel.BattleSkillItemList[inputIndex] = result;
				result.SetInputFeedbackOnly(ComboTimelineReplayController.IsReplaying);
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CNewCombineItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem? item = gamepadSkillButtonPanel.GetItem(9);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					gamepadSkillButtonPanel.CombineItem = new BattleSkillCombineItem();
					UniTask val3 = gamepadSkillButtonPanel.CombineItem.CreateByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCombineItem_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CNewDivingItem_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem? item = gamepadSkillButtonPanel.GetItem(23);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					gamepadSkillButtonPanel.DivingItem = new BattleSkillDivingItem();
					UniTask val3 = gamepadSkillButtonPanel.DivingItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDivingItem_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CNewDpadItem_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem? item = gamepadSkillButtonPanel.GetItem(15);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					gamepadSkillButtonPanel.DpadItem = new BattleSkillDpadItem();
					UniTask val3 = gamepadSkillButtonPanel.DpadItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewDpadItem_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CNewRouletteItem_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadSkillButtonPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadSkillButtonPanel gamepadSkillButtonPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem? item = gamepadSkillButtonPanel.GetItem(20);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					gamepadSkillButtonPanel.RouletteItem = new BattleSkillRouletteItem();
					UniTask val3 = gamepadSkillButtonPanel.RouletteItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewRouletteItem_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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

	private const int MAIN_KEY_NUM = 8;

	private const int MAIN_HALF_NUM = 4;

	private const int LEFT_KEY_NUM = 4;

	private const int SUB_KEY_NUM = 4;

	private const int LEFT_KEY_START_INDEX = 8;

	private const int SUB_KEY_START_INDEX = 12;

	private const int SUB_KEY_END_INDEX = 16;

	[StaticVariableRuleIgnore]
	private static readonly Stat RefreshAllBattleSkillItemObject = Stat.Create("[GamepadSkillButton]RefreshAllBattleSkillItem", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnInputCombineButtonObject = Stat.Create("[GamepadSkillButton]OnInputCombineButton", "", "");

	private BattleSkillCombineItem? CombineItem;

	private BattleSkillDpadItem? DpadItem;

	private readonly List<BattleSkillGamepadItem> BattleSkillItemList = new List<BattleSkillGamepadItem>();

	private BattleSkillRouletteItem? RouletteItem;

	private BattleSkillDivingItem? DivingItem;

	private BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private LevelSequencePlayer? DpadLevelSequencePlayer;

	private bool ExistDpadSkillItem;

	private bool OnlyReplayFeedback;

	private SkillButtonUiGamepadDataBase? GamepadData;

	private readonly Dictionary<string, float> AxisInputCacheMap = new Dictionary<string, float>();

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	protected override void OnRegisterComponent()
	{
		int num = 24;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void InitializeTemp()
	{
		GamepadData = SkillButtonUiModel.Instance.GamepadData;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__24))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		OnlyReplayFeedback = false;
		AxisInputCacheMap.Clear();
		BattleSkillItemList.Clear();
		TweenAnimPlayer?.Clear();
		TweenAnimPlayer = null;
		DpadLevelSequencePlayer?.Clear();
		DpadLevelSequencePlayer = null;
		GamepadData?.ClearInputAxis();
		base.Reset();
	}

	protected override void OnAfterShow()
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshEnable(bForce: true);
		}
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshSkillCoolDownOnShow();
		}
	}

	protected override void OnHideBattleChildViewPanel()
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.ResetInputFeedback();
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (!Visible)
		{
			return;
		}
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Tick(delta);
		}
	}

	protected override void AddEvents()
	{
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Add(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonVisibleRefresh, OnSkillButtonVisibleRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonDynamicEffectRefresh, OnSkillButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int, int>(EEventName.OnSkillButtonCustomRefresh, OnSkillButtonCustomRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonSkillIdRefresh, OnSkillButtonSkillIdRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonAttributeRefresh, OnSkillButtonAttributeRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonIconPathRefresh, OnSkillButtonIconPathRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonEnableRefresh, OnBehaviorButtonEnableRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonVisibleRefresh, OnBehaviorButtonVisibleRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonSkillIdRefresh, OnBehaviorButtonSkillIdRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonIconPathRefresh, OnBehaviorButtonIconPathRefresh);
		EventSystem.Instance.Add<EBehaviorType>(EEventName.OnBehaviorButtonDynamicEffectRefresh, OnBehaviorButtonDynamicEffectRefresh);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<bool>(EEventName.CharSkillCdPauseStateChanged, OnCharSkillCdPauseStateChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add<EUiViewName, UiViewBase>(EEventName.OnViewDone, OnViewDone);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.BattleUiChatScrollViewVisibleChanged, (Action)OnChatScrollViewVisibleChanged);
		EventSystem.Instance.Add(EEventName.BattleUiSwitchInteractStateChanged, (Action)OnSwitchInteractStateChanged);
		EventSystem.Instance.Add(EEventName.BattleUiGamepadDataChanged, (Action)OnGamepadDataChanged);
		EventSystem.Instance.Add<string, bool>(EEventName.OnComboTimelineReplayInput, OnReplayInput);
		EventSystem.Instance.Add<bool>(EEventName.OnComboTimelineReplayStateChanged, OnReplayStateChanged);
		OnReplayStateChanged(ComboTimelineReplayController.IsReplaying);
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Motorcycle)
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnInputMotorcycleCombineButton);
		}
		else
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
		}
		InputDistributeController.Instance.BindActions(GamepadData.GetAllActionNameList(), OnInputAction);
		InputDistributeController.Instance.BindAxes(GamepadData.GetAllAxisNameList(), OnInputAxis);
		InputDistributeController.Instance.BindAxis("MoveForward", OnInputMoveForward);
		InputDistributeController.Instance.BindAxis("MoveRight", OnInputMoveRight);
	}

	protected override void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataClear, (Action)OnSkillButtonDataClear);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIndexRefresh, (Action)OnSkillButtonIndexRefresh);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonVisibleRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDynamicEffectRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCustomRefresh, (Delegate)new _003C_003Ef__AnonymousDelegate3<ESkillButtonType, int, int>(OnSkillButtonCustomRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonSkillIdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonAttributeRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonAttributeRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIconPathRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonEnableRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonVisibleRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonSkillIdRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonSkillIdRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonIconPathRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonIconPathRefresh));
		EventSystem.Instance.Remove(EEventName.OnBehaviorButtonDynamicEffectRefresh, (Delegate)new Action<EBehaviorType>(OnBehaviorButtonDynamicEffectRefresh));
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.CharSkillCdPauseStateChanged, (Delegate)new Action<bool>(OnCharSkillCdPauseStateChanged));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnViewDone, (Delegate)new Action<EUiViewName, UiViewBase>(OnViewDone));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.BattleUiChatScrollViewVisibleChanged, (Action)OnChatScrollViewVisibleChanged);
		EventSystem.Instance.Remove(EEventName.BattleUiSwitchInteractStateChanged, (Action)OnSwitchInteractStateChanged);
		EventSystem.Instance.Remove(EEventName.BattleUiGamepadDataChanged, (Action)OnGamepadDataChanged);
		EventSystem.Instance.Remove(EEventName.OnComboTimelineReplayInput, (Delegate)new Action<string, bool>(OnReplayInput));
		EventSystem.Instance.Remove(EEventName.OnComboTimelineReplayStateChanged, (Delegate)new Action<bool>(OnReplayStateChanged));
		InputDistributeController.Instance.UnBindActions(GamepadData.GetAllActionNameList(), OnInputAction);
		InputDistributeController.Instance.UnBindAxes(GamepadData.GetAllAxisNameList(), OnInputAxis);
		InputDistributeController.Instance.UnBindAxis("MoveForward", OnInputMoveForward);
		InputDistributeController.Instance.UnBindAxis("MoveRight", OnInputMoveRight);
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Motorcycle)
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnInputMotorcycleCombineButton));
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
		}
	}

	private void RefreshGamepadData()
	{
		SetVisible(EBattleUiVisibleReason.Gamepad, Info.Instance.IsInGamepad());
		GamepadData.RefreshInteractBehaviorData();
		GamepadData.RefreshAimState();
	}

	private void InitKeyName()
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			if (battleSkillItem.IsSubButton)
			{
				int index = battleSkillItem.GetInputIndex() - 4;
				battleSkillItem.SetKeyName(GamepadData.ButtonKeyList[index]);
			}
		}
	}

	private void RefreshAllBattleSkillItems()
	{
		if (Info.Instance.IsInGamepad())
		{
			RefreshMainBattleSkillItems();
			RefreshDpadMiddleItem();
			RefreshSubBattleSkillItems();
			CombineItem?.Refresh();
			DivingItem?.RefreshAllItems();
		}
	}

	private void RefreshMainBattleSkillItems()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		List<int?> curButtonTypeList = GamepadData.CurButtonTypeList;
		for (int i = 0; i < 12; i++)
		{
			BattleSkillGamepadItem battleSkillGamepadItem = BattleSkillItemList[i];
			if (i >= curButtonTypeList.Count)
			{
				battleSkillGamepadItem.Refresh(null);
				continue;
			}
			int? num = curButtonTypeList[i];
			if (!num.HasValue)
			{
				battleSkillGamepadItem.Refresh(null);
				continue;
			}
			SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton((ESkillButtonType)num.Value);
			if (skillButtonDataByButton == null)
			{
				BehaviorButtonData behaviorButtonDataByButton = instance.GetBehaviorButtonDataByButton((EBehaviorType)num.Value);
				if (behaviorButtonDataByButton != null && behaviorButtonDataByButton.IsVisible())
				{
					battleSkillGamepadItem.RefreshByBehaviorButtonData(behaviorButtonDataByButton);
					continue;
				}
			}
			RefreshMainSkillItemBySkillButtonData(battleSkillGamepadItem, skillButtonDataByButton);
		}
	}

	private void RefreshMainSkillItemBySkillButtonData(BattleSkillGamepadItem battleSkillItem, SkillButtonData? skillButtonData)
	{
		if (skillButtonData == null)
		{
			battleSkillItem.Refresh(null);
		}
		else if (skillButtonData.GetSkillId() == 0 || !skillButtonData.IsVisible())
		{
			battleSkillItem.Refresh(null);
		}
		else
		{
			battleSkillItem.Refresh(skillButtonData);
		}
	}

	private void RefreshDpadMiddleItem()
	{
		bool existDpadSkillItem = ExistDpadSkillItem;
		ExistDpadSkillItem = false;
		for (int i = 0; i < 4; i++)
		{
			if (BattleSkillItemList[i + 8].IsVisible())
			{
				DpadItem.SetArrowVisible(i, visible: true);
				ExistDpadSkillItem = true;
			}
			else
			{
				DpadItem.SetArrowVisible(i, visible: false);
			}
		}
		DpadItem?.SetBgVisible(ExistDpadSkillItem);
		if (existDpadSkillItem != ExistDpadSkillItem && DpadLevelSequencePlayer != null)
		{
			DpadLevelSequencePlayer.StopCurrentSequence();
			DpadLevelSequencePlayer.PlaySequencePurely(ExistDpadSkillItem ? "Show" : "Hide");
		}
	}

	private void RefreshSubBattleSkillItems()
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		List<int?> curButtonTypeList = GamepadData.CurButtonTypeList;
		for (int i = 12; i < 16; i++)
		{
			BattleSkillGamepadItem battleSkillGamepadItem = BattleSkillItemList[i];
			if (i >= curButtonTypeList.Count)
			{
				battleSkillGamepadItem.Deactivate();
				continue;
			}
			int? num = curButtonTypeList[i];
			if (!num.HasValue)
			{
				battleSkillGamepadItem.Deactivate();
				continue;
			}
			SkillButtonData skillButtonDataByButton = instance.GetSkillButtonDataByButton((ESkillButtonType)num.Value);
			if (skillButtonDataByButton == null)
			{
				BehaviorButtonData behaviorButtonDataByButton = instance.GetBehaviorButtonDataByButton((EBehaviorType)num.Value);
				if (behaviorButtonDataByButton != null)
				{
					battleSkillGamepadItem.RefreshByBehaviorButtonData(behaviorButtonDataByButton);
				}
				else
				{
					battleSkillGamepadItem.Deactivate();
				}
			}
			else if (skillButtonDataByButton.GetSkillId() == 0)
			{
				battleSkillGamepadItem.Deactivate();
			}
			else
			{
				battleSkillGamepadItem.Refresh(skillButtonDataByButton);
			}
		}
	}

	private void DeactivateAllBattleSkillItems()
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.Deactivate();
		}
	}

	[AsyncStateMachine(typeof(_003CNewAllBattleSkillItems_003Ed__40))]
	public UniTask NewAllBattleSkillItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllBattleSkillItems_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllBattleSkillItems_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewCombineItem_003Ed__41))]
	private UniTask NewCombineItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewCombineItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewCombineItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewDpadItem_003Ed__42))]
	private UniTask NewDpadItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDpadItem_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDpadItem_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewRouletteItem_003Ed__43))]
	private UniTask NewRouletteItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewRouletteItem_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewRouletteItem_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewDivingItem_003Ed__44))]
	private UniTask NewDivingItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewDivingItem_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewDivingItem_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewBattleSkillItem_003Ed__45))]
	private UniTask<BattleSkillGamepadItem> NewBattleSkillItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewBattleSkillItem_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleSkillGamepadItem>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.inputIndex = inputIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewBattleSkillItem_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BattleSkillGamepadItem? GetBattleSkillItem(int inputIndex)
	{
		if (inputIndex < 0 || inputIndex >= BattleSkillItemList.Count)
		{
			return null;
		}
		return BattleSkillItemList[inputIndex];
	}

	public BattleSkillGamepadItem? GetBattleSkillItemByButtonType(int buttonType)
	{
		int num = SkillButtonUiModel.Instance.GamepadData.CurButtonTypeList.IndexOf(buttonType);
		if (num < 0)
		{
			return null;
		}
		return GetBattleSkillItem(num);
	}

	private BattleSkillGamepadItem? GetSwitchBattleSkillItemByButtonType(int buttonType)
	{
		if (buttonType != 7)
		{
			return null;
		}
		SkillButtonUiGamepadDataBase? gamepadData = GamepadData;
		if (gamepadData == null || !gamepadData.SwitchInteractData.IsSwitchInteractOpen)
		{
			return null;
		}
		return GetBattleSkillItemByButtonType(104);
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason refreshReason)
	{
		RefreshAllBattleSkillItems();
	}

	private void OnSkillButtonDataClear()
	{
		DeactivateAllBattleSkillItems();
	}

	private void OnSkillButtonIndexRefresh()
	{
		if (GamepadData.RefreshButtonData())
		{
			RefreshAllBattleSkillItems();
		}
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		if (Visible)
		{
			BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
			if (battleSkillItemByButtonType?.GetSkillButtonData() != null)
			{
				battleSkillItemByButtonType.RefreshEnable();
			}
			BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
			if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
			{
				switchBattleSkillItemByButtonType.RefreshEnable();
			}
		}
	}

	private void OnSkillButtonVisibleRefresh(ESkillButtonType buttonType)
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
		if (battleSkillItemByButtonType == null)
		{
			GamepadData.RefreshButtonData();
			RefreshAllBattleSkillItems();
			return;
		}
		SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(buttonType);
		if (skillButtonDataByButton != null)
		{
			RefreshMainSkillItemBySkillButtonData(battleSkillItemByButtonType, skillButtonDataByButton);
		}
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType != null)
		{
			if (switchBattleSkillItemByButtonType.SrcBehaviorButtonData != null)
			{
				switchBattleSkillItemByButtonType.RefreshByBehaviorButtonData(switchBattleSkillItemByButtonType.SrcBehaviorButtonData);
			}
			else if (switchBattleSkillItemByButtonType.BehaviorButtonData != null)
			{
				switchBattleSkillItemByButtonType.RefreshByBehaviorButtonData(switchBattleSkillItemByButtonType.BehaviorButtonData);
			}
		}
	}

	private void OnSkillButtonDynamicEffectRefresh(ESkillButtonType buttonType)
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
		if (battleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshDynamicEffect();
		}
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			switchBattleSkillItemByButtonType.RefreshDynamicEffect();
		}
	}

	private void OnSkillButtonCustomRefresh(ESkillButtonType buttonType, int from = -1, int param = 0)
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
		if (battleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			battleSkillItemByButtonType.RefreshCustomHdData(from, param);
		}
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			switchBattleSkillItemByButtonType.RefreshCustomHdData(from, param);
		}
	}

	private void OnSkillButtonSkillIdRefresh(ESkillButtonType buttonType)
	{
		SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(buttonType);
		if (skillButtonDataByButton != null)
		{
			GetBattleSkillItemByButtonType((int)buttonType)?.Refresh(skillButtonDataByButton);
			BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
			if (switchBattleSkillItemByButtonType?.SrcBehaviorButtonData != null)
			{
				switchBattleSkillItemByButtonType.RefreshByBehaviorButtonData(switchBattleSkillItemByButtonType.SrcBehaviorButtonData);
			}
			else if (switchBattleSkillItemByButtonType?.BehaviorButtonData != null)
			{
				switchBattleSkillItemByButtonType.RefreshByBehaviorButtonData(switchBattleSkillItemByButtonType.BehaviorButtonData);
			}
		}
	}

	private void OnSkillButtonAttributeRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshAttribute();
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			switchBattleSkillItemByButtonType.RefreshAttribute();
		}
	}

	private void OnSkillButtonIconPathRefresh(ESkillButtonType buttonType)
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
		if (battleSkillItemByButtonType != null)
		{
			battleSkillItemByButtonType.RefreshSkillIcon();
			battleSkillItemByButtonType.RefreshSkillName();
		}
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			switchBattleSkillItemByButtonType.RefreshSkillIcon();
			switchBattleSkillItemByButtonType.RefreshSkillName();
		}
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshSkillCoolDown();
		BattleSkillGamepadItem switchBattleSkillItemByButtonType = GetSwitchBattleSkillItemByButtonType((int)buttonType);
		if (switchBattleSkillItemByButtonType?.GetSkillButtonData() != null)
		{
			switchBattleSkillItemByButtonType.RefreshSkillCoolDown();
		}
	}

	private void OnPauseGame(int flag)
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.PauseGame(flag);
		}
	}

	private void OnBehaviorButtonEnableRefresh(EBehaviorType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshEnable();
	}

	private void OnBehaviorButtonVisibleRefresh(EBehaviorType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshVisible();
	}

	private void OnBehaviorButtonSkillIdRefresh(EBehaviorType buttonType)
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType((int)buttonType);
		if (battleSkillItemByButtonType?.BehaviorButtonData != null)
		{
			battleSkillItemByButtonType.RefreshByBehaviorButtonData(battleSkillItemByButtonType.BehaviorButtonData);
		}
	}

	private void OnBehaviorButtonIconPathRefresh(EBehaviorType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshSkillIcon();
	}

	private void OnBehaviorButtonDynamicEffectRefresh(EBehaviorType buttonType)
	{
		GetBattleSkillItemByButtonType((int)buttonType)?.RefreshDynamicEffect();
	}

	private void OnChangedTimeScale()
	{
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.RefreshTimeDilation();
		}
	}

	private void OnCharSkillCdPauseStateChanged(bool b)
	{
		OnChangedTimeScale();
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad())
		{
			SetVisible(EBattleUiVisibleReason.Gamepad, bVisible: true);
			RefreshAllBattleSkillItems();
		}
		else
		{
			SetVisible(EBattleUiVisibleReason.Gamepad, bVisible: false);
			GamepadData?.ClearInputAxis();
		}
	}

	private void OnInputCombineButton(bool isPress)
	{
		RefreshAllBattleSkillItems();
		RefreshCombineItem();
		PlayCombineItemAnim(isPress);
		RefreshRouletteItem();
		RefreshMechaDpadKeyItemEnable();
	}

	private void OnInputMotorcycleCombineButton(bool isPress)
	{
		RefreshAllBattleSkillItems();
		RefreshCombineItem();
		PlayCombineItemAnim(isPress);
		RefreshRouletteItem();
		RefreshDpadKeyItemEnable();
	}

	private void RefreshCombineItem()
	{
		CombineItem?.SetVisible(!GamepadData.GetIsPressCombineButton());
	}

	private void RefreshRouletteItem()
	{
		RouletteItem?.RefreshVisible();
	}

	private void PlayCombineItemAnim(bool isPress)
	{
		if (OnlyReplayFeedback)
		{
			return;
		}
		if (isPress)
		{
			for (int i = 0; i < 4; i++)
			{
				if (GamepadData.MainSkillCombineButtonTypeList[i] != 0)
				{
					BattleSkillItemList[i].PlayPressCombineButtonSeq();
				}
			}
			for (int j = 8; j < 12; j++)
			{
				int num = ((j < GamepadData.DpadSkillCombineButtonTypeList.Length) ? GamepadData.DpadSkillCombineButtonTypeList[j] : 0);
				int num2 = ((j < GamepadData.DpadSkillButtonTypeList.Length) ? GamepadData.DpadSkillButtonTypeList[j] : 0);
				if (num != num2)
				{
					((j < BattleSkillItemList.Count) ? BattleSkillItemList[j] : null)?.PlayPressCombineButtonSeq();
				}
			}
			TweenAnimPlayer.StopTweenAnim(21);
			TweenAnimPlayer.PlayTweenAnim(22);
		}
		else
		{
			for (int k = 0; k < 4; k++)
			{
				BattleSkillItemList[k].PlayReleaseCombineButtonSeq();
			}
			TweenAnimPlayer.StopTweenAnim(22);
			TweenAnimPlayer.PlayTweenAnim(21);
		}
	}

	private void OnChatScrollViewVisibleChanged()
	{
		RefreshDpadPosition();
	}

	private void RefreshDpadPosition()
	{
		if (BattleUiModel.Instance.ChatScrollViewVisible)
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetAnchorOffsetX(593f);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(10);
			if (item2 != null)
			{
				item2.SetAnchorOffsetX(393f);
			}
		}
	}

	private void OnSwitchInteractStateChanged()
	{
		switch (GamepadData.SwitchInteractData.State)
		{
		case EGamepadSwitchInteractState.Explore:
		{
			BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(104);
			if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.BehaviorButtonData != null)
			{
				battleSkillItemByButtonType.RefreshByBehaviorButtonData(battleSkillItemByButtonType.BehaviorButtonData);
			}
			RefreshExploreSkillItem();
			break;
		}
		case EGamepadSwitchInteractState.Interact:
		{
			BattleSkillGamepadItem battleSkillItemByButtonType2 = GetBattleSkillItemByButtonType(104);
			if (battleSkillItemByButtonType2 != null && battleSkillItemByButtonType2.SrcBehaviorButtonData != null)
			{
				battleSkillItemByButtonType2.RefreshByBehaviorButtonData(battleSkillItemByButtonType2.SrcBehaviorButtonData);
			}
			RefreshExploreSkillItem();
			break;
		}
		case EGamepadSwitchInteractState.Switching:
			GetBattleSkillItemByButtonType(104)?.PlaySwitchCd();
			break;
		}
	}

	private void RefreshExploreSkillItem()
	{
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(7);
		if (battleSkillItemByButtonType != null && battleSkillItemByButtonType.IsSecondButton)
		{
			SkillButtonData skillButtonDataByButton = SkillButtonUiModel.Instance.GetSkillButtonDataByButton(ESkillButtonType.幻象1);
			RefreshMainSkillItemBySkillButtonData(battleSkillItemByButtonType, skillButtonDataByButton);
		}
	}

	private void OnGamepadDataChanged()
	{
		InputDistributeController.Instance.UnBindActions(GamepadData.GetAllActionNameList(), OnInputAction);
		InputDistributeController.Instance.UnBindAxes(GamepadData.GetAllAxisNameList(), OnInputAxis);
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Motorcycle)
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnInputMotorcycleCombineButton));
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnInputCombineButton));
		}
		GamepadData = SkillButtonUiModel.Instance.GamepadData;
		RefreshGamepadData();
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.GamepadData = GamepadData;
		}
		RefreshDpadKeyItemEnable();
		AxisInputCacheMap.Clear();
		InputDistributeController.Instance.BindActions(GamepadData.GetAllActionNameList(), OnInputAction);
		InputDistributeController.Instance.BindAxes(GamepadData.GetAllAxisNameList(), OnInputAxis);
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Motorcycle)
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnInputMotorcycleCombineButton);
		}
		else
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnInputCombineButton);
		}
	}

	private void OnReplayStateChanged(bool isReplaying)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(isReplaying ? 0.75f : 1f);
		}
		OnlyReplayFeedback = isReplaying;
		AxisInputCacheMap.Clear();
		foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
		{
			battleSkillItem.SetInputFeedbackOnly(isReplaying);
			if (isReplaying)
			{
				battleSkillItem.PlayReleaseCombineButtonSeq();
			}
		}
	}

	private void OnReplayInput(string actionName, bool isPressed)
	{
		if (actionName == "手柄主攻击")
		{
			return;
		}
		if (!isPressed)
		{
			foreach (BattleSkillGamepadItem battleSkillItem in BattleSkillItemList)
			{
				battleSkillItem.SetInputFeedback(actionName, isPressed: false);
			}
			return;
		}
		if (!IsEnable || !Visible)
		{
			return;
		}
		string actionName2 = actionName;
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Normal && actionName == "攻击")
		{
			actionName2 = "手柄主攻击";
		}
		BattleSkillGamepadItem inputActionSkillItem = GetInputActionSkillItem(actionName2, out var forcePlayClickEffect);
		if (inputActionSkillItem != null && inputActionSkillItem.IsShowOrShowing)
		{
			if (((inputActionSkillItem.BehaviorButtonData != null) | forcePlayClickEffect) || inputActionSkillItem.GetSkillButtonData()?.GetActionName() != actionName)
			{
				inputActionSkillItem.OnInputAction(forcePlayClickEffect);
			}
			else
			{
				inputActionSkillItem.SetInputFeedback(actionName, isPressed: true);
			}
		}
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!OnlyReplayFeedback && actionType == InputDistributeDefine.EActionType.Press)
		{
			BattleSkillGamepadItem inputActionSkillItem = GetInputActionSkillItem(actionName, out var forcePlayClickEffect);
			if (ShouldPlayInputActionFeedback(inputActionSkillItem, actionName, forcePlayClickEffect))
			{
				inputActionSkillItem?.OnInputAction(forcePlayClickEffect);
			}
		}
	}

	private bool ShouldPlayInputActionFeedback(BattleSkillGamepadItem? skillItem, string actionName, bool forcePlayClickEffect)
	{
		if (skillItem == null)
		{
			return false;
		}
		if (skillItem.BehaviorButtonData != null)
		{
			return true;
		}
		SkillButtonData skillButtonData = skillItem.GetSkillButtonData();
		if (skillButtonData == null)
		{
			return false;
		}
		string actionName2 = skillButtonData.GetActionName();
		if (actionName2 == actionName)
		{
			return true;
		}
		if (actionName2 == "攻击")
		{
			if (!(actionName == "手柄主攻击"))
			{
				return actionName == "手柄副攻击";
			}
			return true;
		}
		return false;
	}

	private BattleSkillGamepadItem? GetInputActionSkillItem(string actionName, out bool forcePlayClickEffect)
	{
		forcePlayClickEffect = false;
		if (GamepadData.GamepadDataType == ESkillButtonGamepadDataType.Normal)
		{
			int buttonType;
			switch (actionName)
			{
			case "攻击":
				return null;
			case "手柄主攻击":
				buttonType = 4;
				break;
			case "手柄副攻击":
				if (!GamepadData.IsAim())
				{
					return null;
				}
				buttonType = 11;
				forcePlayClickEffect = true;
				break;
			default:
				buttonType = GamepadData.GetButtonTypeByActionName(actionName);
				break;
			}
			return GetBattleSkillItemByButtonType(buttonType);
		}
		return GetBattleSkillItemByButtonType(GamepadData.GetButtonTypeByActionName(actionName));
	}

	private void OnInputAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		if (OnlyReplayFeedback)
		{
			return;
		}
		if (value == 0f)
		{
			AxisInputCacheMap[axisName] = value;
			return;
		}
		float valueOrDefault = AxisInputCacheMap.GetValueOrDefault(axisName, 0f);
		if ((!(valueOrDefault > 0f) || !(value > 0f)) && (!(valueOrDefault < 0f) || !(value < 0f)))
		{
			AxisInputCacheMap[axisName] = value;
			int buttonTypeByAxisName = GamepadData.GetButtonTypeByAxisName(axisName, value);
			GetBattleSkillItemByButtonType(buttonTypeByAxisName)?.OnInputAction();
		}
	}

	private void OnInputMoveForward(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad())
		{
			GamepadData.CacheInputAxis(in EInputAxis.MoveForward, value);
		}
	}

	private void OnInputMoveRight(string axisName, float value, InputIdentification inputIdentification)
	{
		if (Info.Instance.IsInGamepad())
		{
			GamepadData.CacheInputAxis(in EInputAxis.MoveRight, value);
		}
	}

	private void OnViewDone(EUiViewName viewName, UiViewBase uiViewBase)
	{
		if (!(viewName != EUiViewName.InteractionHintView))
		{
			RefreshInteractButton();
		}
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (!(viewName != EUiViewName.InteractionHintView))
		{
			RefreshInteractButton();
		}
	}

	private void RefreshInteractButton()
	{
		GamepadData.RefreshInteractBehaviorData();
		BattleSkillGamepadItem battleSkillItemByButtonType = GetBattleSkillItemByButtonType(104);
		if (battleSkillItemByButtonType != null)
		{
			if (!battleSkillItemByButtonType.IsMainButton)
			{
				battleSkillItemByButtonType.RefreshVisible();
			}
			battleSkillItemByButtonType.RefreshEnable();
		}
	}

	private void InitLevelSequencePlayer()
	{
		TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		TweenAnimPlayer.InitTweenAnim(21, GetItem(21));
		TweenAnimPlayer.InitTweenAnim(22, GetItem(22));
		DpadLevelSequencePlayer = new LevelSequencePlayer(GetItem(10));
	}

	public void RefreshDpadKeyItemEnable()
	{
		SkillButtonUiGamepadDataBase? gamepadData = GamepadData;
		if (gamepadData == null || gamepadData.GamepadDataType != ESkillButtonGamepadDataType.Motorcycle)
		{
			for (int i = 0; i < 4; i++)
			{
				DpadItem.SetArrowEnable(i, bEnable: true);
			}
		}
		else if (GamepadData is SkillButtonUiMotorcycleGamepadData skillButtonUiMotorcycleGamepadData && skillButtonUiMotorcycleGamepadData.GetIsPressCombineButton())
		{
			for (int j = 0; j < 4; j++)
			{
				string item = skillButtonUiMotorcycleGamepadData.ButtonKeyList[j + 4];
				if (skillButtonUiMotorcycleGamepadData.MusicSubKeyList.Contains(item))
				{
					DpadItem.SetArrowEnable(j, bEnable: false);
				}
				else
				{
					DpadItem.SetArrowEnable(j, bEnable: true);
				}
			}
		}
		else
		{
			for (int k = 0; k < 4; k++)
			{
				DpadItem.SetArrowEnable(k, bEnable: true);
			}
		}
	}

	public void RefreshMechaDpadKeyItemEnable()
	{
		if (GamepadData is SkillButtonUiGamepadData { IsMechaRole: not false } skillButtonUiGamepadData)
		{
			if (skillButtonUiGamepadData.GetIsPressCombineButton())
			{
				for (int i = 0; i < 4; i++)
				{
					string item = skillButtonUiGamepadData.ButtonKeyList[i + 4];
					if (skillButtonUiGamepadData.MusicSubKeyList.Contains(item))
					{
						DpadItem.SetArrowEnable(i, bEnable: false);
					}
					else
					{
						DpadItem.SetArrowEnable(i, bEnable: true);
					}
				}
			}
			else
			{
				for (int j = 0; j < 4; j++)
				{
					DpadItem.SetArrowEnable(j, bEnable: true);
				}
			}
		}
		else
		{
			for (int k = 0; k < 4; k++)
			{
				DpadItem.SetArrowEnable(k, bEnable: true);
			}
		}
	}
}
