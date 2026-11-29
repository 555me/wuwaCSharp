using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class BenchSourceAdapter : IDragSourceAdapter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommit_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BenchSourceAdapter _003C_003E4__this;

		public IDragVisual visual;

		public DragTarget target;

		public DangoBrawlBagOpInfo[] extraOps;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BenchSourceAdapter benchSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0182;
				}
				DangoBrawlBackpackData bagpackData = benchSourceAdapter.Data.BagpackData;
				DangoBrawlBenchData benchData = benchSourceAdapter.Data.BenchData;
				ActivityDangoBrawlController instance;
				if (bagpackData == null || benchData == null)
				{
					result = false;
				}
				else
				{
					DangoBrawlBenchItemData item = benchData.GetItem(visual.SourceUid);
					if (item != null)
					{
						instance = ActivityDangoBrawlController.Instance;
						switch (target.Kind)
						{
						case EDragTargetKind.Bench:
							result = benchSourceAdapter.CommitBenchToBench(visual, target);
							goto end_IL_000e;
						case EDragTargetKind.Bag:
							break;
						case EDragTargetKind.Shop:
							goto IL_0123;
						default:
							result = false;
							goto end_IL_000e;
						}
						val = benchSourceAdapter.CommitBenchToBag(instance, visual, target, item, extraOps).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_0116;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0182:
				result = val.GetResult();
				goto end_IL_000e;
				IL_0123:
				val = CommitBenchToShop(instance, visual).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0182;
				IL_0116:
				result = val.GetResult();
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
	private struct _003CCommitBenchToBag_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BenchSourceAdapter _003C_003E4__this;

		public DragTarget target;

		public ActivityDangoBrawlController controller;

		public IDragVisual visual;

		public DangoBrawlBenchItemData benchItem;

		public DangoBrawlBagOpInfo[] extraOps;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BenchSourceAdapter benchSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028a;
				}
				DangoBrawlBackpackData bagpackData = benchSourceAdapter.Data.BagpackData;
				DangoBrawlBenchData benchData = benchSourceAdapter.Data.BenchData;
				if (!target.Bag.HasValue)
				{
					result = false;
				}
				else if (controller.IsBagOperatePending)
				{
					Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[协议闸门] 拦截落定 uid={visual.SourceUid} source=Bench target=Bag（上一发背包操作未回包）", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					DangoBrawlBackpackItemData data = new DangoBrawlBackpackItemData(DangoBrawlBackPackItemServerData.MakeData(benchItem.MyUid, benchItem.MyConfigId, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate));
					Nullable myDropLguiPos = benchItem.MyDropLguiPos;
					benchData.DelItemDataFromMap(visual.SourceUid);
					if (bagpackData.AddItemData(data))
					{
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBag, visual.SourceUid);
						DangoBrawlBagOpInfo val2 = DangoBrawlBagOpInfo.Create();
						val2.FromUid = visual.SourceUid;
						DangoBrawlBagSlotInfo val3 = DangoBrawlBagSlotInfo.Create();
						val3.X = target.Bag.Value.LeftTopPos.ColIndex;
						val3.Y = target.Bag.Value.LeftTopPos.RowIndex;
						val3.Rotation = (int)target.Bag.Value.Rotate;
						val2.OpType = (DangoBrawlBagOpType)2;
						val2.Slot = val3;
						DangoBrawlBagOpInfo[] array = new DangoBrawlBagOpInfo[(extraOps?.Length ?? 0) + 1];
						if (extraOps != null)
						{
							extraOps.CopyTo(array, 0);
						}
						array[^1] = val2;
						val = controller.RequestBagOperate(array).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitBenchToBag_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_028a;
					}
					benchData.AddItemDataToMap(benchItem.MyServerData, myDropLguiPos);
					result = false;
				}
				goto end_IL_000e;
				IL_028a:
				bool result2 = val.GetResult();
				if (!result2)
				{
					RollbackCtrl.RestoreToServerAnchor(new int[1] { visual.SourceUid });
					Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, "[BenchSourceAdapter] RPC 失败，已回滚至服务器锚点", default(ReadOnlySpan<(string, object)>));
				}
				result = result2;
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
	private struct _003CCommitBenchToShop_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IDragVisual visual;

		public ActivityDangoBrawlController controller;

		private DangoBrawlBackpackView _003CbackpackView_003E5__2;

		private bool _003CplayFly_003E5__3;

		private int _003Ctoken_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				}
				if (!DangoBrawlUtil.IsItemBlockSell(visual.ConfigId))
				{
					_003CbackpackView_003E5__2 = DangoBrawlModel.Instance?.GetViewRegistry()?.GetBackpackView();
					bool deferSoldEvent = _003CbackpackView_003E5__2 != null;
					_003CplayFly_003E5__3 = DangoBrawlUtil.GetSellPrice(visual.ConfigId) > 0;
					_003Ctoken_003E5__4 = _003CbackpackView_003E5__2?.BeginSellCoinHold() ?? 0;
					val = controller.RequestShopSell(visual.SourceUid, fromBench: true, null, deferSoldEvent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommitBenchToShop_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("DangoBrawlBattleUIText_055");
				result = false;
				goto end_IL_0007;
				IL_010a:
				if (val.GetResult())
				{
					UniTask val3 = DangoBrawlUtil.FinishSellAsync(visual.SourceUid, _003Ctoken_003E5__4, 0.5f, "ShopSell", _003CplayFly_003E5__3);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCommitBenchToShop_003Ed__15>(ref val2, ref this);
						return;
					}
					goto IL_01a9;
				}
				_003CbackpackView_003E5__2?.CancelSell(_003Ctoken_003E5__4);
				result = false;
				goto end_IL_0007;
				IL_01a9:
				val2.GetResult();
				result = true;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbackpackView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbackpackView_003E5__2 = null;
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

	private readonly DragContext Context;

	private readonly DangoBrawlPlatformState PlatformState;

	public EDragSourceKind Kind => EDragSourceKind.Bench;

	private static DangoBrawlRollbackController RollbackCtrl => DangoBrawlModel.Instance.GetRollbackController();

	private static DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance.GetViewRegistry();

	public BenchSourceAdapter(ActivityDangoBrawlData data, DragContext context, DangoBrawlPlatformState platformState)
	{
		Data = data;
		Context = context;
		PlatformState = platformState;
	}

	public UniTask<BuildResult?> Build(IDangoBrawlDraggableView sourceView)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		int myUid = sourceView.MyUid;
		DangoBrawlBenchItemData dangoBrawlBenchItemData = Data.BenchData?.GetItem(myUid);
		if (dangoBrawlBenchItemData == null)
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		IDangoBrawlDraggableView dangoBrawlDraggableView = Registry?.GetView(myUid);
		if (dangoBrawlDraggableView == null)
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		UUIItem dragLayer = Context.DragLayer;
		UUIItem draggableRootItem = dangoBrawlDraggableView.GetDraggableRootItem();
		if (dragLayer == null || !((UnrealObject)dragLayer).IsValid() || !((UnrealObject)draggableRootItem).IsValid())
		{
			return UniTask.FromResult<BuildResult>((BuildResult)null);
		}
		DangoBrawlUtil.ReparentMoveKeepWorld(draggableRootItem, dragLayer);
		return UniTask.FromResult<BuildResult>(new BuildResult(new RealVisual(EDragSourceKind.Bench, myUid, dangoBrawlBenchItemData.MyConfigId, dangoBrawlBenchItemData.MyTemplateType, dangoBrawlBenchItemData.MyRotation, dangoBrawlDraggableView, Array.Empty<DragPayloadFollower>())
		{
			DragAnchorOffset = PlatformState.DragAnchorOffset(dangoBrawlBenchItemData.MyTemplateType)
		}));
	}

	public void Cancel(IDragVisual visual, ItemSucAnchor? anchor)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		visual.DraggableItem.SetDraggableActive(enabled: true);
		if (anchor == null || anchor.SourceKind != EDragSourceKind.Bench)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBench, visual.SourceUid);
			return;
		}
		DangoBrawlBenchItemData dangoBrawlBenchItemData = Data.BenchData?.GetItem(visual.SourceUid);
		if (dangoBrawlBenchItemData != null && anchor.BenchPos.HasValue)
		{
			FVector2D value = anchor.BenchPos.Value;
			dangoBrawlBenchItemData.MyDropLguiPos = new FVector2D(value.X, value.Y);
		}
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBench, visual.SourceUid);
	}

	[AsyncStateMachine(typeof(_003CCommit_003Ed__12))]
	public UniTask<bool> Commit(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCommit_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommit_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CommitBenchToBench(IDragVisual visual, DragTarget target)
	{
		if (!target.Bench.HasValue)
		{
			return false;
		}
		Data.BenchData.MoveItem(visual.SourceUid, target.Bench.Value.LguiPos, target.Bench.Value.Rotate);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBench, visual.SourceUid);
		return true;
	}

	[AsyncStateMachine(typeof(_003CCommitBenchToBag_003Ed__14))]
	private UniTask<bool> CommitBenchToBag(ActivityDangoBrawlController controller, IDragVisual visual, DragTarget target, DangoBrawlBenchItemData benchItem, DangoBrawlBagOpInfo[]? extraOps)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitBenchToBag_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.controller = controller;
		obj.visual = visual;
		obj.target = target;
		obj.benchItem = benchItem;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitBenchToBag_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCommitBenchToShop_003Ed__15))]
	private static UniTask<bool> CommitBenchToShop(ActivityDangoBrawlController controller, IDragVisual visual)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitBenchToShop_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.controller = controller;
		obj.visual = visual;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitBenchToShop_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public OpSnapshot? ApplyLocal(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		DangoBrawlBackpackData? bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null)
		{
			return null;
		}
		DangoBrawlBenchItemData item = benchData.GetItem(visual.SourceUid);
		if (item == null)
		{
			return null;
		}
		return target.Kind switch
		{
			EDragTargetKind.Bench => ApplyLocalBenchToBench(visual, target), 
			EDragTargetKind.Bag => ApplyLocalBenchToBag(visual, target, item), 
			_ => null, 
		};
	}

	public DangoBrawlBagOpInfo[] BuildServerOpInfo(IDragVisual visual, DragTarget target)
	{
		if (target.Kind != EDragTargetKind.Bag || !target.Bag.HasValue)
		{
			return Array.Empty<DangoBrawlBagOpInfo>();
		}
		DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
		val.FromUid = visual.SourceUid;
		DangoBrawlBagSlotInfo val2 = DangoBrawlBagSlotInfo.Create();
		val2.X = target.Bag.Value.LeftTopPos.ColIndex;
		val2.Y = target.Bag.Value.LeftTopPos.RowIndex;
		val2.Rotation = (int)target.Bag.Value.Rotate;
		val.OpType = (DangoBrawlBagOpType)2;
		val.Slot = val2;
		return new DangoBrawlBagOpInfo[1] { val };
	}

	private OpSnapshot? ApplyLocalBenchToBench(IDragVisual visual, DragTarget target)
	{
		if (!target.Bench.HasValue)
		{
			return null;
		}
		Data.BenchData.MoveItem(visual.SourceUid, target.Bench.Value.LguiPos, target.Bench.Value.Rotate);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBench, visual.SourceUid);
		return RollbackCtrl.TakeSnapshot(Array.Empty<OpSnapshotItem>());
	}

	private OpSnapshot? ApplyLocalBenchToBag(IDragVisual visual, DragTarget target, DangoBrawlBenchItemData benchItem)
	{
		if (!target.Bag.HasValue)
		{
			return null;
		}
		DangoBrawlBackpackData? bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		Nullable myDropLguiPos = benchItem.MyDropLguiPos;
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = new DangoBrawlBackpackItemData(DangoBrawlBackPackItemServerData.MakeData(benchItem.MyUid, benchItem.MyConfigId, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate));
		benchData.DelItemDataFromMap(visual.SourceUid);
		if (!bagpackData.AddItemData(dangoBrawlBackpackItemData))
		{
			benchData.AddItemDataToMap(benchItem.MyServerData, myDropLguiPos);
			return null;
		}
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BenchToBag, visual.SourceUid);
		return RollbackCtrl.TakeSnapshot(new OpSnapshotItem[1]
		{
			new OpSnapshotItem
			{
				Item = dangoBrawlBackpackItemData,
				RestoreTo = ERestoreZone.Bench,
				BenchDropPos = myDropLguiPos
			}
		});
	}
}
