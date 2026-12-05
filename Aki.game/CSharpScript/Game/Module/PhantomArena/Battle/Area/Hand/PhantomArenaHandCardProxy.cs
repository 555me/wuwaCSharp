using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Hand;

public class PhantomArenaHandCardProxy : IPhantomCardDragProxy, IPhantomCardProxyBase, IPhantomCardProxy
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public PhantomArenaHandCardProxy _003C_003E4__this;

		public CustomPromise completePromise;

		internal void _003CPlayStartTimeLocationTween_003Eb__0()
		{
			_003C_003E4__this.Card.SetActive(visibility: true);
		}

		internal void _003CPlayStartTimeLocationTween_003Eb__1()
		{
			_003C_003E4__this.Card.SetUiParent(_003C_003E4__this.AreaItem.GetRootItem(), reset: true);
			_003C_003E4__this.IsInCardTween = false;
			completePromise.SetResult();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public PhantomArenaHandCardProxy _003C_003E4__this;

		public CustomPromise completePromise;

		public Action<bool> _003C_003E9__2;

		internal void _003CPlayEndTimeLocationTween_003Eb__0()
		{
			_003C_003E4__this.Card?.SetUiParent(_003C_003E4__this.Area.ViewProxy.GetDragRootItem());
		}

		internal void _003CPlayEndTimeLocationTween_003Eb__1()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E4__this.Card.DestroyAsync(), (Action<bool>)((bool _) =>
			{
				completePromise.SetResult();
			})));
		}

		internal void _003CPlayEndTimeLocationTween_003Eb__2(bool _)
		{
			completePromise.SetResult();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public PhantomArenaHandCardProxy _003C_003E4__this;

		public CustomPromise completePromise;

		public Action<bool> _003C_003E9__2;

		internal void _003CPlayDiscardCardTween_003Eb__0()
		{
			_003C_003E4__this.Card.SetUiParent(_003C_003E4__this.Area.ViewProxy.GetDragRootItem());
		}

		internal void _003CPlayDiscardCardTween_003Eb__1()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E4__this.Card.DestroyAsync(), (Action<bool>)((bool _) =>
			{
				completePromise.SetResult();
			})));
		}

		internal void _003CPlayDiscardCardTween_003Eb__2(bool _)
		{
			completePromise.SetResult();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public PhantomArenaHandCardProxy _003C_003E4__this;

		public CustomPromise completePromise;

		public Action _003C_003E9__2;

		internal void _003CPlayHandRecycleCardTween_003Eb__0()
		{
			_003C_003E4__this.Card.SetUiParent(_003C_003E4__this.Area.ViewProxy.GetDragRootItem());
		}

		internal void _003CPlayHandRecycleCardTween_003Eb__1()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(_003C_003E4__this.DissolveByLibrary(), (Action)(() =>
			{
				completePromise.SetResult();
			})));
		}

		internal void _003CPlayHandRecycleCardTween_003Eb__2()
		{
			completePromise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCallHandCardToFight_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public UUIItem toItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaHandCardProxy phantomArenaHandCardProxy2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						CompleteCallback = () =>
						{
							//IL_003a: Unknown result type (might be due to invalid IL or missing references)
							//IL_005e: Unknown result type (might be due to invalid IL or missing references)
							phantomArenaHandCardProxy2.Card.StopSequence("DragUpHandtoTable");
							phantomArenaHandCardProxy2.Card.PlayStateSequence("SeleClose");
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(phantomArenaHandCardProxy2.Card.PlaySequenceAsync("PutDownHandtoTable"), (Action)(() =>
							{
								completePromise.SetResult();
							})));
						},
						LocationCurveX = phantomArenaHandCardProxy.Area.RecycleCurve,
						LocationCurveY = phantomArenaHandCardProxy.Area.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.Card.GetOriginalItem(), toItem, data);
					phantomArenaHandCardProxy.Card.PlaySequenceWithoutStop("DragUpHandtoTable");
					phantomArenaHandCardProxy.PlayUseCloseSequence();
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCallHandCardToFight_003Ed__30>(ref val, ref this);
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
	private struct _003CClear_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter<(bool, bool)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<bool, bool>(phantomArenaHandCardProxy.Card.DestroyAsync(), phantomArenaHandCardProxy.AreaItem.DestroyAsync()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003CClear_003Ed__16>(ref val, ref this);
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
	private struct _003CDissolveByLibrary_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaHandCardProxy.Card.PlayStateSequence("SeleClose");
					phantomArenaHandCardProxy.Card.SetCardProxy(null);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomArenaHandCardProxy.Card.Dissolve(),
						phantomArenaHandCardProxy.RemoveBySequence()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDissolveByLibrary_003Ed__18>(ref val2, ref this);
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
	private struct _003CPlayDiscardCardTween_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public int delayTime;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		public UUIItem toItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Expected Obj, but got Unknown
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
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
						goto IL_0192;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass26_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = TimerSystem.GameplayTimeInstance.Wait((float)delayTime, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDiscardCardTween_003Ed__26>(ref val, ref this);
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
				_003C_003E8__1.completePromise = new CustomPromise();
				PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
				{
					StartCallback = () =>
					{
						_003C_003E8__1._003C_003E4__this.Card.SetUiParent(_003C_003E8__1._003C_003E4__this.Area.ViewProxy.GetDragRootItem());
					},
					CompleteCallback = () =>
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_002f: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E8__1._003C_003E4__this.Card.DestroyAsync(), (Action<bool>)((bool _) =>
						{
							_003C_003E8__1.completePromise.SetResult();
						})));
					},
					LocationCurveX = phantomArenaHandCardProxy.Area.DiscardCardCurveX,
					LocationCurveY = phantomArenaHandCardProxy.Area.DiscardCardCurveY
				};
				phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.AreaItem.GetRootItem(), toItem, data);
				phantomArenaHandCardProxy.Card.PlaySequenceWithoutStop("Rotation", isReverse: true);
				val2 = _003C_003E8__1.completePromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDiscardCardTween_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_0192;
				IL_0192:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayEndTimeLocationTween_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public int delayTime;

		private _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

		public UUIItem toItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Expected Obj, but got Unknown
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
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
						goto IL_0192;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass25_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = TimerSystem.GameplayTimeInstance.Wait((float)delayTime, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEndTimeLocationTween_003Ed__25>(ref val, ref this);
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
				_003C_003E8__1.completePromise = new CustomPromise();
				PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
				{
					StartCallback = () =>
					{
						_003C_003E8__1._003C_003E4__this.Card?.SetUiParent(_003C_003E8__1._003C_003E4__this.Area.ViewProxy.GetDragRootItem());
					},
					CompleteCallback = () =>
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_002f: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(_003C_003E8__1._003C_003E4__this.Card.DestroyAsync(), (Action<bool>)((bool _) =>
						{
							_003C_003E8__1.completePromise.SetResult();
						})));
					},
					LocationCurveX = phantomArenaHandCardProxy.Area.DiscardCardCurveX,
					LocationCurveY = phantomArenaHandCardProxy.Area.DiscardCardCurveY
				};
				phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.AreaItem.GetRootItem(), toItem, data);
				phantomArenaHandCardProxy.Card.PlaySequenceWithoutStop("Rotation", isReverse: true);
				val2 = _003C_003E8__1.completePromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEndTimeLocationTween_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_0192;
				IL_0192:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPlayHandRecycleCardTween_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public int delayTime;

		private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

		private UUIItem _003CtoItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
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
						goto IL_01c0;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass27_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003CtoItem_003E5__2 = phantomArenaHandCardProxy.Area.ViewProxy.CardRecycle.GetRootItem();
					val2 = TimerSystem.GameplayTimeInstance.Wait((float)delayTime, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHandRecycleCardTween_003Ed__27>(ref val, ref this);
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
				_003C_003E8__1.completePromise = new CustomPromise();
				PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
				{
					StartCallback = () =>
					{
						_003C_003E8__1._003C_003E4__this.Card.SetUiParent(_003C_003E8__1._003C_003E4__this.Area.ViewProxy.GetDragRootItem());
					},
					CompleteCallback = () =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_002a: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(_003C_003E8__1._003C_003E4__this.DissolveByLibrary(), (Action)(() =>
						{
							_003C_003E8__1.completePromise.SetResult();
						})));
					},
					LocationCurveX = phantomArenaHandCardProxy.Area.RecycleCurve,
					LocationCurveY = phantomArenaHandCardProxy.Area.RecycleCurve,
					DurationTime = 0.2f
				};
				phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.Card.GetOriginalItem(), _003CtoItem_003E5__2, data);
				phantomArenaHandCardProxy.Card.PlaySequence("DragUpHandtoTable");
				val2 = _003C_003E8__1.completePromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHandRecycleCardTween_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_01c0;
				IL_01c0:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtoItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtoItem_003E5__2 = null;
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
	private struct _003CPlayHandToFunctionalTopTween_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public UUIItem toItem;

		public bool needDragUpTween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaHandCardProxy phantomArenaHandCardProxy2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaHandCardProxy2.Card.SetUiParent(phantomArenaHandCardProxy2.Area.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							completePromise.SetResult();
						},
						LocationCurveX = phantomArenaHandCardProxy.Area.RecycleCurve,
						LocationCurveY = phantomArenaHandCardProxy.Area.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.Card.GetOriginalItem(), toItem, data);
					if (needDragUpTween)
					{
						phantomArenaHandCardProxy.Card.PlaySequence("DragUpHandtoTable");
						phantomArenaHandCardProxy.PlayInToOutHandSequence();
					}
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHandToFunctionalTopTween_003Ed__29>(ref val, ref this);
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
	private struct _003CPlayResetPositionTween_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					PhantomArenaHandCardProxy phantomArenaHandCardProxy2 = _003C_003E4__this;
					CustomPromise completePromise = new CustomPromise();
					PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
					{
						StartCallback = () =>
						{
							phantomArenaHandCardProxy2.Card.SetUiParent(phantomArenaHandCardProxy2.Area.ViewProxy.GetDragRootItem());
						},
						CompleteCallback = () =>
						{
							phantomArenaHandCardProxy2.Card.SetUiParent(phantomArenaHandCardProxy2.AreaItem.GetRootItem(), reset: true);
							phantomArenaHandCardProxy2.PlayOutToInHandSequence();
							completePromise.SetResult();
						},
						LocationCurveX = phantomArenaHandCardProxy.Area.RecycleCurve,
						LocationCurveY = phantomArenaHandCardProxy.Area.RecycleCurve,
						DurationTime = 0.2f
					};
					phantomArenaHandCardProxy.Card.PlayLocationByItem(phantomArenaHandCardProxy.Card.GetOriginalItem(), phantomArenaHandCardProxy.AreaItem.GetRootItem(), data);
					phantomArenaHandCardProxy.Card.PlaySequence("DragUpHandtoTable", isReverse: true);
					UniTask promise = completePromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayResetPositionTween_003Ed__28>(ref val, ref this);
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
	private struct _003CPlayStartTimeLocationTween_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public int delayTime;

		private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

		public UUIItem fromItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected Obj, but got Unknown
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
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
						goto IL_019f;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass24_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					phantomArenaHandCardProxy.IsInCardTween = true;
					val2 = TimerSystem.GameplayTimeInstance.Wait((float)delayTime, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartTimeLocationTween_003Ed__24>(ref val, ref this);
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
				_003C_003E8__1.completePromise = new CustomPromise();
				PhantomArenaTweenLogic data = new PhantomArenaTweenLogic
				{
					StartCallback = () =>
					{
						_003C_003E8__1._003C_003E4__this.Card.SetActive(visibility: true);
					},
					CompleteCallback = () =>
					{
						_003C_003E8__1._003C_003E4__this.Card.SetUiParent(_003C_003E8__1._003C_003E4__this.AreaItem.GetRootItem(), reset: true);
						_003C_003E8__1._003C_003E4__this.IsInCardTween = false;
						_003C_003E8__1.completePromise.SetResult();
					},
					LocationCurveX = phantomArenaHandCardProxy.Area.DrawCardCurveX,
					LocationCurveY = phantomArenaHandCardProxy.Area.DrawCardCurveY
				};
				phantomArenaHandCardProxy.Card.PlayLocationByItem(fromItem, phantomArenaHandCardProxy.AreaItem.GetRootItem(), data);
				phantomArenaHandCardProxy.Card.PlaySequenceWithoutStop("Rotation");
				phantomArenaHandCardProxy.PlayInHandSequence();
				val2 = _003C_003E8__1.completePromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartTimeLocationTween_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_019f;
				IL_019f:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CRefreshCardData_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		public PhantomCardData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaHandCardProxy.Card.RefreshAsync(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCardData_003Ed__34>(ref val2, ref this);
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
	private struct _003CRemove_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = phantomArenaHandCardProxy.AreaItem.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRemove_003Ed__15>(ref val, ref this);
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
	private struct _003CRemoveBySequence_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaHandCardProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaHandCardProxy phantomArenaHandCardProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaHandCardProxy.AreaItem.PlayMoveOutSequence();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveBySequence_003Ed__17>(ref val2, ref this);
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

	private PhantomArenaCard Card;

	protected PhantomArenaHandAreaItem AreaItem;

	protected PhantomArenaOwnArea Area;

	private bool IsCanDrag;

	private int LayoutIndex = -1;

	public bool IsInit;

	protected bool IsInCardTween;

	public void Init(PhantomArenaCard card, PhantomArenaHandAreaItem areaItem, PhantomArenaOwnArea area)
	{
		Card = card;
		AreaItem = areaItem;
		Card.SetCardProxy(this);
		Area = area;
		IsInit = true;
	}

	public void PointerClickCard(int id, EToggleState state)
	{
		Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "点击手牌", default(ReadOnlySpan<(string, object)>));
		Area.CardClick(id);
	}

	public void PointerEnterCard(int id)
	{
	}

	public void PointerDownCard(int id, ULGUIPointerEventData eventData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IsCanDrag = IsCanDragCard(id);
		if (IsCanDrag)
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "按下手牌", default(ReadOnlySpan<(string, object)>));
			Card.RecordLastDragPos(eventData.pointerPosition);
		}
	}

	private bool IsCanDragCard(int id)
	{
		if (IsInCardTween)
		{
			return false;
		}
		if (PhantomArenaBattleModel.Instance.OwnData.HasBattleCardByCardId(id))
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "场上存在相同卡牌id时不允许操作", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return Area.IsCanDragCard(id);
	}

	public void PointerBeginDrag(int id, ULGUIPointerEventData eventData)
	{
		if (IsCanDrag)
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "开始拖动手牌", default(ReadOnlySpan<(string, object)>));
			Area.CardBeginDragByHand(Card);
			Card.PlaySequence("DragUpHandtoTable");
			PlayInToOutHandSequence();
		}
	}

	public void PointerDragCard(int id, ULGUIPointerEventData eventData)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (IsCanDrag)
		{
			FVector pointerPosition = eventData.pointerPosition;
			Card.MoveCard(pointerPosition);
			Area.CardDraggingByHand(Card);
		}
	}

	public void PointerEndDrag(int id, ULGUIPointerEventData eventData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (IsCanDrag)
		{
			Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "结束拖动手牌", default(ReadOnlySpan<(string, object)>));
			FVector pointerPosition = eventData.pointerPosition;
			Card.RecordLastDragPos(pointerPosition);
			UniTaskExtensions.Forget<bool>(Area.CardEndDragByHand(Card));
		}
	}

	[AsyncStateMachine(typeof(_003CRemove_003Ed__15))]
	public UniTask Remove()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemove_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemove_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClear_003Ed__16))]
	public UniTask Clear()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClear_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClear_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveBySequence_003Ed__17))]
	public UniTask RemoveBySequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveBySequence_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveBySequence_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDissolveByLibrary_003Ed__18))]
	public UniTask DissolveByLibrary()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDissolveByLibrary_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDissolveByLibrary_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayInHandSequence()
	{
		if (Area.FunctionalArea.CheckSettingCardPosition(Card))
		{
			Card.PlayStateSequence("UseStart");
		}
		else
		{
			Card.PlayStateSequence("UseClose");
		}
	}

	private void PlayOutToInHandSequence()
	{
		if (Area.FunctionalArea.CheckSettingCardPosition(Card))
		{
			Card.PlayStateSequence("SeleToUse");
		}
		else
		{
			Card.PlayStateSequence("SeleClose");
		}
	}

	private void PlayInToOutHandSequence()
	{
		if (Area.FunctionalArea.CheckSettingCardPosition(Card))
		{
			Card.PlayStateSequence("UseToSele");
		}
	}

	private void PlayUseCloseSequence()
	{
		Card.PlayStateSequence("UseClose");
	}

	public bool CheckCardOutHandArea()
	{
		if (Area.FunctionalArea.GetNearlyAreaItemProxyByCard(Card) != null)
		{
			return true;
		}
		if (Area.ViewProxy.CardRecycle.CheckCardInRecycleArea(Card))
		{
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CPlayStartTimeLocationTween_003Ed__24))]
	public UniTask PlayStartTimeLocationTween(UUIItem fromItem, int delayTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartTimeLocationTween_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fromItem = fromItem;
		obj.delayTime = delayTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartTimeLocationTween_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEndTimeLocationTween_003Ed__25))]
	public UniTask PlayEndTimeLocationTween(UUIItem toItem, int delayTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEndTimeLocationTween_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj.delayTime = delayTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEndTimeLocationTween_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDiscardCardTween_003Ed__26))]
	public UniTask PlayDiscardCardTween(UUIItem toItem, int delayTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDiscardCardTween_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj.delayTime = delayTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDiscardCardTween_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHandRecycleCardTween_003Ed__27))]
	public UniTask PlayHandRecycleCardTween(int delayTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHandRecycleCardTween_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.delayTime = delayTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHandRecycleCardTween_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayResetPositionTween_003Ed__28))]
	public UniTask PlayResetPositionTween()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayResetPositionTween_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayResetPositionTween_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHandToFunctionalTopTween_003Ed__29))]
	public UniTask PlayHandToFunctionalTopTween(UUIItem toItem, bool needDragUpTween)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHandToFunctionalTopTween_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj.needDragUpTween = needDragUpTween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHandToFunctionalTopTween_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCallHandCardToFight_003Ed__30))]
	public UniTask CallHandCardToFight(UUIItem toItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCallHandCardToFight_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.toItem = toItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCallHandCardToFight_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCardSelectedState(bool value)
	{
		if (value)
		{
			LayoutIndex = AreaItem.GetOriginalItem().GetHierarchyIndex();
			AreaItem.GetOriginalItem().SetAsLastHierarchy();
			Card.SetSelectedState(value: true);
			return;
		}
		if (LayoutIndex != -1)
		{
			AreaItem.GetOriginalItem().SetHierarchyIndex(LayoutIndex);
			LayoutIndex = -1;
		}
		Card.SetSelectedState(value: false);
	}

	public bool IsNoAllowDiscard()
	{
		return Card.Data.IsNoAllowDiscard;
	}

	public PhantomArenaCard GetCard()
	{
		return Card;
	}

	[AsyncStateMachine(typeof(_003CRefreshCardData_003Ed__34))]
	public UniTask RefreshCardData(PhantomCardData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCardData_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCardData_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHierarchyIndex(int index)
	{
		UUIItem? originalItem = AreaItem.GetOriginalItem();
		if (originalItem != null)
		{
			originalItem.SetHierarchyIndex(index);
		}
	}

	public UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "HandCard" || text == "HandArea")
		{
			if (Info.Instance.IsInGamepad())
			{
				UUIItem guideUiItem = AreaItem.GetGuideUiItem("0");
				if (guideUiItem != null)
				{
					return new UUIItem[2] { guideUiItem, guideUiItem };
				}
				return null;
			}
			return Card.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
