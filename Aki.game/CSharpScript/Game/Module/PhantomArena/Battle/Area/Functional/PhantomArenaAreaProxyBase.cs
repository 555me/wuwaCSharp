using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public abstract class PhantomArenaAreaProxyBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeCard_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard card;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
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
						goto IL_0108;
					}
					card.SetCardProxy(phantomArenaAreaProxyBase.GetCardProxy());
					phantomArenaAreaProxyBase.Card = card;
					phantomArenaAreaProxyBase.AreaItem.Refresh(card);
					val2 = phantomArenaAreaProxyBase.Card.RefreshSelfAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeCard_003Ed__19>(ref val, ref this);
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
				val2 = phantomArenaAreaProxyBase.PlayChangeCardTween(card.GetRootItem());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeCard_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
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
	private struct _003CDissolveByLibrary_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaAreaProxyBase.Card?.PlayStateSequence("SeleClose");
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaAreaProxyBase.Card?.Dissolve() ?? UniTask.CompletedTask,
						phantomArenaAreaProxyBase.SetCard(null)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDissolveByLibrary_003Ed__20>(ref val2, ref this);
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
	private struct _003CHandleCardSetting_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		public PhantomArenaCard card;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = phantomArenaAreaProxyBase.OnHandleCardSetting(card).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleCardSetting_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CPlayCardToLibraryTween_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					phantomArenaAreaProxyBase.IsInCardTween = true;
					UUIItem ownCardLibraryItem = phantomArenaAreaProxyBase.ParentArea.ParentArea.ViewProxy.GetOwnCardLibraryItem();
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_002a: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(phantomArenaAreaProxyBase2.DissolveByLibrary(), (Action)(() =>
							{
								phantomArenaAreaProxyBase2.IsInCardTween = false;
								completePromise.SetResult();
							})));
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(phantomArenaAreaProxyBase.Card.GetOriginalItem(), ownCardLibraryItem, data);
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCardToLibraryTween_003Ed__35>(ref val, ref this);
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
	private struct _003CPlayChangeCardTween_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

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
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_0052: Unknown result type (might be due to invalid IL or missing references)
							//IL_0076: Unknown result type (might be due to invalid IL or missing references)
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.GetCardRootItem(), reset: true);
							phantomArenaAreaProxyBase2.Card?.StopSequence("DragUpTabletoHand");
							PhantomArenaCard? card = phantomArenaAreaProxyBase2.Card;
							if (card != null)
							{
								UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(card.PlaySequenceAsync("PutDownHandtoTable"), (Action)(() =>
								{
									completePromise.SetResult();
								})));
							}
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(fromItem, phantomArenaAreaProxyBase.GetCardRootItem(), data);
					phantomArenaAreaProxyBase.Card?.PlaySequenceWithoutStop("DragUpTabletoHand");
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChangeCardTween_003Ed__31>(ref val, ref this);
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
	private struct _003CPlayFunctionalCardToFunctionalTopTween_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		public UUIItem toItem;

		public bool needDragUpTween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							completePromise.SetResult();
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(phantomArenaAreaProxyBase.Card.GetOriginalItem(), toItem, data);
					if (needDragUpTween)
					{
						phantomArenaAreaProxyBase.Card?.PlayStateSequence("SeleStart");
						phantomArenaAreaProxyBase.Card?.PlaySequenceWithoutStop("DragUpTabletoHand");
					}
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFunctionalCardToFunctionalTopTween_003Ed__33>(ref val, ref this);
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
	private struct _003CPlayFunctionalCardToRecycleTween_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected Obj, but got Unknown
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					phantomArenaAreaProxyBase.IsInCardTween = true;
					UUIItem rootItem = phantomArenaAreaProxyBase.ParentArea.ParentArea.ViewProxy.CardRecycle.GetRootItem();
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_002a: Unknown result type (might be due to invalid IL or missing references)
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(phantomArenaAreaProxyBase2.DissolveByLibrary(), (Action)(() =>
							{
								phantomArenaAreaProxyBase2.IsInCardTween = false;
								completePromise.SetResult();
							})));
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(phantomArenaAreaProxyBase.Card.GetOriginalItem(), rootItem, data);
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFunctionalCardToRecycleTween_003Ed__34>(ref val, ref this);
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
	private struct _003CPlayResetPositionTween_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						CompleteCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.GetCardRootItem(), reset: true);
							phantomArenaAreaProxyBase2.Card?.PlayStateSequence("SeleClose");
							completePromise.SetResult();
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(phantomArenaAreaProxyBase.Card.GetOriginalItem(), phantomArenaAreaProxyBase.GetCardRootItem(), data);
					phantomArenaAreaProxyBase.Card?.PlaySequence("DragUpTabletoHand", isReverse: true);
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayResetPositionTween_003Ed__30>(ref val, ref this);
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
	private struct _003CPlaySetCardTween_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaAreaProxyBase phantomArenaAreaProxyBase2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.ParentArea.ParentArea.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							//IL_0052: Unknown result type (might be due to invalid IL or missing references)
							//IL_0076: Unknown result type (might be due to invalid IL or missing references)
							phantomArenaAreaProxyBase2.Card?.SetUiParent(phantomArenaAreaProxyBase2.GetCardRootItem(), reset: true);
							phantomArenaAreaProxyBase2.Card?.StopSequence("DragUpTabletoHand");
							PhantomArenaCard? card = phantomArenaAreaProxyBase2.Card;
							if (card != null)
							{
								UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(card.PlaySequenceAsync("PutDownHandtoTable"), (Action)(() =>
								{
									completePromise.SetResult();
								})));
							}
						},
						LocationCurveX = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						LocationCurveY = phantomArenaAreaProxyBase.ParentArea.ParentArea.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaAreaProxyBase.Card?.PlayLocationByItem(phantomArenaAreaProxyBase.Card.GetOriginalItem(), phantomArenaAreaProxyBase.GetCardRootItem(), data);
					phantomArenaAreaProxyBase.Card?.PlaySequenceWithoutStop("DragUpHandtoTable");
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySetCardTween_003Ed__32>(ref val, ref this);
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
	private struct _003CSetCard_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCard card;

		public PhantomArenaAreaProxyBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaAreaProxyBase phantomArenaAreaProxyBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (card != null)
					{
						card.SetCardProxy(phantomArenaAreaProxyBase.GetCardProxy());
						card.SetSelectedState(value: false);
						phantomArenaAreaProxyBase.SetCardResetPosition(card);
					}
					phantomArenaAreaProxyBase.Card = card;
					phantomArenaAreaProxyBase.AreaItem.Refresh(card);
					if (phantomArenaAreaProxyBase.Card == null)
					{
						goto IL_00ca;
					}
					UniTask val = phantomArenaAreaProxyBase.Card.RefreshSelfAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCard_003Ed__18>(ref val2, ref this);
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
				goto IL_00ca;
				IL_00ca:
				EventSystem.Instance.Emit(EEventName.OnPhantomArenaBattleCardNumChange);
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

	public int Index = -1;

	public PhantomArenaCard? Card;

	public PhantomArenaFunctionalArea ParentArea;

	protected EPhantomCardSettingFailReason SettingFailReason = EPhantomCardSettingFailReason.None;

	public bool IsInCardTween;

	public double Distance { get; set; }

	public PhantomArenaAreaItemBase AreaItem { get; set; }

	public abstract EPhantomArenaCardAreaType AreaType { get; }

	public PhantomArenaAreaProxyBase(int index, PhantomArenaFunctionalArea area)
	{
		Distance = 99999.0;
		Index = index;
		ParentArea = area;
	}

	protected void SetCardResetPosition(PhantomArenaCard card)
	{
		card.SetUiParent(GetCardRootItem(), reset: true);
		card.PlayStateSequence("SeleClose");
	}

	protected void DestroyCard()
	{
		if (Card != null)
		{
			Log.Instance.Info((ELogModule)272, (ELogAuthor)10, "Card Destroy", default(ReadOnlySpan<(string, object)>));
			Card.Destroy();
			Card = null;
		}
	}

	public void SetAreaItem(PhantomArenaAreaItemBase areaItem)
	{
		AreaItem = areaItem;
		AreaItem.SetProxy(this);
	}

	public IPhantomCardProxyBase? GetCardProxy()
	{
		return this as IPhantomCardProxyBase;
	}

	[AsyncStateMachine(typeof(_003CSetCard_003Ed__18))]
	public virtual UniTask SetCard(PhantomArenaCard? card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCard_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCard_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChangeCard_003Ed__19))]
	public UniTask ChangeCard(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeCard_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeCard_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDissolveByLibrary_003Ed__20))]
	public UniTask DissolveByLibrary()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDissolveByLibrary_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDissolveByLibrary_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsCanSettingCard(PhantomArenaCard card)
	{
		if (!CheckSettingCardCondition(card))
		{
			return false;
		}
		return IsCardNearlyAreaItem(card);
	}

	public void SetHoverStateActive(bool value)
	{
		AreaItem.SetHoverStateActive(value);
	}

	public void SetCanUseStateActive(bool value)
	{
		AreaItem.SetCanUseStateActive(value);
	}

	[AsyncStateMachine(typeof(_003CHandleCardSetting_003Ed__24))]
	public UniTask<bool> HandleCardSetting(PhantomArenaCard card)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleCardSetting_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.card = card;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleCardSetting_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetCardSelectState()
	{
		Card?.SetToggleState((EToggleState)0, bFireEvent: false);
	}

	public bool IsCardNearlyAreaItem(PhantomArenaCard card)
	{
		Vector worldLocation = AreaItem.GetWorldLocation();
		Vector worldLocation2 = card.GetWorldLocation();
		Distance = Vector.Distance(worldLocation, worldLocation2);
		if (Distance <= 200.0)
		{
			return true;
		}
		return false;
	}

	public EPhantomCardSettingFailReason GetSettingFailReason()
	{
		return SettingFailReason;
	}

	public void ResetSettingFailReason()
	{
		SettingFailReason = EPhantomCardSettingFailReason.None;
	}

	public void SetCardSelectedState(bool value)
	{
		Card?.SetSelectedState(value);
	}

	[AsyncStateMachine(typeof(_003CPlayResetPositionTween_003Ed__30))]
	public UniTask PlayResetPositionTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayResetPositionTween_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayResetPositionTween_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayChangeCardTween_003Ed__31))]
	public UniTask PlayChangeCardTween(UUIItem fromItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayChangeCardTween_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fromItem = fromItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayChangeCardTween_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySetCardTween_003Ed__32))]
	public UniTask PlaySetCardTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySetCardTween_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySetCardTween_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFunctionalCardToFunctionalTopTween_003Ed__33))]
	public UniTask PlayFunctionalCardToFunctionalTopTween(UUIItem toItem, bool needDragUpTween)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFunctionalCardToFunctionalTopTween_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj.needDragUpTween = needDragUpTween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFunctionalCardToFunctionalTopTween_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFunctionalCardToRecycleTween_003Ed__34))]
	public UniTask PlayFunctionalCardToRecycleTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFunctionalCardToRecycleTween_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFunctionalCardToRecycleTween_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCardToLibraryTween_003Ed__35))]
	public UniTask PlayCardToLibraryTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCardToLibraryTween_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCardToLibraryTween_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public PhantomArenaAreaItemBase GetAreaItem()
	{
		return AreaItem;
	}

	public abstract bool CheckSettingCardCondition(PhantomArenaCard card);

	public abstract bool CheckGuideCondition(PhantomArenaCard card);

	protected abstract UniTask<bool> OnHandleCardSetting(PhantomArenaCard card);

	protected abstract UUIItem GetCardRootItem();
}
