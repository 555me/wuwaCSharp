using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpGridFocus : MapRogueOp
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public UniTaskCompletionSource focusTweenPromise;

		public UniTaskCompletionSource stayTweenPromise;

		internal void _003CGridFocusFlow_003Eb__0(float _)
		{
			focusTweenPromise.TrySetResult();
		}

		internal void _003CGridFocusFlow_003Eb__1(float _)
		{
			stayTweenPromise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGridFocusFlow_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGameInfo gameInfo;

		public int gridIndex;

		public MapRogueOpGridFocus _003C_003E4__this;

		public IList<int> unlockGrids;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		public int focusTime;

		public bool backToPlayer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected Obj, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Expected Obj, but got Unknown
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Expected Obj, but got Unknown
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Expected Obj, but got Unknown
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueOpGridFocus mapRogueOpGridFocus = _003C_003E4__this;
			try
			{
				UniTask task;
				Awaiter val;
				IEnumerator<int> enumerator;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass9_0();
					gameInfo.FocusOnGrid(gridIndex);
					_003C_003E8__1.focusTweenPromise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						_003C_003E8__1.focusTweenPromise.TrySetResult();
					}), (float)(int)mapRogueOpGridFocus.FocusTweenTime, (Stat)null, (string)null, true, 1f);
					task = _003C_003E8__1.focusTweenPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGridFocusFlow_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00e5;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ca;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ca:
					val.GetResult();
					if (backToPlayer)
					{
						gameInfo.FocusOnGrid(gameInfo.PlayerGridIndex);
						UniTaskCompletionSource focusPlayerPromise = new UniTaskCompletionSource();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							focusPlayerPromise.TrySetResult();
						}), (float)(int)mapRogueOpGridFocus.FocusTweenTime, (Stat)null, (string)null, true, 1f);
						task = focusPlayerPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGridFocusFlow_003Ed__9>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00e5:
					val.GetResult();
					enumerator = unlockGrids.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							gameInfo.SetGridVisionProxy(current, bHasVision: true);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003C_003E8__1.stayTweenPromise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						_003C_003E8__1.stayTweenPromise.TrySetResult();
					}), (float)focusTime, (Stat)null, (string)null, true, 1f);
					task = _003C_003E8__1.stayTweenPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGridFocusFlow_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01ca;
				}
				val.GetResult();
				end_IL_000e:;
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

	private readonly float FocusTweenTime;

	public override int StepSize { get; set; }

	public MapRogueOpGridFocus()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		FocusTweenTime = value.FocusTime;
		StepSize = 1;
		base._002Ector();
		ExecuteInMapView = true;
		ExecuteAfterMapViewShow = true;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
		defaultInterpolatedStringHandler.AppendLiteral("[GridFocus] IncId:");
		defaultInterpolatedStringHandler.AppendFormatted(IncId);
		defaultInterpolatedStringHandler.AppendLiteral(" GridId:");
		LightBlockByLocationOp lightBlockByLocationOp = Data.LightBlockByLocationOp;
		defaultInterpolatedStringHandler.AppendFormatted((lightBlockByLocationOp != null) ? new int?(lightBlockByLocationOp.GridIndex) : ((int?)null));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		Execute(gameInfo);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		LightBlockByLocationOp lightBlockByLocationOp = Data.LightBlockByLocationOp;
		if (lightBlockByLocationOp != null)
		{
			gameInfo.SetInteractAvailable(EMapForbiddenTag.FocusLock, bAvailable: false);
			UniTaskExtensions.ContinueWith(GridFocusFlow(gameInfo, lightBlockByLocationOp.GridIndex, lightBlockByLocationOp.FocusTime, (IList<int>)lightBlockByLocationOp.Grids, lightBlockByLocationOp.BackToPlayer), (Action)(() =>
			{
				gameInfo.SetInteractAvailable(EMapForbiddenTag.FocusLock, bAvailable: true);
				Execute(gameInfo);
			}));
		}
	}

	[AsyncStateMachine(typeof(_003CGridFocusFlow_003Ed__9))]
	private UniTask GridFocusFlow(MapRogueGameInfo gameInfo, int gridIndex, int focusTime, IList<int> unlockGrids, bool backToPlayer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CGridFocusFlow_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameInfo = gameInfo;
		obj.gridIndex = gridIndex;
		obj.focusTime = focusTime;
		obj.unlockGrids = unlockGrids;
		obj.backToPlayer = backToPlayer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGridFocusFlow_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}
}
