using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class TetrisGridRow(SlidingBlocksGameData gameData, double rowIndex, double rowSize)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCubeDestroyEffectAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ItemMaterialControllerActorData> _003C_003Et__builder;

		public Action<ItemMaterialControllerActorData> callback;

		public string path;

		private Awaiter<ItemMaterialControllerActorData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemMaterialControllerActorData result;
			try
			{
				Awaiter<ItemMaterialControllerActorData> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				Action<ItemMaterialControllerActorData> callback = this.callback;
				if (path != null && !StringUtils.IsBlank(path))
				{
					CustomPromise<ItemMaterialControllerActorData?> promise = new CustomPromise<ItemMaterialControllerActorData>();
					ResourceSystem.Instance.LoadAsync<ItemMaterialControllerActorData>(path, (Action<ItemMaterialControllerActorData, string>)((ItemMaterialControllerActorData? asset, string _) =>
					{
						callback(asset);
						promise.SetResult(asset);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ItemMaterialControllerActorData>, _003CLoadCubeDestroyEffectAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				result = null;
				goto end_IL_0007;
				IL_00c4:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CSpawnLineClearEffect_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public TetrisGridRow _003C_003E4__this;

		private int _003Chandle_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected Obj, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisGridRow tetrisGridRow = _003C_003E4__this;
			int result;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					string lineClearEffectPath = SlidingBlocksGlobal.GetLineClearEffectPath(tetrisGridRow.GameData.PlayMode);
					Vector worldLocationByCoord = SlidingBlocksUtil.GetWorldLocationByCoord(tetrisGridRow.GameData.GridSize.X / 2.0, tetrisGridRow.RowIndex, tetrisGridRow.GameData.OriginTransform);
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					EffectSystem instance = EffectSystem.Instance;
					UWorld? world = GlobalData.World;
					FQuat val = tetrisGridRow.GameData.OriginTransform.GetRotation().ToUeQuat();
					FVectorDouble val2 = worldLocationByCoord.ToUeVector(false);
					FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
					_003Chandle_003E5__2 = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val, ref val2, ref val3)), lineClearEffectPath, "SpawnLineClearEffect", null, EEffectType.Scene, null, (ELoadEffectResult ret, int _) =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val4 = task.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnLineClearEffect_003Ed__12>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
				result = _003Chandle_003E5__2;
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
	private struct _003CTryExecuteLineClear_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisGridRow _003C_003E4__this;

		public SlidingBlocksGameData gameData;

		private int _003CeffectHandle_003E5__2;

		private List<double> _003CtoRemove_003E5__3;

		private float _003CdelayTime_003E5__4;

		private Awaiter<int> _003C_003Eu__1;

		private Awaiter<ItemMaterialControllerActorData[]> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Expected Obj, but got Unknown
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Expected Obj, but got Unknown
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisGridRow tetrisGridRow = _003C_003E4__this;
			try
			{
				Awaiter<int> val3;
				Awaiter<ItemMaterialControllerActorData[]> val2;
				Awaiter val;
				int result;
				List<UniTask<ItemMaterialControllerActorData>> list;
				UEffectModelBase effectModel;
				UniTaskCompletionSource promise;
				UniTask task;
				List<double>.Enumerator enumerator;
				switch (num)
				{
				default:
					val3 = tetrisGridRow.SpawnLineClearEffect().GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CTryExecuteLineClear_003Ed__10>(ref val3, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02f0;
					}
					IL_02f0:
					val.GetResult();
					break;
					IL_007b:
					result = val3.GetResult();
					_003CeffectHandle_003E5__2 = result;
					_003CtoRemove_003E5__3 = new List<double>(tetrisGridRow.MinoDataMap.Keys);
					_003CdelayTime_003E5__4 = 0f;
					tetrisGridRow.MinoMaterialDataMap.Clear();
					list = new List<UniTask<ItemMaterialControllerActorData>>();
					enumerator = _003CtoRemove_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							TetrisGridRow tetrisGridRow2 = tetrisGridRow;
							double x = enumerator.Current;
							Mino minoData = tetrisGridRow.MinoDataMap[x];
							string minoDestroyEffectPath = SlidingBlocksGlobal.GetMinoDestroyEffectPath(gameData.PlayMode);
							UniTask<ItemMaterialControllerActorData> item = tetrisGridRow.LoadCubeDestroyEffectAsync(minoDestroyEffectPath, (ItemMaterialControllerActorData asset) =>
							{
								int value2 = ItemMaterialManager.Instance.AddMaterialData(minoData.CubeActor, asset);
								tetrisGridRow2.MinoMaterialDataMap.Add(x, value2);
							});
							list.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll<ItemMaterialControllerActorData>((IEnumerable<UniTask<ItemMaterialControllerActorData>>)list).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ItemMaterialControllerActorData[]>, _003CTryExecuteLineClear_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_01ac;
					IL_01ac:
					val2.GetResult();
					if (gameData.CubeDestroyEffect != null && ((UnrealObject)gameData.CubeDestroyEffect).IsValid())
					{
						_003CdelayTime_003E5__4 = gameData.CubeDestroyEffect.StartTime + gameData.CubeDestroyEffect.LoopTime + gameData.CubeDestroyEffect.EndTime;
					}
					effectModel = EffectSystem.Instance.GetEffectModel(_003CeffectHandle_003E5__2);
					if (effectModel != null)
					{
						float startTime = effectModel.StartTime;
						_003CdelayTime_003E5__4 = Math.Max(_003CdelayTime_003E5__4, startTime);
					}
					if (_003CdelayTime_003E5__4 == 0f)
					{
						break;
					}
					promise = new UniTaskCompletionSource();
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						promise.TrySetResult();
					}), _003CdelayTime_003E5__4 * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
					task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryExecuteLineClear_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_02f0;
				}
				EffectSystem.Instance.StopEffectById(_003CeffectHandle_003E5__2, "Tetromino.TryExecuteLineClear", immediately: true);
				enumerator = _003CtoRemove_003E5__3.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						double current = enumerator.Current;
						if (tetrisGridRow.MinoMaterialDataMap.TryGetValue(current, out var value))
						{
							ItemMaterialManager.Instance.DisableActorData(value);
						}
						Mino valueOrDefault = tetrisGridRow.MinoDataMap.GetValueOrDefault(current);
						if (valueOrDefault != null)
						{
							SlidingBlocksUtil.DestroyCube(valueOrDefault.CubeActor);
							tetrisGridRow.GameData.RemoveMinoData(valueOrDefault.Coord.X, tetrisGridRow.RowIndex, SlidingBlocksDefine.ERemoveMinoReason.LineClearFall);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtoRemove_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtoRemove_003E5__3 = null;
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

	private readonly Dictionary<double, Mino> MinoDataMap = new Dictionary<double, Mino>();

	private readonly Dictionary<double, int> MinoMaterialDataMap = new Dictionary<double, int>();

	public readonly SlidingBlocksGameData GameData = gameData;

	public readonly double RowIndex = rowIndex;

	public readonly double RowSize = rowSize;

	public void Clear()
	{
		MinoDataMap.Clear();
	}

	public bool AddData(double x, Mino minoData)
	{
		MinoDataMap[x] = minoData;
		return true;
	}

	public bool RemoveData(double x)
	{
		return MinoDataMap.Remove(x);
	}

	public bool CheckCanLineClear()
	{
		return (double)MinoDataMap.Count >= RowSize;
	}

	[AsyncStateMachine(typeof(_003CTryExecuteLineClear_003Ed__10))]
	public UniTask TryExecuteLineClear(SlidingBlocksGameData gameData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryExecuteLineClear_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameData = gameData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryExecuteLineClear_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckEmpty()
	{
		return MinoDataMap.Count == 0;
	}

	[AsyncStateMachine(typeof(_003CSpawnLineClearEffect_003Ed__12))]
	private UniTask<int> SpawnLineClearEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnLineClearEffect_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnLineClearEffect_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCubeDestroyEffectAsync_003Ed__13))]
	private UniTask<ItemMaterialControllerActorData?> LoadCubeDestroyEffectAsync(string? path, Action<ItemMaterialControllerActorData> callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCubeDestroyEffectAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ItemMaterialControllerActorData>.Create();
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCubeDestroyEffectAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DrawDebug(FLinearColor color)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<double, Mino> item in MinoDataMap)
		{
			Mino value = item.Value;
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, value.CubeActor.D_K2_GetActorLocation(), $"\n\ny:{value.Coord.Y:F2}", (AActor)null, (Nullable)color, 0f);
		}
	}
}
