using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class Mino : IStaticVariableResetter
{
	public enum EMinoState
	{
		Static,
		Moving
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryFall_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Mino _003C_003E4__this;

		public double targetY;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Mino mino = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				mino.MoveTargetY = targetY;
				if (mino.CheckCanMove(0, 1))
				{
					mino.State = EMinoState.Moving;
					mino.ResetMoveData();
					mino.RegisterTick();
					mino.FallPromise = new CustomPromise<bool>();
					val = mino.FallPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryFall_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00a6;
				}
				result = false;
				goto end_IL_000e;
				IL_00a6:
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

	private static int _minoIndex;

	public readonly int Id;

	public EMinoState State;

	private readonly Vector2D StartFallingAnchorCoord = Vector2D.Create();

	private float CurFallingTime;

	private double MoveTargetY;

	private CustomPromise<bool>? FallPromise;

	private readonly Vector CacheVector = Vector.Create();

	public string StyleName { get; }

	public Vector2D Coord { get; set; }

	public AActor CubeActor { get; set; }

	static Mino()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public Mino(string styleName, Vector2D coord, AActor cubeActor, SlidingBlocksDefine.EMinoParent parent)
	{
		StyleName = styleName;
		Coord = coord;
		CubeActor = cubeActor;
		Id = _minoIndex;
		_minoIndex++;
	}

	[AsyncStateMachine(typeof(_003CTryFall_003Ed__22))]
	public UniTask<bool> TryFall(double targetY)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryFall_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.targetY = targetY;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryFall_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetMoveData()
	{
		StartFallingAnchorCoord.Set(Coord.X, Coord.Y);
		float num = SlidingBlocksModel.Instance.GameData.SingleCellMoveTime();
		CurFallingTime = MathCommon.Clamp(CurFallingTime - num, 0f, num);
	}

	private void RegisterTick()
	{
		SlidingBlocksModel.Instance.RegisterMinoTick(this);
	}

	private void UnRegisterTick()
	{
		SlidingBlocksModel.Instance.UnRegisterMinoTick(this);
	}

	public void OnTick(float delta)
	{
		if (State != EMinoState.Moving)
		{
			return;
		}
		if (CheckSqueezePlayer(StartFallingAnchorCoord.X, StartFallingAnchorCoord.Y + 1.0))
		{
			EventSystem.Instance.Emit(EEventName.SlidingBlockSqueezePlayer);
			return;
		}
		CurFallingTime += delta;
		float num = MathCommon.Clamp(CurFallingTime / SlidingBlocksModel.Instance.GameData.SingleCellMoveTime(), 0f, 1f);
		float num2 = MathCommon.Lerp(0f, 1f, num);
		Coord.Y = StartFallingAnchorCoord.Y + (double)num2;
		UpdateMinoWorldLocation();
		if (num >= 1f)
		{
			ResetMoveData();
			if (!CheckCanMove(0, 1))
			{
				OnMoveFinished();
			}
		}
	}

	private bool CheckCanMove(int x, int y)
	{
		if (x == 0 && y == 0)
		{
			return false;
		}
		if (Coord.Y.Equals(MoveTargetY))
		{
			return false;
		}
		double x2 = Coord.X + (double)x;
		double y2 = Coord.Y + (double)y;
		if (SlidingBlocksModel.Instance.CheckBeyondGrid(x2, y2))
		{
			return false;
		}
		return true;
	}

	private void OnMoveFinished()
	{
		State = EMinoState.Static;
		CurFallingTime = 0f;
		UnRegisterTick();
		FallPromise?.SetResult(true);
	}

	private bool CheckSqueezePlayer(double minoNextCoordX, double minoNextCoordY)
	{
		SlidingBlocksModel instance = SlidingBlocksModel.Instance;
		if (!instance.CheckGridOccupiedUnderPlayer())
		{
			return false;
		}
		Vector2D playerCoord = instance.GameData.PlayerCoord;
		if (playerCoord.X.Equals(minoNextCoordX))
		{
			return playerCoord.Y.Equals(minoNextCoordY);
		}
		return false;
	}

	private void UpdateMinoWorldLocation()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		AActor cubeActor = CubeActor;
		if (cubeActor == null || !((UnrealObject)cubeActor).IsValid())
		{
			Log instance = Log.Instance;
			(string, object) reference = ("coordinate", $"{Coord.X},{Coord.Y}");
			instance.Error((ELogModule)329, (ELogAuthor)19, "更新Cube坐标失败：CubeActor不存在", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			Transform originTransform = SlidingBlocksModel.Instance.GameData.OriginTransform;
			SlidingBlocksUtil.GetWorldLocationByCoord(Coord.X, Coord.Y, originTransform, CacheVector);
			CubeActor.D_K2_SetActorLocation(CacheVector.ToUeVector(false), true, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_minoIndex = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		_minoIndex = 0;
	}
}
