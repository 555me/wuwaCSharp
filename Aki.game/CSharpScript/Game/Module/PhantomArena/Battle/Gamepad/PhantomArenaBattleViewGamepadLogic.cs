using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.Opponent;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Gamepad;

public class PhantomArenaBattleViewGamepadLogic
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteFunctionalCardToRecycle_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.MoveFunctionalCardToRecycle(card, card.Data.Index, phantomArenaBattleViewGamepadLogic.SlotIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteFunctionalCardToRecycle_003Ed__17>(ref val2, ref this);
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
	private struct _003CExecuteHandCardToRecycle_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.MoveHandCardToRecycle(card, phantomArenaBattleViewGamepadLogic.SlotIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteHandCardToRecycle_003Ed__16>(ref val2, ref this);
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
	private struct _003CMoveBattleCardToFunctional_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				if (phantomArenaBattleViewGamepadLogic.SelectedCard != null && phantomArenaBattleViewGamepadLogic.SelectedCard.Data.Index != -1 && phantomArenaBattleViewGamepadLogic.SlotIndex != index && !phantomArenaBattleViewGamepadLogic.InPutDownTween)
				{
					phantomArenaBattleViewGamepadLogic.SlotIndex = index;
					UniTask val2 = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.BattleCardBeginDragByGamepad(phantomArenaBattleViewGamepadLogic.SelectedCard, phantomArenaBattleViewGamepadLogic.SlotIndex, needDragUpTween: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveBattleCardToFunctional_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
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
	private struct _003CMoveHandCardToFunctional_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				if (phantomArenaBattleViewGamepadLogic.SelectedCard != null && phantomArenaBattleViewGamepadLogic.SelectedCard.Data.Index == -1 && phantomArenaBattleViewGamepadLogic.SlotIndex != index && !phantomArenaBattleViewGamepadLogic.InPutDownTween)
				{
					phantomArenaBattleViewGamepadLogic.SlotIndex = index;
					UniTask val2 = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.HandCardBeginDragByGamepad(phantomArenaBattleViewGamepadLogic.SelectedCard, phantomArenaBattleViewGamepadLogic.SlotIndex, needDragUpTween: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveHandCardToFunctional_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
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
	private struct _003CPutDownCardToFunctional_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0136;
				}
				bool flag = false;
				if (phantomArenaBattleViewGamepadLogic.SelectedCard != null)
				{
					phantomArenaBattleViewGamepadLogic.InPutDownTween = true;
					if (phantomArenaBattleViewGamepadLogic.SelectedCard.Data.Index == -1)
					{
						val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.CardEndDragByHand(phantomArenaBattleViewGamepadLogic.SelectedCard).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPutDownCardToFunctional_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_00b1;
					}
					val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.CardEndDragByFunctional(phantomArenaBattleViewGamepadLogic.SelectedCard, phantomArenaBattleViewGamepadLogic.SelectedCard.Data.Index).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPutDownCardToFunctional_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0136;
				}
				result = flag;
				goto end_IL_000e;
				IL_00b1:
				flag = val.GetResult();
				goto IL_013e;
				IL_013e:
				phantomArenaBattleViewGamepadLogic.ClearSelectedCard();
				phantomArenaBattleViewGamepadLogic.InPutDownTween = false;
				result = flag;
				goto end_IL_000e;
				IL_0136:
				flag = val.GetResult();
				goto IL_013e;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSelectBattleCard_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				if (phantomArenaBattleViewGamepadLogic.Proxy.InCantDragState())
				{
					result = false;
				}
				else
				{
					PhantomArenaAreaProxyBase cardProxyByIndex = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.FunctionalArea.GetCardProxyByIndex(index);
					if (cardProxyByIndex == null || cardProxyByIndex.Card == null)
					{
						result = false;
					}
					else
					{
						if (!cardProxyByIndex.IsInCardTween)
						{
							phantomArenaBattleViewGamepadLogic.CancelOwnBattleShowTipsCard();
							UniTask val2 = phantomArenaBattleViewGamepadLogic.SetSelectedCardByFunctional(cardProxyByIndex.Card, index);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectBattleCard_003Ed__25>(ref val, ref this);
								return;
							}
							goto IL_00cf;
						}
						result = false;
					}
				}
				goto end_IL_000e;
				IL_00cf:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSelectHandCard_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (phantomArenaBattleViewGamepadLogic.Proxy.InCantDragState())
				{
					result = false;
				}
				else
				{
					PhantomArenaHandCardProxy cardProxyByIndex = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.HandArea.GetCardProxyByIndex(index);
					if (cardProxyByIndex == null)
					{
						result = false;
					}
					else
					{
						if (PhantomArenaBattleModel.Instance.CanDragCard(cardProxyByIndex.GetCard().Data.CardId))
						{
							phantomArenaBattleViewGamepadLogic.HandIndex = index;
							UniTask val2 = phantomArenaBattleViewGamepadLogic.SetSelectedCardByHand(cardProxyByIndex.GetCard(), 0);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectHandCard_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_00dc;
						}
						result = false;
					}
				}
				goto end_IL_000e;
				IL_00dc:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSetSelectedCardByFunctional_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public PhantomArenaCard card;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bool needDragUpTween = phantomArenaBattleViewGamepadLogic.SlotIndex == -1;
					phantomArenaBattleViewGamepadLogic.SelectedCard = card;
					phantomArenaBattleViewGamepadLogic.SlotIndex = index;
					UniTask val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.BattleCardBeginDragByGamepad(phantomArenaBattleViewGamepadLogic.SelectedCard, phantomArenaBattleViewGamepadLogic.SlotIndex, needDragUpTween);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSelectedCardByFunctional_003Ed__15>(ref val2, ref this);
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
	private struct _003CSetSelectedCardByHand_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaBattleViewGamepadLogic _003C_003E4__this;

		public PhantomArenaCard card;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaBattleViewGamepadLogic phantomArenaBattleViewGamepadLogic = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bool needDragUpTween = phantomArenaBattleViewGamepadLogic.SlotIndex == -1;
					phantomArenaBattleViewGamepadLogic.SelectedCard = card;
					phantomArenaBattleViewGamepadLogic.SlotIndex = index;
					UniTask val = phantomArenaBattleViewGamepadLogic.Proxy.OwnArea.HandCardBeginDragByGamepad(phantomArenaBattleViewGamepadLogic.SelectedCard, phantomArenaBattleViewGamepadLogic.SlotIndex, needDragUpTween);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSelectedCardByHand_003Ed__14>(ref val2, ref this);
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

	public PhantomArenaCard SelectedCard;

	public int SlotIndex = -1;

	public int HandIndex = -1;

	private bool InPutDownTween;

	public PhantomArenaCard OwnBattleShowTipsCard;

	protected PhantomArenaBattleProxy Proxy;

	public bool IsInHandCardSelectState
	{
		get
		{
			if (SelectedCard != null)
			{
				return SelectedCard.Data.Index == -1;
			}
			return false;
		}
	}

	public bool IsInBattleCardSelectState
	{
		get
		{
			if (SelectedCard != null)
			{
				return SelectedCard.Data.Index != -1;
			}
			return false;
		}
	}

	public bool IsInCardSelectState
	{
		get
		{
			if (!IsInHandCardSelectState)
			{
				return IsInBattleCardSelectState;
			}
			return true;
		}
	}

	public PhantomArenaBattleViewGamepadLogic(PhantomArenaBattleProxy proxy)
	{
		Proxy = proxy;
	}

	private void ClearSelectedCard()
	{
		SelectedCard = null;
		SlotIndex = -1;
		HandIndex = -1;
		Proxy.OwnArea.FunctionalArea.ResetLastProxyIndexByGamepad();
	}

	[AsyncStateMachine(typeof(_003CSetSelectedCardByHand_003Ed__14))]
	private UniTask SetSelectedCardByHand(PhantomArenaCard card, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSelectedCardByHand_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSelectedCardByHand_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetSelectedCardByFunctional_003Ed__15))]
	private UniTask SetSelectedCardByFunctional(PhantomArenaCard card, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSelectedCardByFunctional_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSelectedCardByFunctional_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteHandCardToRecycle_003Ed__16))]
	private UniTask ExecuteHandCardToRecycle(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteHandCardToRecycle_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteHandCardToRecycle_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteFunctionalCardToRecycle_003Ed__17))]
	private UniTask ExecuteFunctionalCardToRecycle(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteFunctionalCardToRecycle_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteFunctionalCardToRecycle_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetOwnBattleShowTipsCard(PhantomArenaCard card)
	{
		if (card == null)
		{
			CancelOwnBattleShowTipsCard();
			return;
		}
		OwnBattleShowTipsCard = card;
		card.SetSelectedStateByGamepad(value: true);
	}

	private void CancelOwnBattleShowTipsCard()
	{
		if (OwnBattleShowTipsCard != null)
		{
			OwnBattleShowTipsCard.SetSelectedStateByGamepad(value: false);
			OwnBattleShowTipsCard = null;
		}
	}

	public void CancelSelectedCard()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedCard != null)
		{
			if (SelectedCard.Data.Index == -1)
			{
				UniTaskExtensions.Forget(Proxy.OwnArea.ResetSelectCardToHand(SelectedCard, SlotIndex));
			}
			else
			{
				UniTaskExtensions.Forget(Proxy.OwnArea.ResetSelectCardToFunctional(SelectedCard, SlotIndex));
			}
			ClearSelectedCard();
		}
	}

	public void ResetGamepadOperation()
	{
		CancelSelectedCard();
		CancelOwnBattleShowTipsCard();
	}

	public void SwitchCardLayoutHoist()
	{
		Proxy.OwnArea.HandArea.SwitchLayoutHoist();
	}

	public void TriggerRecycleCard()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedCard != null)
		{
			if (SelectedCard.Data.Index == -1)
			{
				UniTaskExtensions.Forget(ExecuteHandCardToRecycle(SelectedCard));
				ClearSelectedCard();
			}
			else
			{
				UniTaskExtensions.Forget(ExecuteFunctionalCardToRecycle(SelectedCard));
				ClearSelectedCard();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSelectHandCard_003Ed__24))]
	public UniTask<bool> SelectHandCard(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectHandCard_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectHandCard_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSelectBattleCard_003Ed__25))]
	public UniTask<bool> SelectBattleCard(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectBattleCard_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectBattleCard_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveHandCardToFunctional_003Ed__26))]
	public UniTask MoveHandCardToFunctional(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveHandCardToFunctional_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveHandCardToFunctional_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveBattleCardToFunctional_003Ed__27))]
	public UniTask MoveBattleCardToFunctional(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveBattleCardToFunctional_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveBattleCardToFunctional_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPutDownCardToFunctional_003Ed__28))]
	public UniTask<bool> PutDownCardToFunctional()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPutDownCardToFunctional_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPutDownCardToFunctional_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SwitchHandCardTips(int index)
	{
		PhantomArenaHandCardProxy cardProxyByIndex = Proxy.OwnArea.HandArea.GetCardProxyByIndex(index);
		if (cardProxyByIndex != null)
		{
			Proxy.SwitchCardTips(cardProxyByIndex.GetCard().Data);
		}
	}

	public void SwitchOwnBattleCardTips(int index)
	{
		PhantomArenaAreaProxyBase cardProxyByIndex = Proxy.OwnArea.FunctionalArea.GetCardProxyByIndex(index);
		if (cardProxyByIndex != null && cardProxyByIndex.Card != null)
		{
			bool flag = Proxy.SwitchCardTips(cardProxyByIndex.Card.Data);
			SetOwnBattleShowTipsCard(flag ? cardProxyByIndex.Card : null);
		}
	}

	public void SwitchOpponentBattleCardTips(int index)
	{
		OpponentFunctionAreaProxy cardProxyByIndex = Proxy.OpponentArea.FunctionalArea.GetCardProxyByIndex(index);
		if (cardProxyByIndex != null && cardProxyByIndex.Card != null)
		{
			Proxy.SwitchCardTips(cardProxyByIndex.Card.Data);
		}
	}

	public void HideCardTips()
	{
		Proxy.HideCardTips();
		CancelOwnBattleShowTipsCard();
	}

	public bool IsInSkillInteractByOpponentIndex(int index)
	{
		OpponentFunctionAreaProxy cardProxyByIndex = Proxy.OpponentArea.FunctionalArea.GetCardProxyByIndex(index);
		if (cardProxyByIndex == null || cardProxyByIndex.Card == null)
		{
			return false;
		}
		return cardProxyByIndex.IsInSkillInteract;
	}

	public bool IsInSkillInteractByOwnIndex(int index)
	{
		PhantomArenaAreaProxyBase cardProxyByIndex = Proxy.OwnArea.FunctionalArea.GetCardProxyByIndex(index);
		if (cardProxyByIndex == null)
		{
			return false;
		}
		return (cardProxyByIndex as PhantomArenaAreaMonsterProxy).IsInSkillInteract;
	}
}
