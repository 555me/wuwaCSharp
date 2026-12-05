using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

public class BatchedCommitStrategy : ICommitStrategy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToBench_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPlaceResult> _003C_003Et__builder;

		public IDragVisual visual;

		public IDragSourceAdapter adapter;

		public DragTarget target;

		public ItemSucAnchor anchor;

		public BatchedCommitStrategy _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BatchedCommitStrategy batchedCommitStrategy = _003C_003E4__this;
			EPlaceResult result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (visual.Source == EDragSourceKind.Bench)
				{
					val = adapter.Commit(visual, target, anchor).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitToBench_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				if (adapter.ApplyLocal(visual, target, anchor) == null)
				{
					result = EPlaceResult.Reject;
				}
				else
				{
					batchedCommitStrategy.EnqueuePendingOp(adapter, visual, target);
					result = EPlaceResult.Success;
				}
				goto end_IL_000e;
				IL_0092:
				result = ((!val.GetResult()) ? EPlaceResult.Reject : EPlaceResult.Success);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFlush_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlBagOpInfo[] extraOps;

		public BatchedCommitStrategy _003C_003E4__this;

		private HashSet<int> _003Cinvolved_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BatchedCommitStrategy batchedCommitStrategy = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cf;
				}
				ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
				int num2 = extraOps?.Length ?? 0;
				if (batchedCommitStrategy.Pending.Count != 0 || num2 != 0)
				{
					List<PendingOp> list = new List<PendingOp>(batchedCommitStrategy.Pending.Values);
					_003Cinvolved_003E5__2 = new HashSet<int>();
					List<PendingOp>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PendingOp current = enumerator.Current;
							_003Cinvolved_003E5__2.Add(current.SourceUid);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					batchedCommitStrategy.Pending.Clear();
					List<DangoBrawlBagOpInfo> list2 = new List<DangoBrawlBagOpInfo>();
					if (extraOps != null)
					{
						list2.AddRange(extraOps);
					}
					enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBagOpInfo[] array = enumerator.Current.BuildOp();
							foreach (DangoBrawlBagOpInfo item in array)
							{
								list2.Add(item);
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
					List<DangoBrawlBagOpInfo>.Enumerator enumerator2 = list2.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							DangoBrawlBagOpInfo current2 = enumerator2.Current;
							_003Cinvolved_003E5__2.Add(current2.FromUid);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = instance.RequestBagOperate(list2.ToArray()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFlush_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_01cf;
				}
				result = true;
				goto end_IL_000e;
				IL_01cf:
				if (!val.GetResult())
				{
					if (_003Cinvolved_003E5__2.Count > 0)
					{
						RollbackCtrl?.RestoreToServerAnchor(_003Cinvolved_003E5__2);
					}
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Flush] RequestBagOperate 失败，涉事道具已还原至服务器锚点", default(ReadOnlySpan<(string, object)>));
					RollbackCtrl?.Audit("flush-failed");
					result = false;
				}
				else
				{
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cinvolved_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cinvolved_003E5__2 = null;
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

	private readonly ActivityDangoBrawlData Data;

	private bool Started;

	private readonly Dictionary<int, PendingOp> Pending = new Dictionary<int, PendingOp>();

	private static DangoBrawlRollbackController? RollbackCtrl => DangoBrawlModel.Instance?.GetRollbackController();

	public BatchedCommitStrategy(ActivityDangoBrawlData data)
	{
		Data = data;
	}

	public bool IsEmpty()
	{
		return Pending.Count == 0;
	}

	public void Start()
	{
		Started = true;
		Pending.Clear();
	}

	public void Stop()
	{
		if (Started)
		{
			RollbackInvolvedToAnchors(null);
			Started = false;
		}
	}

	public UniTask<EPlaceResult> Commit(IDragSourceAdapter adapter, IDragVisual visual, DragTarget? target, ItemSucAnchor? anchor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			return UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject);
		}
		return target.Kind switch
		{
			EDragTargetKind.Bench => CommitToBench(adapter, visual, target, anchor), 
			EDragTargetKind.Bag => CommitToBag(adapter, visual, target, anchor), 
			_ => UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject), 
		};
	}

	[AsyncStateMachine(typeof(_003CCommitToBench_003Ed__10))]
	private UniTask<EPlaceResult> CommitToBench(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToBench_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlaceResult>.Create();
		obj._003C_003E4__this = this;
		obj.adapter = adapter;
		obj.visual = visual;
		obj.target = target;
		obj.anchor = anchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToBench_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<EPlaceResult> CommitToBag(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		EPlaceResult ePlaceResult = JudgeBagPlacement(visual, target);
		if (ePlaceResult != EPlaceResult.Success)
		{
			return UniTask.FromResult<EPlaceResult>(ePlaceResult);
		}
		if (adapter.ApplyLocal(visual, target, anchor) == null)
		{
			return UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject);
		}
		EnqueuePendingOp(adapter, visual, target);
		return UniTask.FromResult<EPlaceResult>(EPlaceResult.Success);
	}

	public UniTask<EPlaceResult> CommitBestEffort(IDragSourceAdapter adapter, IDragVisual visual, DragTarget? target, ItemSucAnchor? anchor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			return UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject);
		}
		return target.Kind switch
		{
			EDragTargetKind.Bench => CommitToBench(adapter, visual, target, anchor), 
			EDragTargetKind.Bag => CommitToBagBestEffort(adapter, visual, target, anchor), 
			_ => UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject), 
		};
	}

	private UniTask<EPlaceResult> CommitToBagBestEffort(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		EPlaceResult ePlaceResult = JudgePrimaryBagPlacement(visual, target);
		if (ePlaceResult != EPlaceResult.Success)
		{
			return UniTask.FromResult<EPlaceResult>(ePlaceResult);
		}
		if (!(adapter is BagSourceAdapter bagSourceAdapter))
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[CommitToBagBestEffort] adapter 不是 BagSourceAdapter，降级为常规落地", default(ReadOnlySpan<(string, object)>));
			return CommitToBag(adapter, visual, target, anchor);
		}
		(OpSnapshot, List<int>)? tuple = bagSourceAdapter.ApplyLocalBagToBagBestEffort(visual, target, anchor);
		if (!tuple.HasValue)
		{
			return UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject);
		}
		foreach (int item in tuple.Value.Item2)
		{
			EnqueueBagToBench(item);
		}
		EnqueuePendingOp(adapter, visual, target);
		return UniTask.FromResult<EPlaceResult>(EPlaceResult.Success);
	}

	[AsyncStateMachine(typeof(_003CFlush_003Ed__14))]
	public UniTask<bool> Flush(DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFlush_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlush_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RollbackInvolvedToAnchors(DangoBrawlBagOpInfo[]? extraOps)
	{
		HashSet<int> hashSet = new HashSet<int>(Pending.Keys);
		if (extraOps != null)
		{
			foreach (DangoBrawlBagOpInfo val in extraOps)
			{
				hashSet.Add(val.FromUid);
			}
		}
		if (hashSet.Count > 0)
		{
			RollbackCtrl?.RestoreToServerAnchor(hashSet);
		}
		Pending.Clear();
	}

	public void DropPending(int uid)
	{
		Pending.Remove(uid);
	}

	public void EnqueueBagToBench(int uid)
	{
		EnqueueByZone(uid);
	}

	private void EnqueuePendingOp(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target)
	{
		EnqueueByZone(visual.SourceUid);
	}

	private void EnqueueByZone(int uid)
	{
		Pending.Remove(uid);
		Pending[uid] = new PendingOp
		{
			SourceUid = uid,
			BuildOp = () => BuildOpByZone(uid)
		};
	}

	private DangoBrawlBagOpInfo[] BuildOpByZone(int uid)
	{
		DangoBrawlRollbackController? rollbackCtrl = RollbackCtrl;
		EItemZone eItemZone = rollbackCtrl?.ResolveServerZone(uid) ?? EItemZone.None;
		switch (rollbackCtrl?.ResolveZone(uid) ?? EItemZone.None)
		{
		case EItemZone.Bag:
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData = Data.BagpackData?.GetItem(uid);
			if (dangoBrawlBackpackItemData == null)
			{
				return Array.Empty<DangoBrawlBagOpInfo>();
			}
			DangoBrawlBagOpInfo val2 = DangoBrawlBagOpInfo.Create();
			val2.FromUid = uid;
			val2.OpType = (DangoBrawlBagOpType)((eItemZone == EItemZone.Bench) ? 2 : 0);
			DangoBrawlBagSlotInfo val3 = DangoBrawlBagSlotInfo.Create();
			val3.X = dangoBrawlBackpackItemData.MyLeftTopPos.ColIndex;
			val3.Y = dangoBrawlBackpackItemData.MyLeftTopPos.RowIndex;
			val3.Rotation = (int)dangoBrawlBackpackItemData.MyRotation;
			val2.Slot = val3;
			return new DangoBrawlBagOpInfo[1] { val2 };
		}
		case EItemZone.Bench:
		{
			if (eItemZone != EItemZone.Bag)
			{
				return Array.Empty<DangoBrawlBagOpInfo>();
			}
			DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
			val.FromUid = uid;
			val.OpType = (DangoBrawlBagOpType)1;
			return new DangoBrawlBagOpInfo[1] { val };
		}
		default:
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[BatchedCommit] uid={uid} 终态不在两区，跳过 op 构建（serverZone={eItemZone}）", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<DangoBrawlBagOpInfo>();
		}
	}

	private EPlaceResult JudgeBagPlacement(IDragVisual visual, DragTarget target)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (bagpackData == null || !target.Bag.HasValue)
		{
			return EPlaceResult.Reject;
		}
		if (DangoBrawlPlaceUtil.EvaluatePrimaryMode(bagpackData, visual, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate) != EDangoBrawlPlaceMode.Direct)
		{
			return EPlaceResult.Holding;
		}
		return EPlaceResult.Success;
	}

	private EPlaceResult JudgePrimaryBagPlacement(IDragVisual visual, DragTarget target)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (bagpackData == null || !target.Bag.HasValue)
		{
			return EPlaceResult.Reject;
		}
		if (DangoBrawlPlaceUtil.EvaluatePrimaryMode(bagpackData, visual, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate) == EDangoBrawlPlaceMode.Cannot)
		{
			return EPlaceResult.Holding;
		}
		return EPlaceResult.Success;
	}
}
