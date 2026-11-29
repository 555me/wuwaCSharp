using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Gameplay.Tetris;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class Tetromino
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass54_0
	{
		public UniTaskCompletionSource promise;

		internal void _003CCheckAndSpawnLockEffect_003Eb__0(ELoadEffectResult _, int _)
		{
			promise.TrySetResult();
		}

		internal void _003CCheckAndSpawnLockEffect_003Eb__1(float _)
		{
			promise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckAndSpawnLockEffect_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public double x;

		public double y;

		public SlidingBlocksGameData gameData;

		private _003C_003Ec__DisplayClass54_0 _003C_003E8__1;

		private int _003CeffectHandle_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected Obj, but got Unknown
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Expected Obj, but got Unknown
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected Obj, but got Unknown
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0152;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0238;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass54_0();
				UniTask task;
				if (SlidingBlocksModel.Instance.CheckGridOccupiedUnderCoord(x, y))
				{
					string tetrominoLockEffectPath = SlidingBlocksGlobal.GetTetrominoLockEffectPath(gameData.PlayMode);
					Vector worldLocationByCoord = SlidingBlocksUtil.GetWorldLocationByCoord(x, y, gameData.OriginTransform);
					_003C_003E8__1.promise = new UniTaskCompletionSource();
					EffectSystem instance = EffectSystem.Instance;
					UWorld? world = GlobalData.World;
					FQuat val2 = gameData.OriginTransform.GetRotation().ToUeQuat();
					FVectorDouble val3 = worldLocationByCoord.ToUeVector(false);
					FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
					_003CeffectHandle_003E5__2 = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val2, ref val3, ref val4)), tetrominoLockEffectPath, "CheckAndSpawnLockEffect", null, EEffectType.Scene, null, (ELoadEffectResult _, int _) =>
					{
						_003C_003E8__1.promise.TrySetResult();
					});
					task = _003C_003E8__1.promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckAndSpawnLockEffect_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0152;
				}
				goto end_IL_0007;
				IL_0238:
				val.GetResult();
				goto IL_023f;
				IL_0152:
				val.GetResult();
				float num2 = 0f;
				UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(_003CeffectHandle_003E5__2);
				if (effectModel != null)
				{
					float startTime = effectModel.StartTime;
					num2 = Math.Max(num2, startTime);
				}
				if (num2 != 0f)
				{
					_003C_003E8__1.promise = new UniTaskCompletionSource();
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						_003C_003E8__1.promise.TrySetResult();
					}), num2 * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
					task = _003C_003E8__1.promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckAndSpawnLockEffect_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0238;
				}
				goto IL_023f;
				IL_023f:
				EffectSystem.Instance.StopEffectById(_003CeffectHandle_003E5__2, "Tetromino.CheckAndSpawnLockEffect", immediately: true);
				end_IL_0007:;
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
	private struct _003CCreateAndPlaySpawnEffect_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Tetromino _003C_003E4__this;

		private List<int> _003CeffectHandles_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected Obj, but got Unknown
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Expected Obj, but got Unknown
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Expected Obj, but got Unknown
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Tetromino tetromino = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val5;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02d2;
					}
					SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
					List<UniTask> list = new List<UniTask>();
					_003CeffectHandles_003E5__2 = new List<int>();
					Dictionary<string, Mino>.ValueCollection.Enumerator enumerator = tetromino.MinoDataMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Mino current = enumerator.Current;
							tetromino.GetMinoCoordInGrid(current.Coord.X, current.Coord.Y, tetromino.TempMinoCoord);
							Vector worldLocationByCoord = SlidingBlocksUtil.GetWorldLocationByCoord(tetromino.TempMinoCoord.X, tetromino.TempMinoCoord.Y, gameData.OriginTransform);
							UniTaskCompletionSource promise = new UniTaskCompletionSource();
							string tetrominoSpawnEffectPath = SlidingBlocksGlobal.GetTetrominoSpawnEffectPath(gameData.PlayMode);
							EffectSystem instance = EffectSystem.Instance;
							UWorld? world = GlobalData.World;
							FQuat val2 = gameData.OriginTransform.GetRotation().ToUeQuat();
							FVectorDouble val3 = worldLocationByCoord.ToUeVector(false);
							FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
							int item = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val2, ref val3, ref val4)), tetrominoSpawnEffectPath, "CreateAndPlaySpawnEffect", null, EEffectType.Scene, null, (ELoadEffectResult _, int _) =>
							{
								promise.TrySetResult();
							});
							list.Add(promise.Task);
							_003CeffectHandles_003E5__2.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val5 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAndPlaySpawnEffect_003Ed__41>(ref val, ref this);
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
				if (_003CeffectHandles_003E5__2.Count != 0)
				{
					float num2 = 0f;
					UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(_003CeffectHandles_003E5__2[0]);
					if (effectModel != null)
					{
						float startTime = effectModel.StartTime;
						num2 = Math.Max(num2, startTime);
					}
					if (num2 != 0f)
					{
						UniTaskCompletionSource promise2 = new UniTaskCompletionSource();
						TimerSystem.Instance.Delay((TTimerAction)((float _) =>
						{
							promise2.TrySetResult();
						}), num2 * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
						val5 = promise2.Task;
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAndPlaySpawnEffect_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_02d2;
					}
					goto IL_02d9;
				}
				goto end_IL_000e;
				IL_02d9:
				List<int>.Enumerator enumerator2 = _003CeffectHandles_003E5__2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						int current2 = enumerator2.Current;
						EffectSystem.Instance.StopEffectById(current2, "Tetromino.CheckAndSpawnLockEffect", immediately: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				goto end_IL_000e;
				IL_02d2:
				val.GetResult();
				goto IL_02d9;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CeffectHandles_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CeffectHandles_003E5__2 = null;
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
	private struct _003COnFallingFinished_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Tetromino _003C_003E4__this;

		public SlidingBlocksGameData gameData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Invalid comparison between Unknown and I4
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Tetromino tetromino = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01df;
				}
				if (!tetromino.ExecutedFallFinished)
				{
					tetromino.ExecutedFallFinished = true;
					EffectSystem.Instance.StopEffectById(tetromino.MoveTrailEffectHandle, "Tetromino.OnFallingFinished", immediately: true);
					List<UniTask> list = new List<UniTask>();
					Dictionary<string, Mino>.ValueCollection.Enumerator enumerator = tetromino.MinoDataMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Mino current = enumerator.Current;
							tetromino.GetMinoCoordInGrid(current.Coord.X, current.Coord.Y, current.Coord);
							bool flag = gameData.AddMinoData(current.Coord.X, current.Coord.Y, current, SlidingBlocksDefine.EAddMinoReason.TetrominoLock);
							if ((int)gameData.PlayMode == 2 || flag || !(current.Coord.Y < 0.0))
							{
								list.Add(CheckAndSpawnLockEffect(gameData, current.Coord.X, current.Coord.Y));
								continue;
							}
							SlidingBlocksController.Instance.SendGameEnd(SlidingBlocksDefine.EGameEndReason.MinoOverHeight);
							goto end_IL_000e;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					SlidingBlocksModel.Instance.SetCurTetromino(null);
					gameData.NextTetrominoSpawnCd = SlidingBlocksGlobal.Setting.SpawnNextTetrominoInterval * (float)TimeUtil.Instance.InverseMillisecond;
					if (list.Count > 0)
					{
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnFallingFinished_003Ed__53>(ref val, ref this);
							return;
						}
						goto IL_01df;
					}
					goto IL_01e6;
				}
				goto end_IL_000e;
				IL_01df:
				val.GetResult();
				goto IL_01e6;
				IL_01e6:
				gameData.RemoveTetromino(tetromino);
				tetromino.SetState(ETetrominoState.Lock);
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

	private ETetrominoState State;

	private SlidingBlocksDefine.ETetrominoBorad BoardType;

	public readonly Vector2D AnchorCoord = Vector2D.Create();

	public readonly Vector2D AnchorLocalCoord = Vector2D.Create();

	public readonly Vector2D GeometricConfigCoord = Vector2D.Create();

	private double AnchorFallingTargetCoordY;

	private double CurFallSpeed;

	private int MoveTrailEffectHandle;

	private bool ExecutedFallFinished;

	private readonly Vector2D TempMinoCoord = Vector2D.Create();

	private readonly Dictionary<string, Mino> TempMinoDataMap = new Dictionary<string, Mino>();

	private readonly Vector CacheVector = Vector.Create();

	private readonly Vector2D CacheVector2D = Vector2D.Create();

	public readonly SlidingBlocksDefine.ETetrominoType TetrominoType;

	private readonly SlidingBlocksDefine.ETetrominoRotateState InitRotateState;

	private readonly float InitFallSpeed;

	private readonly float FallAcceleration;

	private readonly ETetrominoState InitState;

	public Dictionary<string, Mino> MinoDataMap { get; } = new Dictionary<string, Mino>();

	public Transform OriginTransform => SlidingBlocksModel.Instance.GameData.OriginTransform;

	public float RemainAimTime { get; private set; }

	public SlidingBlocksDefine.ETetrominoRotateState RotateState { get; private set; }

	public Mino? GeometricCenterMino { get; private set; }

	public Tetromino(SlidingBlocksDefine.ETetrominoType tetrominoType, SlidingBlocksDefine.ETetrominoBorad boardType, SlidingBlocksDefine.ETetrominoRotateState initRotateState, float initFallSpeed, float fallAcceleration, ETetrominoState initState, float prepareTime)
	{
		TetrominoType = tetrominoType;
		BoardType = boardType;
		InitRotateState = initRotateState;
		InitFallSpeed = initFallSpeed;
		FallAcceleration = fallAcceleration;
		InitState = initState;
		RemainAimTime = prepareTime * (float)TimeUtil.Instance.InverseMillisecond;
		CurFallSpeed = InitFallSpeed;
	}

	public void Clear()
	{
		foreach (Mino value in MinoDataMap.Values)
		{
			SlidingBlocksUtil.DestroyCube(value.CubeActor);
		}
		MinoDataMap.Clear();
		GeometricCenterMino = null;
	}

	public void Init(ITetrisBoard boardConfig, double geometricMinoX, double? geometricMinoY = null)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		InitAnchorLocalCoordinate();
		InitGeometricConfigCoord();
		InitAnchorCoordinate(geometricMinoX, geometricMinoY);
		SlidingBlocksUtil.FillMinoMapByGridConfig(boardConfig.Grids, boardConfig.BoardSize.X, AddMino);
		while (RotateState != InitRotateState)
		{
			Rotate(bKickWall: false);
		}
		KickWall();
		UniTaskExtensions.Forget(CreateAndPlaySpawnEffect());
		foreach (KeyValuePair<string, Mino> item in MinoDataMap)
		{
			item.Value.CubeActor.SetActorHiddenInGame(false);
		}
		State = InitState;
	}

	private void InitAnchorLocalCoordinate()
	{
		switch (BoardType)
		{
		case SlidingBlocksDefine.ETetrominoBorad.二乘二:
			AnchorLocalCoord.Set(1.0, 1.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.三乘三:
			AnchorLocalCoord.Set(1.5, 1.5);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.四乘四:
			AnchorLocalCoord.Set(2.0, 2.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.五乘五:
			AnchorLocalCoord.Set(2.5, 2.5);
			break;
		}
	}

	private void InitGeometricConfigCoord()
	{
		switch (BoardType)
		{
		case SlidingBlocksDefine.ETetrominoBorad.二乘二:
			GeometricConfigCoord.Set(0.0, 1.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.三乘三:
			GeometricConfigCoord.Set(1.0, 1.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.四乘四:
			GeometricConfigCoord.Set(1.0, 1.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.五乘五:
			GeometricConfigCoord.Set(2.0, 2.0);
			break;
		}
		if (TetrominoType == SlidingBlocksDefine.ETetrominoType.五连V块)
		{
			GeometricConfigCoord.Set(0.0, 2.0);
		}
		GeometricConfigCoord.X = SlidingBlocksUtil.ConvertConfigCoordToSmooth(GeometricConfigCoord.X);
		GeometricConfigCoord.Y = SlidingBlocksUtil.ConvertConfigCoordToSmooth(GeometricConfigCoord.Y);
	}

	private void InitAnchorCoordinate(double geometricMinoX, double? geometricMinoY = null)
	{
		switch (BoardType)
		{
		case SlidingBlocksDefine.ETetrominoBorad.二乘二:
			AnchorCoord.Set(Math.Ceiling(geometricMinoX), geometricMinoY.HasValue ? Math.Ceiling(geometricMinoY.Value) : (-1.0));
			break;
		case SlidingBlocksDefine.ETetrominoBorad.三乘三:
			AnchorCoord.Set(geometricMinoX, geometricMinoY ?? (-0.5));
			break;
		case SlidingBlocksDefine.ETetrominoBorad.四乘四:
			AnchorCoord.Set(Math.Ceiling(geometricMinoX), geometricMinoY.HasValue ? Math.Ceiling(geometricMinoY.Value) : 0.0);
			break;
		case SlidingBlocksDefine.ETetrominoBorad.五乘五:
			AnchorCoord.Set(geometricMinoX, geometricMinoY ?? (-0.5));
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateAndPlaySpawnEffect_003Ed__41))]
	private UniTask CreateAndPlaySpawnEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAndPlaySpawnEffect_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAndPlaySpawnEffect_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateTrailEffect()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		string moveTrailEffectPath = SlidingBlocksGlobal.GetMoveTrailEffectPath(SlidingBlocksModel.Instance.GameData.PlayMode);
		MoveTrailEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(OriginTransform.ToUeTransform()), moveTrailEffectPath, "Tetromino.Init");
		EffectSystem.Instance.RegisterCustomCheckOwnerFunc(MoveTrailEffectHandle, (int _) => State >= ETetrominoState.PlayLockEffect);
	}

	private void AddMino(string styleName, double x, double y)
	{
		double num = x - AnchorLocalCoord.X;
		double num2 = y - AnchorLocalCoord.Y;
		SlidingBlocksModel instance = SlidingBlocksModel.Instance;
		GetMinoCoordInGrid(num, num2, CacheVector2D);
		AActor val = SlidingBlocksUtil.CreateDynamicCube(styleName, CacheVector2D.X, CacheVector2D.Y, OriginTransform, instance.BoxMeshCache);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("styleName", styleName);
			buffer[1] = ("coord", $"({num},{num2})");
			instance2.Error((ELogModule)329, (ELogAuthor)19, "Tetromino.AddMino：创建cubeActor失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			val.SetActorHiddenInGame(true);
			Mino mino = new Mino(styleName, Vector2D.Create(num, num2), val, SlidingBlocksDefine.EMinoParent.Tetromino);
			MinoDataMap.Add(SlidingBlocksUtil.GetCoordKey(num, num2), mino);
			if (GeometricConfigCoord.X == x && GeometricConfigCoord.Y == y)
			{
				GeometricCenterMino = mino;
			}
		}
	}

	public void OnTick(float delta, SlidingBlocksGameData gameData)
	{
		UpdateByState(delta, gameData);
	}

	private void UpdateByState(float delta, SlidingBlocksGameData gameData)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		switch (State)
		{
		case ETetrominoState.Aiming:
			UpdateAiming(delta, gameData);
			break;
		case ETetrominoState.InitFallData:
			gameData.Score += Math.Floor((double)RemainAimTime * TimeUtil.Instance.Millisecond);
			InitFallData(AnchorCoord.Y + 1.0);
			SlidingBlocksController.OpenAudio(gameData.AudioData.TetrominoStartFallAudio);
			break;
		case ETetrominoState.Falling:
			UpdateFalling(delta, gameData);
			break;
		case ETetrominoState.PlayLockEffect:
			UniTaskExtensions.Forget(OnFallingFinished(gameData));
			break;
		case ETetrominoState.Init:
		case ETetrominoState.WaitFallingEvent:
		case ETetrominoState.Lock:
			break;
		}
	}

	private void UpdateAiming(float delta, SlidingBlocksGameData gameData)
	{
		UpdateCoordByPlayer(gameData);
		if (!gameData.IsProcessLineClear)
		{
			RemainAimTime -= delta;
			if (RemainAimTime <= 0f)
			{
				RemainAimTime = 0f;
				SetState(ETetrominoState.InitFallData);
			}
		}
	}

	private void UpdateCoordByPlayer(SlidingBlocksGameData gameData)
	{
		double num = SlidingBlocksUtil.StandardSmoothCoordToCellCenter(gameData.PlayerCoord.X);
		Vector2D val = GeometricCenterMino?.Coord;
		if (val != null)
		{
			GetMinoCoordInGrid(val.X, val.Y, CacheVector2D);
		}
		double num2 = num - CacheVector2D.X;
		double value = AnchorCoord.X + num2;
		CalculateKickWallMoveOffset(CacheVector2D, value, AnchorCoord.Y);
		if (MoveByStep(num2 + CacheVector2D.X, CacheVector2D.Y))
		{
			SlidingBlocksController.OpenAudio(gameData.AudioData.RotateAudio);
		}
	}

	public void SkipAimingStage()
	{
		SetState(ETetrominoState.InitFallData);
	}

	private bool InitFallData(double nextStep)
	{
		if (CheckCanMove(AnchorCoord.X, nextStep) != SlidingBlocksDefine.ECheckCanMoveResult.None)
		{
			SetState(ETetrominoState.PlayLockEffect);
			return false;
		}
		AnchorFallingTargetCoordY = nextStep;
		SetState(ETetrominoState.Falling);
		return true;
	}

	private void UpdateFalling(float delta, SlidingBlocksGameData gameData)
	{
		double num = MathCommon.Clamp(UpdateFallSpeed(delta) * (double)delta * TimeUtil.Instance.Millisecond, 0.0, 1.0);
		double num2 = AnchorCoord.Y + num;
		if (num2 < AnchorFallingTargetCoordY)
		{
			if (CheckSqueezePlayer(gameData.PlayerCoord, AnchorCoord.X, AnchorFallingTargetCoordY))
			{
				EventSystem.Instance.Emit(EEventName.SlidingBlockSqueezePlayer);
			}
			AnchorCoord.Y = num2;
		}
		else
		{
			double anchorFallingTargetCoordY = AnchorFallingTargetCoordY;
			AnchorCoord.Y = ((!InitFallData(AnchorFallingTargetCoordY + 1.0)) ? anchorFallingTargetCoordY : num2);
		}
		UpdateTetrominoWorldLocation();
		UpdateTrailEffectPosition();
		if (State == ETetrominoState.PlayLockEffect)
		{
			UpdateByState(delta, gameData);
		}
	}

	private void UpdateTrailEffectPosition()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(MoveTrailEffectHandle);
		if (effectActor.IsValid())
		{
			SlidingBlocksUtil.GetWorldLocationByCoord(AnchorCoord.X, AnchorCoord.Y, OriginTransform, CacheVector);
			effectActor.D_K2_SetActorLocation(CacheVector.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
		}
	}

	private double UpdateFallSpeed(float delta)
	{
		if (FallAcceleration == 0f)
		{
			return InitFallSpeed;
		}
		CurFallSpeed += (double)(delta * FallAcceleration) * TimeUtil.Instance.Millisecond;
		return CurFallSpeed;
	}

	[AsyncStateMachine(typeof(_003COnFallingFinished_003Ed__53))]
	private UniTask OnFallingFinished(SlidingBlocksGameData gameData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnFallingFinished_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameData = gameData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnFallingFinished_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckAndSpawnLockEffect_003Ed__54))]
	private static UniTask CheckAndSpawnLockEffect(SlidingBlocksGameData gameData, double x, double y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckAndSpawnLockEffect_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.gameData = gameData;
		obj.x = x;
		obj.y = y;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckAndSpawnLockEffect_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool MoveByStep(double x, double y)
	{
		if (!CheckCanMoveByMoveStep(x, y))
		{
			return false;
		}
		Vector2D anchorCoord = AnchorCoord;
		anchorCoord.X += x;
		Vector2D anchorCoord2 = AnchorCoord;
		anchorCoord2.Y += y;
		UpdateTetrominoWorldLocation();
		return true;
	}

	private bool CheckCanMoveByMoveStep(double x, double y)
	{
		if (x == 0.0 && y == 0.0)
		{
			return false;
		}
		return CheckCanMove(AnchorCoord.X + x, AnchorCoord.Y + y) == SlidingBlocksDefine.ECheckCanMoveResult.None;
	}

	private SlidingBlocksDefine.ECheckCanMoveResult CheckCanMove(double anchorCoordX, double anchorCoordY)
	{
		SlidingBlocksModel instance = SlidingBlocksModel.Instance;
		foreach (Mino value in MinoDataMap.Values)
		{
			GetMinoCoordInGrid(value.Coord.X, value.Coord.Y, TempMinoCoord, anchorCoordX, anchorCoordY);
			if (instance.CheckBeyondGrid(TempMinoCoord.X, TempMinoCoord.Y))
			{
				return SlidingBlocksDefine.ECheckCanMoveResult.BeyondGrid;
			}
			if (instance.CheckGridOccupied(TempMinoCoord.X, TempMinoCoord.Y))
			{
				return SlidingBlocksDefine.ECheckCanMoveResult.Occupation;
			}
		}
		return SlidingBlocksDefine.ECheckCanMoveResult.None;
	}

	private void UpdateTetrominoWorldLocation()
	{
		foreach (Mino value in MinoDataMap.Values)
		{
			GetMinoCoordInGrid(value.Coord.X, value.Coord.Y, TempMinoCoord);
			UpdateMinoWorldLocation(value, TempMinoCoord.X, TempMinoCoord.Y);
		}
	}

	private bool CheckSqueezePlayer(Vector2D playerCoord, double nextStepAnchorCoordX, double nextStepAnchorCoordY)
	{
		Mino nextStepOverlapPlayerMino = GetNextStepOverlapPlayerMino(playerCoord, nextStepAnchorCoordX, nextStepAnchorCoordY);
		if (SlidingBlocksModel.Instance.CheckGridOccupiedUnderPlayer())
		{
			return nextStepOverlapPlayerMino != null;
		}
		if (nextStepOverlapPlayerMino == null)
		{
			return false;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent(typeof(CharacterClimbComponent)) : null);
		}
		if (!(obj is CharacterClimbComponent characterClimbComponent))
		{
			return false;
		}
		EClimbState eClimbState = characterClimbComponent.GetTsClimbState()?.攀爬状态 ?? EClimbState.无;
		if (eClimbState != EClimbState.攀爬中 && eClimbState != EClimbState.进入攀爬)
		{
			return false;
		}
		characterClimbComponent.ClimbPress(pressed: false);
		return false;
	}

	private Mino? GetNextStepOverlapPlayerMino(Vector2D playerCoord, double nextStepAnchorCoordX, double nextStepAnchorCoordY)
	{
		foreach (Mino value in MinoDataMap.Values)
		{
			GetMinoCoordInGrid(value.Coord.X, value.Coord.Y, TempMinoCoord, nextStepAnchorCoordX, nextStepAnchorCoordY);
			TempMinoCoord.Set(TempMinoCoord.X, TempMinoCoord.Y);
			if (playerCoord.Equals(TempMinoCoord, 9.999999747378752E-05))
			{
				return value;
			}
		}
		return null;
	}

	public bool Rotate(bool bKickWall = true)
	{
		bool flag = CheckCanRotate();
		if (flag)
		{
			TempMinoDataMap.Clear();
			foreach (Mino value in MinoDataMap.Values)
			{
				GetMinoAfterRotateOffset(value, TempMinoCoord);
				value.Coord.Set(TempMinoCoord.X, TempMinoCoord.Y);
				string coordKey = SlidingBlocksUtil.GetCoordKey(TempMinoCoord.X, TempMinoCoord.Y);
				TempMinoDataMap[coordKey] = value;
			}
			MinoDataMap.Clear();
			foreach (var (key, mino2) in TempMinoDataMap)
			{
				MinoDataMap.Add(key, mino2);
				GetMinoCoordInGrid(mino2.Coord.X, mino2.Coord.Y, TempMinoCoord);
			}
			if (bKickWall)
			{
				KickWall();
			}
			UpdateTetrominoWorldLocation();
		}
		RotateState = (SlidingBlocksDefine.ETetrominoRotateState)((int)(RotateState + 1) % 4);
		return flag;
	}

	private bool CheckCanRotate()
	{
		return TetrominoType != SlidingBlocksDefine.ETetrominoType.O块;
	}

	public void GetMinoAfterRotateOffset(Mino minoData, Vector2D @out)
	{
		if (TetrominoType == SlidingBlocksDefine.ETetrominoType.I块)
		{
			GetOffsetBeforeRotateForI(CacheVector2D);
			double localCoordX = minoData.Coord.X - CacheVector2D.X;
			double localCoordY = minoData.Coord.Y - CacheVector2D.Y;
			RotateWithLocalCoord(localCoordX, localCoordY, @out);
			RotateWithLocalCoord(CacheVector2D.X, CacheVector2D.Y, CacheVector2D);
			@out.AdditionEqual(CacheVector2D);
		}
		else
		{
			RotateWithLocalCoord(minoData.Coord.X, minoData.Coord.Y, @out);
		}
	}

	private void GetOffsetBeforeRotateForI(Vector2D outVec)
	{
		switch (RotateState)
		{
		case SlidingBlocksDefine.ETetrominoRotateState.角度0:
			outVec.Set(0.0, 0.5);
			break;
		case SlidingBlocksDefine.ETetrominoRotateState.角度90:
			outVec.Set(-0.5, 0.0);
			break;
		case SlidingBlocksDefine.ETetrominoRotateState.角度180:
			outVec.Set(0.0, -0.5);
			break;
		case SlidingBlocksDefine.ETetrominoRotateState.角度270:
			outVec.Set(0.5, 0.0);
			break;
		}
	}

	private static void RotateWithLocalCoord(double localCoordX, double localCoordY, Vector2D outVec, bool bClockwise = true)
	{
		if (bClockwise)
		{
			outVec.Set(0.0 - localCoordY, localCoordX);
		}
		else
		{
			outVec.Set(localCoordY, 0.0 - localCoordX);
		}
	}

	private void CalculateKickWallMoveOffset(Vector2D @out, double? anchorCoordX = null, double? anchorCoordY = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		Bp_Tetris_C setting = SlidingBlocksGlobal.Setting;
		SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
		double gridMinX = gameData.GridMinX;
		double gridMaxX = gameData.GridMaxX;
		double num = gameData.GridMinY;
		double num2 = (double)setting.PrepareAreaMaxY - 0.5;
		bool flag = (int)gameData.PlayMode == 2;
		if (flag)
		{
			num = 0.5;
			num2 = gameData.GridSize.Y - 0.5;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (var (_, mino2) in MinoDataMap)
		{
			GetMinoCoordInGrid(mino2.Coord.X, mino2.Coord.Y, TempMinoCoord, anchorCoordX, anchorCoordY);
			double num5 = 0.0;
			if (TempMinoCoord.X < gridMinX)
			{
				num5 = gridMinX - TempMinoCoord.X;
			}
			else if (TempMinoCoord.X > gridMaxX)
			{
				num5 = gridMaxX - TempMinoCoord.X;
			}
			if (Math.Abs(num5) > Math.Abs(num3))
			{
				num3 = num5;
			}
			double num6 = 0.0;
			if (TempMinoCoord.Y < num)
			{
				num6 = num - TempMinoCoord.Y;
			}
			else if (TempMinoCoord.Y > num2)
			{
				num6 = num2 - TempMinoCoord.Y;
			}
			if (Math.Abs(num6) > Math.Abs(num4))
			{
				num4 = num6;
			}
		}
		@out.Set(num3, num4);
		if (!flag)
		{
			double num7 = AttachBottom(anchorCoordX, anchorCoordY);
			@out.Y += num7;
		}
	}

	private double AttachBottom(double? anchorCoordX, double? anchorCoordY)
	{
		Bp_Tetris_C setting = SlidingBlocksGlobal.Setting;
		double num = (double)setting.PrepareAreaMinY + 0.5;
		foreach (var (_, mino2) in MinoDataMap)
		{
			GetMinoCoordInGrid(mino2.Coord.X, mino2.Coord.Y, TempMinoCoord, anchorCoordX, anchorCoordY);
			if (TempMinoCoord.Y > num)
			{
				num = TempMinoCoord.Y;
			}
		}
		double num2 = (double)setting.PrepareAreaMaxY - 0.5;
		if (num >= num2)
		{
			return 0.0;
		}
		return num2 - num;
	}

	private bool KickWall(double? anchorCoordX = null, double? anchorCoordY = null)
	{
		CalculateKickWallMoveOffset(CacheVector2D, anchorCoordX, anchorCoordY);
		return MoveByStep(CacheVector2D.X, CacheVector2D.Y);
	}

	public void GetMinoCoordInGrid(double minoLocalCoordX, double minoLocalCoordY, Vector2D outVec, double? anchorCoordX = null, double? anchorCoordY = null)
	{
		double num = anchorCoordX ?? AnchorCoord.X;
		double num2 = anchorCoordY ?? AnchorCoord.Y;
		outVec.Set(num + minoLocalCoordX, num2 + minoLocalCoordY);
	}

	public void UpdateMinoWorldLocation(Mino minoData, double coordX, double coordY)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SlidingBlocksUtil.GetWorldLocationByCoord(coordX, coordY, OriginTransform, CacheVector);
		AActor cubeActor = minoData.CubeActor;
		if (cubeActor != null)
		{
			cubeActor.D_K2_SetActorLocation(CacheVector.ToUeVector(false), true, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public ETetrominoState GetState()
	{
		return State;
	}

	public void SetState(ETetrominoState value)
	{
		State = value;
	}
}
