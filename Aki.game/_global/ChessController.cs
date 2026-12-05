using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Controller(0)]
public class ChessController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChessItemPerformAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int type;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				ChessItem chessItem = ChessModel.Instance.GetChessItem(itemId);
				if (chessItem != null)
				{
					UniTask val2 = chessItem.PerformAsync(type);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChessItemPerformAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_0007;
				IL_0078:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CInitChessGameAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<IChessItemParams> chessItems;

		public EChessMode gameMode;

		public List<IChessboardPointParams> chessboardPoints;

		public int terminalPointId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				List<IChessItemParams>.Enumerator enumerator;
				if (num != 0)
				{
					ChessModel.Instance.ClearAll();
					List<long> list = new List<long>();
					enumerator = chessItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IChessItemParams current = enumerator.Current;
							list.Add(current.CreatureDataId);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTaskCompletionSource waitEntityPromise = new UniTaskCompletionSource();
					WaitEntityTask.Create("InitChessGame", list, (bool? _) =>
					{
						waitEntityPromise.TrySetResult();
					});
					UniTask task = waitEntityPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChessGameAsync_003Ed__0>(ref val, ref this);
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
				ChessModel.Instance.UpdateChessMode(gameMode);
				List<IChessboardPointParams>.Enumerator enumerator2 = chessboardPoints.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						IChessboardPointParams current2 = enumerator2.Current;
						ChessModel.Instance.AddChessboardPoint(current2.Id, current2.Location, current2.Rotation, current2.BackwardRotation, current2.SortIndex);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				enumerator = chessItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						IChessItemParams current3 = enumerator.Current;
						EntityHandle entity = CreatureModel.Instance.GetEntity(current3.CreatureDataId);
						if (entity != null && entity.IsInit)
						{
							ChessModel.Instance.AddChessItem(current3.Id, entity, current3.RotationIsForward);
							TeleportItemToPoint(current3.Id, current3.InitPointId);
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
				ChessModel.Instance.UpdateTerminalPoint(terminalPointId);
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
	private struct _003CMoveItemToPointAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int targetPointId;

		public bool isForward;

		private ChessItem _003Citem_003E5__2;

		private ChessboardPoint _003Cpoint_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				_003Citem_003E5__2 = ChessModel.Instance.GetChessItem(itemId);
				_003Cpoint_003E5__3 = ChessModel.Instance.GetChessboardPoint(targetPointId);
				if (_003Citem_003E5__2 != null && _003Cpoint_003E5__3 != null)
				{
					_003Citem_003E5__2.GetCurrentPoint()?.ItemLeave(_003Citem_003E5__2);
					bool flag = _003Citem_003E5__2.RotationIsForward();
					bool performIsForward = isForward == flag;
					(Vector, Rotator) moveLocationAndRotator = _003Cpoint_003E5__3.GetMoveLocationAndRotator(flag);
					UniTask val2 = _003Citem_003E5__2.MoveAsync(moveLocationAndRotator.Item1, moveLocationAndRotator.Item2, performIsForward);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveItemToPointAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_00fb;
				}
				goto end_IL_0007;
				IL_00fb:
				val.GetResult();
				_003Cpoint_003E5__3.ItemEnter(_003Citem_003E5__2);
				AfterUpdateItem();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003Cpoint_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003Cpoint_003E5__3 = null;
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

	private static ChessController? _Instance;

	public static ChessController Instance => _Instance;

	[AsyncStateMachine(typeof(_003CInitChessGameAsync_003Ed__0))]
	public UniTask InitChessGameAsync(List<IChessboardPointParams> chessboardPoints, List<IChessItemParams> chessItems, int terminalPointId, EChessMode gameMode = EChessMode.Stackable)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChessGameAsync_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.chessboardPoints = chessboardPoints;
		obj.chessItems = chessItems;
		obj.terminalPointId = terminalPointId;
		obj.gameMode = gameMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChessGameAsync_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CMoveItemToPointAsync_003Ed__1))]
	public UniTask MoveItemToPointAsync(int itemId, int targetPointId, bool isForward = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveItemToPointAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.itemId = itemId;
		obj.targetPointId = targetPointId;
		obj.isForward = isForward;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveItemToPointAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChessItemPerformAsync_003Ed__2))]
	public UniTask ChessItemPerformAsync(int itemId, int type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChessItemPerformAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.itemId = itemId;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChessItemPerformAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void TeleportItemToPoint(int itemId, int targetPointId)
	{
		ChessItem chessItem = ChessModel.Instance.GetChessItem(itemId);
		ChessboardPoint chessboardPoint = ChessModel.Instance.GetChessboardPoint(targetPointId);
		if (chessItem != null && chessboardPoint != null)
		{
			chessItem.GetCurrentPoint()?.ItemLeave(chessItem);
			(Vector, Rotator) moveLocationAndRotator = chessboardPoint.GetMoveLocationAndRotator(chessItem.RotationIsForward());
			chessItem.Teleport(moveLocationAndRotator.Item1, moveLocationAndRotator.Item2);
			chessboardPoint.ItemEnter(chessItem);
			AfterUpdateItem();
		}
	}

	public void ChangeItemToMaxPriorityInPoint(int itemId)
	{
		ChessItem chessItem = ChessModel.Instance.GetChessItem(itemId);
		chessItem?.GetCurrentPoint()?.ChangeItemToMaxPriority(chessItem);
		AfterUpdateItem();
	}

	public void BatchTeleportItemsToPointSorted(List<IChessTransmitData> transmitDataList)
	{
		IChessManager chessManager = ChessModel.Instance.GetChessManager();
		if (chessManager == null)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "ChessManager 不支持 BatchTeleportItemsToPointSorted 操作", default(ReadOnlySpan<(string, object)>));
			return;
		}
		chessManager.BatchTeleportItemsToPointSorted(transmitDataList);
		AfterUpdateItem();
	}

	private static void AfterUpdateItem()
	{
		ChessModel.Instance.CacheRankingItemIdList = null;
	}

	public static List<int> GetRankingItemIdList()
	{
		int[] cacheRankingItemIdList = ChessModel.Instance.CacheRankingItemIdList;
		if (cacheRankingItemIdList != null)
		{
			return new List<int>(cacheRankingItemIdList);
		}
		ChessboardPoint terminalPoint = ChessModel.Instance.GetTerminalPoint();
		if (terminalPoint == null)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "未设置终点，无法比较优先级", default(ReadOnlySpan<(string, object)>));
			return ChessModel.Instance.GetChessItemIdList();
		}
		int terminalSortIndex = terminalPoint.GetSortIndex();
		List<int> chessItemIdList = ChessModel.Instance.GetChessItemIdList((ChessItem a, ChessItem b) =>
		{
			int reachTerminalTimes = a.GetReachTerminalTimes();
			int reachTerminalTimes2 = b.GetReachTerminalTimes();
			if (reachTerminalTimes != reachTerminalTimes2)
			{
				return reachTerminalTimes2 - reachTerminalTimes;
			}
			ChessboardPoint currentPoint = a.GetCurrentPoint();
			ChessboardPoint currentPoint2 = b.GetCurrentPoint();
			if (currentPoint == null || currentPoint2 == null)
			{
				Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "棋子所在点位不存在", default(ReadOnlySpan<(string, object)>));
				return 0;
			}
			if (currentPoint.GetId() == currentPoint2.GetId())
			{
				return currentPoint.ComparePriority(a, b);
			}
			int num = terminalSortIndex - currentPoint.GetSortIndex();
			int num2 = terminalSortIndex - currentPoint2.GetSortIndex();
			if (num == 0)
			{
				return 1;
			}
			if (num2 == 0)
			{
				return -1;
			}
			return (num * num2 <= 0) ? (num2 - num) : (num - num2);
		});
		ChessModel.Instance.CacheRankingItemIdList = chessItemIdList.ToArray();
		return chessItemIdList;
	}

	public static ChessController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ChessController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChessController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
