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

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaProgressTips : UiTickViewBase
{
	public class Params
	{
		public int StartNum;

		public int AddNum;

		public string SourceDescKey;

		public List<MoraleAreaProgressData> InfoList;

		public bool IsMultipleView;
	}

	private class EChildType
	{
		public const int LayoutProgress = 0;

		public const int ItemProgressTemplate = 1;

		public const int ItemNewProgressRoot = 2;

		public const int SliderNewProgress = 3;

		public const int LayoutProgressPoint = 4;

		public const int ItemProgressPointTemplate = 5;

		public const int TxtProgressValue = 6;

		public const int TxtSourceDesc = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCurve_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaProgressTips _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaProgressTips moraleAreaProgressTips = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00de;
					}
					val = moraleAreaProgressTips.LoadCurveFloat("MoraleNewProgressCurve").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurve_003Ed__32>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UCurveFloat result = val.GetResult();
				moraleAreaProgressTips.NewProgressCurve = result;
				val = moraleAreaProgressTips.LoadCurveFloat("MoraleGridProgressCurve").GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CInitCurve_003Ed__32>(ref val, ref this);
					return;
				}
				goto IL_00de;
				IL_00de:
				result = val.GetResult();
				moraleAreaProgressTips.GridProgressCurve = result;
				moraleAreaProgressTips.NewProgressTime = moraleAreaProgressTips.GetCurveTime(moraleAreaProgressTips.NewProgressCurve);
				moraleAreaProgressTips.GridProgressTime = moraleAreaProgressTips.GetCurveTime(moraleAreaProgressTips.GridProgressCurve);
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
	private struct _003CLoadCurveFloat_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					val = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath(resId), (EResourceLoadPriority)100).Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveFloat_003Ed__35>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaProgressTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaProgressTips moraleAreaProgressTips = _003C_003E4__this;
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
						goto IL_00db;
					}
					moraleAreaProgressTips.InitDataParam();
					val2 = ((UiPanelBase)moraleAreaProgressTips).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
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
				val2 = moraleAreaProgressTips.InitCurve();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_00db;
				IL_00db:
				val.GetResult();
				UUILayoutBase layoutBase = moraleAreaProgressTips.GetLayoutBase(0);
				UUIItem? item = moraleAreaProgressTips.GetItem(1);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				moraleAreaProgressTips.PercentLayout = new GenericLayout<MoraleAreaProgressItem, MoraleAreaProgressData>(layoutBase, moraleAreaProgressTips.CreatePercentItem, gridActor);
				UUILayoutBase layoutBase2 = moraleAreaProgressTips.GetLayoutBase(4);
				UUIItem? item2 = moraleAreaProgressTips.GetItem(5);
				AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				AUIBaseActor gridActor2 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
				moraleAreaProgressTips.PointLayout = new GenericLayout<MoraleAreaProgressPointItem, MoraleAreaProgressData>(layoutBase2, moraleAreaProgressTips.CreatePercentPointItem, gridActor2);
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
	private struct _003CPlayAllProgress_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaProgressTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaProgressTips moraleAreaProgressTips = _003C_003E4__this;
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
						goto IL_00ca;
					}
					val2 = moraleAreaProgressTips.PlayNewProgress();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAllProgress_003Ed__38>(ref val, ref this);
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
				val2 = moraleAreaProgressTips.PlayGridProgress();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAllProgress_003Ed__38>(ref val, ref this);
					return;
				}
				goto IL_00ca;
				IL_00ca:
				val.GetResult();
				moraleAreaProgressTips.CloseMe();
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
	private struct _003CPlayGridProgress_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaProgressTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Expected Obj, but got Unknown
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaProgressTips moraleAreaProgressTips = _003C_003E4__this;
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
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				UniTask promise;
				if (!(moraleAreaProgressTips.GridProgressTime <= 0f))
				{
					if (moraleAreaProgressTips.GridProgressPromise != null)
					{
						promise = moraleAreaProgressTips.GridProgressPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayGridProgress_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_008e;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				goto IL_011a;
				IL_011a:
				moraleAreaProgressTips.GridProgressPromise = null;
				goto end_IL_000e;
				IL_0095:
				moraleAreaProgressTips.IsPlayingGridProgress = true;
				moraleAreaProgressTips.DeltaGridProgressTime = 0f;
				moraleAreaProgressTips.GridProgressPromise = new CustomPromise();
				if (moraleAreaProgressTips.GridProgressPromise != null)
				{
					promise = moraleAreaProgressTips.GridProgressPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayGridProgress_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto IL_011a;
				IL_008e:
				val.GetResult();
				goto IL_0095;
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
	private struct _003CPlayNewProgress_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleAreaProgressTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleAreaProgressTips moraleAreaProgressTips = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask promise;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0101;
					}
					if (moraleAreaProgressTips.NewProgressPromise == null)
					{
						goto IL_0083;
					}
					promise = moraleAreaProgressTips.NewProgressPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewProgress_003Ed__36>(ref val, ref this);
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
				goto IL_0083;
				IL_0083:
				moraleAreaProgressTips.IsPlayingNewProgress = true;
				moraleAreaProgressTips.DeltaNewProgressTime = 0f;
				moraleAreaProgressTips.NewProgressPromise = new CustomPromise();
				if (moraleAreaProgressTips.NewProgressPromise != null)
				{
					promise = moraleAreaProgressTips.NewProgressPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewProgress_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0101;
				}
				goto IL_0108;
				IL_0101:
				val.GetResult();
				goto IL_0108;
				IL_0108:
				moraleAreaProgressTips.NewProgressPromise = null;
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

	public GenericLayout<MoraleAreaProgressItem, MoraleAreaProgressData>? PercentLayout;

	public GenericLayout<MoraleAreaProgressPointItem, MoraleAreaProgressData>? PointLayout;

	public UCurveFloat NewProgressCurve;

	public UCurveFloat GridProgressCurve;

	public CustomPromise? NewProgressPromise;

	public CustomPromise? GridProgressPromise;

	public bool IsPlayingNewProgress;

	public bool IsPlayingGridProgress;

	public float NewProgressTime;

	public float GridProgressTime;

	public float DeltaNewProgressTime;

	public float DeltaGridProgressTime;

	public MoraleAreaProgressTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISliderComponent)),
			(4, typeof(UUILayoutBase)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText))
		};
	}

	private void InitDataParam()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UpdateData();
	}

	protected override void OnAfterShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayAllProgress());
	}

	protected override void OnBeforeDestroy()
	{
		IsPlayingGridProgress = false;
		IsPlayingNewProgress = false;
		CustomPromise? newProgressPromise = NewProgressPromise;
		if (newProgressPromise != null)
		{
			newProgressPromise.SetResult();
		}
		CustomPromise? gridProgressPromise = GridProgressPromise;
		if (gridProgressPromise != null)
		{
			gridProgressPromise.SetResult();
		}
	}

	public void UpdateData()
	{
		UpdateProgressDesc();
		IReadOnlyList<MoraleAreaProgressData> readOnlyList = (OpenParam as Params)?.InfoList;
		IReadOnlyList<MoraleAreaProgressData> data = readOnlyList ?? Array.Empty<MoraleAreaProgressData>();
		PercentLayout?.RefreshByData(data);
		PointLayout?.RefreshByData(data);
		UpdateNewProgress(0f);
		UpdateGridProgress(0f);
	}

	public void UpdateProgressText(float score)
	{
		UUIText? text = GetText(6);
		float totalValue = GetTotalValue();
		string text2 = $"{(int)score}/{totalValue}";
		if (text != null)
		{
			text.SetText(text2, true);
		}
	}

	public float GetTotalValue()
	{
		IReadOnlyList<MoraleAreaProgressData> readOnlyList = (OpenParam as Params)?.InfoList;
		IReadOnlyList<MoraleAreaProgressData> readOnlyList2 = readOnlyList ?? Array.Empty<MoraleAreaProgressData>();
		if (readOnlyList2.Count == 0)
		{
			return 1f;
		}
		return readOnlyList2[readOnlyList2.Count - 1].TargetScore;
	}

	public float GetStartValue()
	{
		return (OpenParam as Params)?.StartNum ?? 0;
	}

	public float GetAddValue()
	{
		return (OpenParam as Params)?.AddNum ?? 0;
	}

	public float GetTargetValue()
	{
		return GetStartValue() + GetAddValue();
	}

	public void UpdateProgressDesc()
	{
		float addValue = GetAddValue();
		UUIText text = GetText(7);
		string textStringId = (OpenParam as Params)?.SourceDescKey ?? "";
		LguiUtil.Instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(addValue));
	}

	private MoraleAreaProgressItem CreatePercentItem()
	{
		return new MoraleAreaProgressItem();
	}

	private MoraleAreaProgressPointItem CreatePercentPointItem()
	{
		return new MoraleAreaProgressPointItem();
	}

	public void UpdateNewProgress(float percent)
	{
		float num = Math.Max(0f, Math.Min(percent, 1f));
		UUISliderComponent? slider = GetSlider(3);
		float startValue = GetStartValue();
		float totalValue = GetTotalValue();
		float addValue = GetAddValue();
		float num2 = addValue * num / totalValue;
		float num3 = startValue / totalValue + num2;
		if (slider != null)
		{
			slider.SetValue(num3, true);
		}
		if (GridProgressTime <= 0f)
		{
			float score = startValue + addValue * num;
			UpdateProgressText(score);
		}
	}

	public void UpdateGridProgress(float percent)
	{
		float num = Math.Max(0f, Math.Min(percent, 1f));
		float startValue = GetStartValue();
		float addValue = GetAddValue();
		float num2 = startValue + addValue * num;
		List<MoraleAreaProgressItem> list = PercentLayout?.GetLayoutItemList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				list[i].SetUiProgressByScore((int)num2);
			}
		}
		List<MoraleAreaProgressPointItem> list2 = PointLayout?.GetLayoutItemList();
		if (list2 != null)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				list2[j].SetUiProgressByScore((int)num2);
			}
		}
		UpdateProgressText(num2);
	}

	[AsyncStateMachine(typeof(_003CInitCurve_003Ed__32))]
	public UniTask InitCurve()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCurve_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCurve_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public float GetCurveTime(UCurveFloat curve)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int num = curve.FloatCurve.Keys.Num();
		if (num <= 0)
		{
			return 1000f;
		}
		return curve.FloatCurve.Keys.Get(num - 1).Time * 1000f;
	}

	public float GetCurveValue(UCurveFloat curve, float time)
	{
		return curve.GetFloatValue(time / 1000f);
	}

	[AsyncStateMachine(typeof(_003CLoadCurveFloat_003Ed__35))]
	public UniTask<UCurveFloat> LoadCurveFloat(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveFloat_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveFloat_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayNewProgress_003Ed__36))]
	public UniTask PlayNewProgress()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayNewProgress_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayNewProgress_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayGridProgress_003Ed__37))]
	public UniTask PlayGridProgress()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGridProgress_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGridProgress_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAllProgress_003Ed__38))]
	public UniTask PlayAllProgress()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAllProgress_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAllProgress_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		TickNewProgress(delta);
		TickGridProgress(delta);
	}

	public void TickNewProgress(float delta)
	{
		if (!IsPlayingNewProgress)
		{
			return;
		}
		DeltaNewProgressTime += delta;
		float time = DeltaNewProgressTime;
		if (DeltaNewProgressTime >= NewProgressTime)
		{
			time = NewProgressTime;
			IsPlayingNewProgress = false;
			CustomPromise? newProgressPromise = NewProgressPromise;
			if (newProgressPromise != null)
			{
				newProgressPromise.SetResult();
			}
		}
		float curveValue = GetCurveValue(NewProgressCurve, time);
		UpdateNewProgress(curveValue);
	}

	public void TickGridProgress(float delta)
	{
		if (!IsPlayingGridProgress)
		{
			return;
		}
		DeltaGridProgressTime += delta;
		float time = DeltaGridProgressTime;
		if (DeltaGridProgressTime >= GridProgressTime)
		{
			time = GridProgressTime;
			IsPlayingGridProgress = false;
			CustomPromise? gridProgressPromise = GridProgressPromise;
			if (gridProgressPromise != null)
			{
				gridProgressPromise.SetResult();
			}
		}
		float curveValue = GetCurveValue(GridProgressCurve, time);
		UpdateGridProgress(curveValue);
	}

	public void LogInfo()
	{
	}
}
