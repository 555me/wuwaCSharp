using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class TetrisGridColumn(SlidingBlocksGameData gameData, double columnIndex)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSingleMinoTryFall_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Mino mino;

		public double targetY;

		public TetrisGridColumn _003C_003E4__this;

		private double _003ColdX_003E5__2;

		private double _003ColdY_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisGridColumn tetrisGridColumn = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003ColdX_003E5__2 = mino.Coord.X;
					_003ColdY_003E5__3 = mino.Coord.Y;
					val = mino.TryFall(targetY).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSingleMinoTryFall_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					tetrisGridColumn.GameData.RemoveMinoData(_003ColdX_003E5__2, _003ColdY_003E5__3, SlidingBlocksDefine.ERemoveMinoReason.LineClearFall);
					tetrisGridColumn.GameData.AddMinoData(mino.Coord.X, mino.Coord.Y, mino, SlidingBlocksDefine.EAddMinoReason.LineClearFall);
				}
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
	private struct _003CTryFall_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisGridColumn _003C_003E4__this;

		public List<double> clearLineIndexArr;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisGridColumn tetrisGridColumn = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisGridColumn.RecordFallStep.Clear();
					for (double num2 = tetrisGridColumn.GameData.GridSize.Y; num2 >= 1.0; num2--)
					{
						double key = num2 - 0.5;
						Mino valueOrDefault = tetrisGridColumn.MinoDataMap.GetValueOrDefault(key);
						if (valueOrDefault != null)
						{
							int num3 = 0;
							List<double>.Enumerator enumerator = clearLineIndexArr.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									double current = enumerator.Current;
									if (valueOrDefault.Coord.Y < current)
									{
										num3++;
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
							if (num3 > 0)
							{
								tetrisGridColumn.RecordFallStep[valueOrDefault] = num3;
							}
						}
					}
					List<UniTask> list = new List<UniTask>();
					Dictionary<Mino, int>.Enumerator enumerator2 = tetrisGridColumn.RecordFallStep.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<Mino, int> current2 = enumerator2.Current;
							list.Add(tetrisGridColumn.SingleMinoTryFall(current2.Key, current2.Key.Coord.Y + (double)current2.Value));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryFall_003Ed__10>(ref val2, ref this);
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

	private readonly Dictionary<double, Mino> MinoDataMap = new Dictionary<double, Mino>();

	private readonly Dictionary<Mino, int> RecordFallStep = new Dictionary<Mino, int>();

	public readonly SlidingBlocksGameData GameData = gameData;

	public readonly double ColumnIndex = columnIndex;

	public void Clear()
	{
		foreach (KeyValuePair<double, Mino> item in MinoDataMap)
		{
			SlidingBlocksUtil.DestroyCube(item.Value.CubeActor);
		}
		MinoDataMap.Clear();
	}

	public bool AddData(double y, Mino minoData)
	{
		if (MinoDataMap.TryAdd(y, minoData))
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("x", ColumnIndex);
		buffer[1] = ("y", y);
		instance.Error((ELogModule)326, (ELogAuthor)19, "AddColumnFailed:重复添加", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public bool RemoveData(double y)
	{
		return MinoDataMap.Remove(y);
	}

	public bool CheckOccupied(double y)
	{
		double key = SlidingBlocksUtil.MapToHalfInteger(y);
		return MinoDataMap.ContainsKey(key);
	}

	public double FindUnoccupiedGrid(double y)
	{
		double num = SlidingBlocksUtil.MapToHalfInteger(y);
		bool flag = true;
		while (flag)
		{
			flag = MinoDataMap.ContainsKey(num);
			num--;
		}
		return ++num;
	}

	[AsyncStateMachine(typeof(_003CTryFall_003Ed__10))]
	public UniTask TryFall(List<double> clearLineIndexArr)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryFall_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.clearLineIndexArr = clearLineIndexArr;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryFall_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSingleMinoTryFall_003Ed__11))]
	private UniTask SingleMinoTryFall(Mino mino, double targetY)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSingleMinoTryFall_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mino = mino;
		obj.targetY = targetY;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSingleMinoTryFall_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DrawDebug(FLinearColor color)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<double, Mino> item in MinoDataMap)
		{
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, item.Value.CubeActor.D_K2_GetActorLocation(), $"x:{item.Value.Coord.X:F2}", (AActor)null, (Nullable)color, 0f);
		}
	}
}
