using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpChangeEvent : MapRogueOp
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CSingleGridChangeFlow_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private _003C_003Ec__DisplayClass10_1 _003C_003E8__1;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00de: Unknown result type (might be due to invalid IL or missing references)
				//IL_018d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0192: Unknown result type (might be due to invalid IL or missing references)
				//IL_019a: Unknown result type (might be due to invalid IL or missing references)
				//IL_025e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0263: Unknown result type (might be due to invalid IL or missing references)
				//IL_026b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Expected Obj, but got Unknown
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Expected Obj, but got Unknown
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				//IL_0098: Unknown result type (might be due to invalid IL or missing references)
				//IL_009c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0111: Unknown result type (might be due to invalid IL or missing references)
				//IL_011b: Expected Obj, but got Unknown
				//IL_012c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0143: Expected Obj, but got Unknown
				//IL_014f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_0158: Unknown result type (might be due to invalid IL or missing references)
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0174: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ef: Expected Obj, but got Unknown
				//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_021b: Expected Obj, but got Unknown
				//IL_0223: Unknown result type (might be due to invalid IL or missing references)
				//IL_0228: Unknown result type (might be due to invalid IL or missing references)
				//IL_022c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0231: Unknown result type (might be due to invalid IL or missing references)
				//IL_0246: Unknown result type (might be due to invalid IL or missing references)
				//IL_0248: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				bool result;
				try
				{
					UniTask task;
					Awaiter val;
					UniTaskCompletionSource focusPlayerPromise;
					switch (num)
					{
					default:
						_003C_003E8__1 = new _003C_003Ec__DisplayClass10_1();
						obj.gameInfo.FocusOnGrid(obj.gridIndex);
						_003C_003E8__1.focusTweenPromise = new UniTaskCompletionSource();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							_003C_003E8__1.focusTweenPromise.TrySetResult();
						}), (float)(int)obj._003C_003E4__this.FocusTweenTime, (Stat)null, (string)null, true, 1f);
						task = _003C_003E8__1.focusTweenPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSingleGridChangeFlow_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00ed;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ed;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a9;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_027a;
						}
						IL_01a9:
						val.GetResult();
						if (!obj.finishChangeFlow)
						{
							break;
						}
						obj.gameInfo.FocusOnGrid(obj.gameInfo.PlayerGridIndex);
						focusPlayerPromise = new UniTaskCompletionSource();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							focusPlayerPromise.TrySetResult();
						}), (float)(int)obj._003C_003E4__this.FocusTweenTime, (Stat)null, (string)null, true, 1f);
						task = focusPlayerPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSingleGridChangeFlow_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_027a;
						IL_00ed:
						val.GetResult();
						obj.gameInfo.SetGridData(obj.gridIndex, obj.gridInfo);
						_003C_003E8__1.changeAnimPromise = new UniTaskCompletionSource();
						TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
						{
							_003C_003E8__1.changeAnimPromise.TrySetResult();
						}), 500f, (Stat)null, (string)null, true, 1f);
						task = _003C_003E8__1.changeAnimPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSingleGridChangeFlow_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_01a9;
						IL_027a:
						val.GetResult();
						obj._003C_003E4__this.FinishChangeFlow(obj.gameInfo);
						break;
					}
					result = true;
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

		public MapRogueGameInfo gameInfo;

		public int gridIndex;

		public MapRogueOpChangeEvent _003C_003E4__this;

		public RogueResGridData gridInfo;

		public bool finishChangeFlow;

		[AsyncStateMachine(typeof(_003C_003CSingleGridChangeFlow_003Eb__0_003Ed))]
		internal UniTask<bool> _003CSingleGridChangeFlow_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSingleGridChangeFlow_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSingleGridChangeFlow_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_1
	{
		public UniTaskCompletionSource focusTweenPromise;

		public UniTaskCompletionSource changeAnimPromise;

		internal void _003CSingleGridChangeFlow_003Eb__1(float _)
		{
			focusTweenPromise.TrySetResult();
		}

		internal void _003CSingleGridChangeFlow_003Eb__2(float _)
		{
			changeAnimPromise.TrySetResult();
		}
	}

	private readonly float FocusTweenTime;

	private const int EVENT_CHANGE_ANIM_TIME = 500;

	public override int StepSize { get; set; }

	public MapRogueOpChangeEvent()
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
		return $"[ChangeEvent] IncId:{IncId}";
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		Execute(gameInfo);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		ChangeEventByPosOp changeEventByPosOp = Data.ChangeEventByPosOp;
		if (changeEventByPosOp != null)
		{
			gameInfo.SetInteractAvailable(EMapForbiddenTag.FocusLock, bAvailable: false);
			for (int i = 0; i < changeEventByPosOp.ChangeEventDatas.Count; i++)
			{
				ChangeEventData val = changeEventByPosOp.ChangeEventDatas[i];
				bool finishChangeFlow = i == changeEventByPosOp.ChangeEventDatas.Count - 1;
				SingleGridChangeFlow(gameInfo, val.Index, val.RogueResGridData, finishChangeFlow);
			}
		}
	}

	private void SingleGridChangeFlow(MapRogueGameInfo gameInfo, int gridIndex, RogueResGridData gridInfo, bool finishChangeFlow)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals6.gameInfo = gameInfo;
		CS_0024_003C_003E8__locals6.gridIndex = gridIndex;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.gridInfo = gridInfo;
		CS_0024_003C_003E8__locals6.finishChangeFlow = finishChangeFlow;
		AsyncTask task = new AsyncTask("MapRogueOpChangeEvent.SingleGridChangeFlow", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CSingleGridChangeFlow_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass10_0._003C_003CSingleGridChangeFlow_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CSingleGridChangeFlow_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		TaskSystem.Instance.AddTask(task);
		TaskSystem.Instance.Run();
	}

	private void FinishChangeFlow(MapRogueGameInfo gameInfo)
	{
		gameInfo.SetInteractAvailable(EMapForbiddenTag.FocusLock, bAvailable: true);
		Execute(gameInfo);
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}
}
