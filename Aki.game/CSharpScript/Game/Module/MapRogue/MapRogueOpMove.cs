using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpMove : MapRogueOp
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartMoveAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGameInfo gameInfo;

		public MapRogueOpMove _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueOpMove mapRogueOpMove = _003C_003E4__this;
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
						goto IL_013d;
					}
					gameInfo.FocusOnGrid(mapRogueOpMove.LastGridIndex, needTween: true, null, 0.25f);
					UniTaskCompletionSource focusTweenPromise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						focusTweenPromise.TrySetResult();
					}), (float)(int)Math.Max(250f, 20f), (Stat)null, (string)null, true, 1f);
					val2 = focusTweenPromise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartMoveAsync_003Ed__17>(ref val, ref this);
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
				val2 = gameInfo.CreateGridPathAsync(mapRogueOpMove.GetWholePath());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartMoveAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_013d;
				IL_013d:
				val.GetResult();
				gameInfo.CurOp = mapRogueOpMove;
				mapRogueOpMove.FocusNextPath(gameInfo);
				mapRogueOpMove.Execute(gameInfo);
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

	private List<int> Path = new List<int>();

	private readonly List<List<int>> UnlockGridVisions = new List<List<int>>();

	public List<int> CornerIndex = new List<int>();

	public List<int> CornerSingleLength = new List<int>();

	public int CurrentFocusGridIndex = -1;

	public int LastGridIndex;

	private const int THOUSANDTH_RATIO = 1000;

	private const float FOCUS_PLAYER_TWEEN_TIME = 0.25f;

	private const int MIN_FOCUS_PATH_COUNT = 3;

	public override int StepSize { get; set; } = 1;

	public MapRogueOpMove(int lastGridIndex)
	{
		ExecuteInMapView = true;
		ExecuteAfterMapViewShow = true;
		LastGridIndex = lastGridIndex;
	}

	public override string ToString()
	{
		return $"[Move] IncId:{IncId} Step:{CurrentStep} StepSize:{StepSize}";
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
		MoveOp moveOp = Data.MoveOp;
		RepeatedField<int> val = ((moveOp != null) ? moveOp.Paths : null);
		MoveOp moveOp2 = Data.MoveOp;
		RepeatedField<GridVision> val2 = ((moveOp2 != null) ? moveOp2.GridVisions : null);
		if (val != null)
		{
			Path.Clear();
			Path.AddRange((IEnumerable<int>)val);
			StepSize = Path.Count;
			InitPathInfo();
		}
		if (val2 == null)
		{
			return;
		}
		foreach (GridVision item in val2)
		{
			List<int> list = new List<int>();
			list.AddRange((IEnumerable<int>)item.Grids);
			UnlockGridVisions.Add(list);
		}
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int num = Path[Path.Count - 1];
		gameInfo.SetMoveTimeGap(Path.Count);
		if (gameInfo.CurSelectedIndex >= 0 && gameInfo.CurSelectedIndex != num)
		{
			gameInfo.SetMapGridBgStateProxy(gameInfo.CurSelectedIndex, bSelectOn: false);
			gameInfo.SetMapGridBgStateProxy(num, bSelectOn: true);
		}
		StartMoveAsync(gameInfo);
	}

	[AsyncStateMachine(typeof(_003CStartMoveAsync_003Ed__17))]
	private UniTask StartMoveAsync(MapRogueGameInfo gameInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartMoveAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameInfo = gameInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartMoveAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		int num = Path[CurrentStep - 1];
		foreach (int item in UnlockGridVisions[CurrentStep - 1])
		{
			gameInfo.SetGridVisionProxy(item, bHasVision: true);
		}
		if (CurrentFocusGridIndex == num)
		{
			FocusNextPath(gameInfo);
		}
		gameInfo.MoveOneStep(LastGridIndex, num);
		LastGridIndex = num;
		gameInfo.GameStage = EMapRogueGameStage.Move;
	}

	private void FocusNextPath(MapRogueGameInfo gameInfo)
	{
		if (CornerIndex.Count != 0)
		{
			CurrentFocusGridIndex = CornerIndex[0];
			CornerIndex.RemoveAt(0);
			int num = CornerSingleLength[0];
			CornerSingleLength.RemoveAt(0);
			gameInfo.FocusOnGrid(CurrentFocusGridIndex, needTween: true, null, gameInfo.MoveTimeGap * (float)num / 1000f);
		}
	}

	private List<int> GetWholePath()
	{
		List<int> list = new List<int>();
		list.Add(LastGridIndex);
		list.AddRange(Path);
		return list;
	}

	private void InitPathInfo()
	{
		int num = 0;
		List<int> wholePath = GetWholePath();
		for (int i = 1; i < wholePath.Count - 1; i++)
		{
			num++;
			int num2 = wholePath[i];
			int preId = wholePath[i - 1];
			int nextId = wholePath[i + 1];
			if (num >= 3 && IsShapeCorner(num2, preId, nextId))
			{
				CornerIndex.Add(num2);
				CornerSingleLength.Add(num);
				num = 0;
			}
		}
		CornerIndex.Add(wholePath[wholePath.Count - 1]);
		CornerSingleLength.Add(num + 1);
	}

	protected bool IsShapeCorner(int curId, int preId, int nextId)
	{
		int num = directionFunc(curId, preId);
		int num2 = directionFunc(curId, nextId);
		return num != num2;
		static int directionFunc(int g0, int g1)
		{
			if (g0 + 1 == g1 || g0 - 1 == g1)
			{
				return 0;
			}
			return 1;
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
		gameInfo.SetInteractAvailable(EMapForbiddenTag.WaitExecuteOp, bAvailable: false);
		gameInfo.EndMove();
	}
}
