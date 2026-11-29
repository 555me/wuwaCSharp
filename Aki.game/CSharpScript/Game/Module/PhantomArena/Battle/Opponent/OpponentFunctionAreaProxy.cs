using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;
using CSharpScript.Game.Module.PhantomArena.Battle.Canvas;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Card.Logic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Opponent;

public abstract class OpponentFunctionAreaProxy : IPhantomCardProxy, IPhantomCardProxyBase, IAreaCanvas
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddCardByCardData_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhantomArenaCard> _003C_003Et__builder;

		public PhantomCardData cardData;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private PhantomArenaCard _003Ccard_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			PhantomArenaCard result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ccard_003E5__2 = new PhantomArenaCard();
					_003Ccard_003E5__2.RegisterCardLogic(PhantomArenaLogicFactory.CreateLogic(_003Ccard_003E5__2, cardData.GetCardType(), opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy));
					_003Ccard_003E5__2.SetCardProxy(opponentFunctionAreaProxy);
					UUIItem dragRootItem = opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy.GetDragRootItem();
					UniTask val = _003Ccard_003E5__2.InitializePhantomArenaCard(cardData, dragRootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddCardByCardData_003Ed__18>(ref val2, ref this);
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
				if (opponentFunctionAreaProxy.IsNeedPreload)
				{
					PhantomArenaAssetManager.PreloadPhantomArenaAssetByCardConfigId(_003Ccard_003E5__2.Data.ConfigId);
				}
				result = _003Ccard_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccard_003E5__2 = null;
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
	private struct _003CAddCardById_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhantomArenaCard> _003C_003Et__builder;

		public int cardId;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private PhantomArenaCard _003Ccard_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			PhantomArenaCard result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PhantomCardData battleCardByCardId = PhantomArenaBattleModel.Instance.OpponentData.GetBattleCardByCardId(cardId);
					_003Ccard_003E5__2 = new PhantomArenaCard();
					_003Ccard_003E5__2.RegisterCardLogic(PhantomArenaLogicFactory.CreateLogic(_003Ccard_003E5__2, battleCardByCardId.GetCardType(), opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy));
					_003Ccard_003E5__2.SetCardProxy(opponentFunctionAreaProxy);
					UUIItem dragRootItem = opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy.GetDragRootItem();
					UniTask val = _003Ccard_003E5__2.InitializePhantomArenaCard(battleCardByCardId, dragRootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddCardById_003Ed__16>(ref val2, ref this);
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
				if (opponentFunctionAreaProxy.IsNeedPreload)
				{
					PhantomArenaAssetManager.PreloadPhantomArenaAssetByCardConfigId(_003Ccard_003E5__2.Data.ConfigId);
				}
				result = _003Ccard_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccard_003E5__2 = null;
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
	private struct _003CAddFightCardById_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PhantomArenaCard> _003C_003Et__builder;

		public int cardId;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private PhantomArenaCard _003Ccard_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			PhantomArenaCard result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PhantomCardData battleCardByCardId = PhantomArenaBattleModel.Instance.OpponentData.GetBattleCardByCardId(cardId);
					_003Ccard_003E5__2 = new PhantomArenaCard();
					_003Ccard_003E5__2.RegisterCardLogic(PhantomArenaLogicFactory.CreateLogic(_003Ccard_003E5__2, battleCardByCardId.GetCardType(), opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy));
					_003Ccard_003E5__2.SetCardProxy(opponentFunctionAreaProxy);
					UUIItem cardAttachItem = opponentFunctionAreaProxy.GetCardAttachItem();
					UniTask val = _003Ccard_003E5__2.InitializePhantomArenaCard(battleCardByCardId, cardAttachItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddFightCardById_003Ed__17>(ref val2, ref this);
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
				if (opponentFunctionAreaProxy.IsNeedPreload)
				{
					PhantomArenaAssetManager.PreloadPhantomArenaAssetByCardConfigId(_003Ccard_003E5__2.Data.ConfigId);
				}
				result = _003Ccard_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccard_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccard_003E5__2 = null;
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
	private struct _003CChangeCard_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				opponentFunctionAreaProxy.Card = card;
				if (opponentFunctionAreaProxy.Card != null)
				{
					UniTask val2 = opponentFunctionAreaProxy.PlayChangeCardTween(opponentFunctionAreaProxy.Card.GetOriginalItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeCard_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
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
	private struct _003CDestroyCard_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (opponentFunctionAreaProxy.Card != null)
				{
					if (opponentFunctionAreaProxy.IsNeedPreload)
					{
						PhantomArenaAssetManager.RemovePhantomArenaAssetByCardConfigId(opponentFunctionAreaProxy.Card.Data.ConfigId);
					}
					val = opponentFunctionAreaProxy.Card.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyCard_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				goto end_IL_000e;
				IL_0094:
				val.GetResult();
				opponentFunctionAreaProxy.Card = null;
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
	private struct _003CDissolveCard_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (opponentFunctionAreaProxy.Card != null)
				{
					if (opponentFunctionAreaProxy.IsNeedPreload)
					{
						PhantomArenaAssetManager.RemovePhantomArenaAssetByCardConfigId(opponentFunctionAreaProxy.Card.Data.ConfigId);
					}
					UniTask val2 = opponentFunctionAreaProxy.Card.Dissolve();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDissolveCard_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				goto end_IL_000e;
				IL_0094:
				val.GetResult();
				opponentFunctionAreaProxy.Card = null;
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
	private struct _003CPlayBackToRecycleTween_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Expected Obj, but got Unknown
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					OpponentFunctionAreaProxy opponentFunctionAreaProxy2 = _003C_003E4__this;
					UUIItem rootItem = opponentFunctionAreaProxy.ParentArea.ParentArea.ViewProxy.CardRecycle.GetRootItem();
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							opponentFunctionAreaProxy2.Card?.SetUiParent(opponentFunctionAreaProxy2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_002a: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.Forget(UniTaskExtension.Finally(opponentFunctionAreaProxy2.DissolveCard(), (Action)(() =>
							{
								completePromise.SetResult();
							})));
						},
						LocationCurveX = opponentFunctionAreaProxy.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = opponentFunctionAreaProxy.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					opponentFunctionAreaProxy.Card?.PlayLocationByItem(opponentFunctionAreaProxy.GetCardAttachItem(), rootItem, data);
					opponentFunctionAreaProxy.Card?.PlaySequenceWithoutStop("DragUpHandtoTable");
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBackToRecycleTween_003Ed__26>(ref val, ref this);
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
	private struct _003CPlayChangeCardTween_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		public UUIItem fromItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					OpponentFunctionAreaProxy opponentFunctionAreaProxy2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							opponentFunctionAreaProxy2.Card?.SetUiParent(opponentFunctionAreaProxy2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_004d: Unknown result type (might be due to invalid IL or missing references)
							//IL_0071: Unknown result type (might be due to invalid IL or missing references)
							opponentFunctionAreaProxy2.Card?.SetUiParent(opponentFunctionAreaProxy2.GetCardAttachItem(), reset: true);
							opponentFunctionAreaProxy2.Card?.StopSequence("DragUpTabletoHand");
							UniTaskExtensions.Forget(UniTaskExtension.Finally(opponentFunctionAreaProxy2.Card.PlaySequenceAsync("PutDownHandtoTable"), (Action)(() =>
							{
								completePromise.SetResult();
							})));
							opponentFunctionAreaProxy2.Card?.PlaySpineAnimAndEffect(ECardSpineAnimation.Start.ToString(), isLoop: false);
						},
						LocationCurveX = opponentFunctionAreaProxy.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = opponentFunctionAreaProxy.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					opponentFunctionAreaProxy.Card?.PlayLocationByItem(fromItem, opponentFunctionAreaProxy.GetCardAttachItem(), data);
					opponentFunctionAreaProxy.Card?.PlaySequenceWithoutStop("DragUpTabletoHand");
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChangeCardTween_003Ed__25>(ref val, ref this);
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
	private struct _003CPlaySetBattleTween_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		public UUIItem fromItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					OpponentFunctionAreaProxy opponentFunctionAreaProxy2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							opponentFunctionAreaProxy2.Card?.SetActive(visibility: true);
						},
						CompleteCallback = () =>
						{
							//IL_004d: Unknown result type (might be due to invalid IL or missing references)
							//IL_0071: Unknown result type (might be due to invalid IL or missing references)
							opponentFunctionAreaProxy2.Card?.SetUiParent(opponentFunctionAreaProxy2.GetCardAttachItem(), reset: true);
							opponentFunctionAreaProxy2.Card?.StopSequence("DragUpHandtoTable");
							UniTaskExtensions.Forget(UniTaskExtension.Finally(opponentFunctionAreaProxy2.Card.PlaySequenceAsync("PutDownHandtoTable"), (Action)(() =>
							{
								completePromise.SetResult();
							})));
							opponentFunctionAreaProxy2.Card?.PlaySpineAnimAndEffect(ECardSpineAnimation.Start.ToString(), isLoop: false);
						},
						LocationCurveX = opponentFunctionAreaProxy.ParentArea.ParentArea.MoveLocationCurve,
						LocationCurveY = opponentFunctionAreaProxy.ParentArea.ParentArea.MoveLocationCurve
					};
					opponentFunctionAreaProxy.Card?.PlayLocationByItem(fromItem, opponentFunctionAreaProxy.GetCardAttachItem(), data);
					opponentFunctionAreaProxy.Card?.PlaySequenceWithoutStop("DragUpHandtoTable");
					opponentFunctionAreaProxy.Card?.PlaySequenceWithoutStop("RotationPlayer");
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySetBattleTween_003Ed__24>(ref val, ref this);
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
	private struct _003CSetCard_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OpponentFunctionAreaProxy _003C_003E4__this;

		public int cardId;

		public UUIItem fromItem;

		private Awaiter<PhantomArenaCard> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OpponentFunctionAreaProxy opponentFunctionAreaProxy = _003C_003E4__this;
			try
			{
				Awaiter<PhantomArenaCard> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				}
				if (opponentFunctionAreaProxy.Card == null)
				{
					val = opponentFunctionAreaProxy.AddCardById(cardId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PhantomArenaCard>, _003CSetCard_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_00f0:
				val2.GetResult();
				goto end_IL_000e;
				IL_0083:
				PhantomArenaCard result = val.GetResult();
				opponentFunctionAreaProxy.Card = result;
				UniTask val3 = opponentFunctionAreaProxy.PlaySetBattleTween(fromItem);
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCard_003Ed__19>(ref val2, ref this);
					return;
				}
				goto IL_00f0;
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

	protected OpponentFunctionArea ParentArea;

	public PhantomArenaCard Card;

	public int Index = -1;

	private ISkillInteractMainUiInteract? UiInteract;

	private bool IsInSkillPoint;

	public bool IsInSkillInteract;

	public PhantomArenaAreaItemBase AreaItem { get; set; }

	public abstract bool IsMonster { get; }

	public abstract bool IsNeedPreload { get; }

	public OpponentFunctionAreaProxy(int index, OpponentFunctionArea area)
	{
		Index = index;
		ParentArea = area;
	}

	public void SetAreaItem(PhantomArenaAreaItemBase areaItem)
	{
		AreaItem = areaItem;
	}

	[AsyncStateMachine(typeof(_003CAddCardById_003Ed__16))]
	protected UniTask<PhantomArenaCard> AddCardById(int cardId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddCardById_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhantomArenaCard>.Create();
		obj._003C_003E4__this = this;
		obj.cardId = cardId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddCardById_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddFightCardById_003Ed__17))]
	protected UniTask<PhantomArenaCard> AddFightCardById(int cardId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddFightCardById_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhantomArenaCard>.Create();
		obj._003C_003E4__this = this;
		obj.cardId = cardId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddFightCardById_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddCardByCardData_003Ed__18))]
	protected UniTask<PhantomArenaCard> AddCardByCardData(PhantomCardData cardData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddCardByCardData_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<PhantomArenaCard>.Create();
		obj._003C_003E4__this = this;
		obj.cardData = cardData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddCardByCardData_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetCard_003Ed__19))]
	public UniTask SetCard(int cardId, UUIItem fromItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCard_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cardId = cardId;
		obj.fromItem = fromItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCard_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeCard_003Ed__20))]
	public UniTask ChangeCard(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeCard_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeCard_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyCard_003Ed__21))]
	public UniTask DestroyCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyCard_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyCard_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDissolveCard_003Ed__22))]
	public UniTask DissolveCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDissolveCard_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDissolveCard_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCardSelectedState(bool value)
	{
		if (Card != null)
		{
			Card.SetSelectedState(value);
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySetBattleTween_003Ed__24))]
	public UniTask PlaySetBattleTween(UUIItem fromItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySetBattleTween_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fromItem = fromItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySetBattleTween_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayChangeCardTween_003Ed__25))]
	public UniTask PlayChangeCardTween(UUIItem fromItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayChangeCardTween_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fromItem = fromItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayChangeCardTween_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayBackToRecycleTween_003Ed__26))]
	public UniTask PlayBackToRecycleTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBackToRecycleTween_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBackToRecycleTween_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UUIItem GetCardAttachItem();

	public void PointerClickCard(int id, EToggleState state)
	{
		if (UiInteract != null)
		{
			bool flag = !IsInSkillPoint;
			if (!UiInteract.ReceiveClickData(ESkillInteractMainUiInteractType.MonsterBattleCard, id, Index, flag))
			{
				Card?.SetToggleState((EToggleState)0, bFireEvent: false);
			}
			else if (flag)
			{
				IsInSkillPoint = true;
				Card?.PlaySequence("Point");
			}
			else
			{
				IsInSkillPoint = false;
				Card?.PlaySequence("PointClose");
			}
		}
		else if (Card != null)
		{
			ParentArea.ParentArea.ViewProxy.ShowCardTips(Card.Data, isCardItemShow: true);
			ParentArea.ParentArea.ViewProxy.SetSelectedCardId(id, EPhantomArenaCardClickFromType.OpponentFunctional);
		}
	}

	public void PointerEnterCard(int id)
	{
	}

	public void PointerDownCard(int id, ULGUIPointerEventData eventData)
	{
	}

	public bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo)
	{
		if (Card == null)
		{
			return false;
		}
		if (!skillTriggerInfo.SelectFightIdList.Contains(Card.Data.FightId))
		{
			return false;
		}
		if (!tagList.Contains(EPhantomArenaInteractTag.OpponentAreaMonster) || !IsMonster)
		{
			return false;
		}
		return true;
	}

	public void HandleSortOrder()
	{
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: true);
			Card.PlayStateSequence("PointStart");
			IsInSkillInteract = true;
		}
	}

	public void CancelSortOrder()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (Card != null)
		{
			Card.OverrideCanvasSortOrder(bActive: false);
			Card.PlayStateSequence("PointClose");
			if ((int)Card.GetToggleState() == 1)
			{
				Card.SetToggleState((EToggleState)0, bFireEvent: false);
			}
			if (IsInSkillPoint)
			{
				Card.PlaySequence("PointClose");
			}
			IsInSkillPoint = false;
			IsInSkillInteract = false;
		}
	}

	public void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract)
	{
		UiInteract = uiInteract;
	}
}
