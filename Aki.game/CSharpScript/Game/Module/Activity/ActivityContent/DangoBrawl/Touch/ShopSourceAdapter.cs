using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Datas;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class ShopSourceAdapter : IDragSourceAdapter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBuild_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BuildResult> _003C_003Et__builder;

		public IDangoBrawlDraggableView sourceView;

		public ShopSourceAdapter _003C_003E4__this;

		private EDangoBrawlTemplateType _003CitemType_003E5__2;

		private Awaiter<ProxyVisual?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShopSourceAdapter shopSourceAdapter = _003C_003E4__this;
			BuildResult result;
			try
			{
				Awaiter<ProxyVisual> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				int myUid = sourceView.MyUid;
				int myConfigId = sourceView.MyConfigId;
				if (myUid <= 0 || myConfigId <= 0)
				{
					result = null;
				}
				else
				{
					_003CitemType_003E5__2 = DangoBrawlUtil.GetTemplateType(DangoBrawlUtil.GetTemplateId(myConfigId));
					UUIItem dragLayer = shopSourceAdapter.Context.DragLayer;
					UUIItem val2 = DangoBrawlModel.Instance.GetViewRegistry()?.GetProxyTemplate(_003CitemType_003E5__2);
					if (dragLayer != null && ((UnrealObject)dragLayer).IsValid() && val2 != null)
					{
						val = ProxyVisual.CreateProxyVisualAsync(shopSourceAdapter.Data, val2, dragLayer, myUid, myConfigId, _003CitemType_003E5__2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ProxyVisual>, _003CBuild_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00ff;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00ff:
				ProxyVisual result2 = val.GetResult();
				if (result2 == null)
				{
					result = null;
				}
				else
				{
					result2.DragAnchorOffset = shopSourceAdapter.PlatformState.DragAnchorOffset(_003CitemType_003E5__2);
					result = new BuildResult(result2);
				}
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
	private struct _003CCommit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DragTarget target;

		public IDragVisual visual;

		public ShopSourceAdapter _003C_003E4__this;

		public DangoBrawlBagOpInfo[] extraOps;

		private DangoBrawlItemViewRegistry _003Cregistry_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShopSourceAdapter shopSourceAdapter = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022c;
				}
				ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
				bool flag = target.Kind == EDragTargetKind.Bench;
				DangoBrawlBagSlotInfo val2 = null;
				if (target.Kind == EDragTargetKind.Bag && target.Bag.HasValue)
				{
					val2 = DangoBrawlBagSlotInfo.Create();
					val2.X = target.Bag.Value.LeftTopPos.ColIndex;
					val2.Y = target.Bag.Value.LeftTopPos.RowIndex;
					val2.Rotation = (int)target.Bag.Value.Rotate;
					goto IL_00ca;
				}
				if (flag)
				{
					goto IL_00ca;
				}
				visual.Destroy();
				result = false;
				goto end_IL_000e;
				IL_022c:
				bool result2 = val.GetResult();
				if (!result2)
				{
					(_003Cregistry_003E5__2?.ConsumePendingProxy(visual.SourceUid))?.Destroy();
				}
				result = result2;
				goto end_IL_000e;
				IL_00ca:
				if (flag)
				{
					ref DragTargetBench? bench = ref target.Bench;
					if (bench.HasValue && bench.GetValueOrDefault().LguiPos.HasValue)
					{
						DangoBrawlBackpackViewData backpackViewData = shopSourceAdapter.Data.BackpackViewData;
						if (backpackViewData != null)
						{
							backpackViewData.PendingBenchDropLguiPos = new DragTargetBench
							{
								LguiPos = target.Bench.Value.LguiPos
							};
						}
					}
				}
				_003Cregistry_003E5__2 = DangoBrawlModel.Instance.GetViewRegistry();
				_003Cregistry_003E5__2?.RegisterPendingProxy(visual.SourceUid, visual);
				DangoBrawlBagOpInfo[] array = extraOps;
				int[] toBenchUids = ((array != null && array.Length != 0) ? Array.ConvertAll(extraOps, (DangoBrawlBagOpInfo op) => op.FromUid) : Array.Empty<int>());
				val = instance.RequestShopBuy(visual.SourceUid, visual.ConfigId, flag, val2, toBenchUids).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCommit_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_022c;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cregistry_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cregistry_003E5__2 = null;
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

	public EDragSourceKind Kind => EDragSourceKind.Shop;

	public ShopSourceAdapter(ActivityDangoBrawlData data, DragContext context, DangoBrawlPlatformState platformState)
	{
		Data = data;
		Context = context;
		PlatformState = platformState;
	}

	[AsyncStateMachine(typeof(_003CBuild_003Ed__6))]
	public UniTask<BuildResult?> Build(IDangoBrawlDraggableView sourceView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBuild_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<BuildResult>.Create();
		obj._003C_003E4__this = this;
		obj.sourceView = sourceView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuild_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Cancel(IDragVisual visual, ItemSucAnchor? anchor)
	{
		visual.Destroy();
	}

	[AsyncStateMachine(typeof(_003CCommit_003Ed__8))]
	public UniTask<bool> Commit(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor, DangoBrawlBagOpInfo[]? extraOps = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CCommit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visual = visual;
		obj.target = target;
		obj.extraOps = extraOps;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public OpSnapshot? ApplyLocal(IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, "[ShopSourceAdapter] ApplyLocal 不支持：商店源应走 ImmediateCommitStrategy", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public DangoBrawlBagOpInfo[] BuildServerOpInfo(IDragVisual visual, DragTarget target)
	{
		return Array.Empty<DangoBrawlBagOpInfo>();
	}

	public DeferredShopBuyParams? SetupLocalDeferred(IDragVisual visual, DragTarget target)
	{
		bool flag = target.Kind == EDragTargetKind.Bench;
		DangoBrawlBagSlotInfo val = null;
		if (target.Kind == EDragTargetKind.Bag && target.Bag.HasValue)
		{
			val = DangoBrawlBagSlotInfo.Create();
			val.X = target.Bag.Value.LeftTopPos.ColIndex;
			val.Y = target.Bag.Value.LeftTopPos.RowIndex;
			val.Rotation = (int)target.Bag.Value.Rotate;
		}
		else if (!flag)
		{
			visual.Destroy();
			return null;
		}
		if (flag)
		{
			ref DragTargetBench? bench = ref target.Bench;
			if (bench.HasValue && bench.GetValueOrDefault().LguiPos.HasValue)
			{
				DangoBrawlBackpackViewData backpackViewData = Data.BackpackViewData;
				if (backpackViewData != null)
				{
					backpackViewData.PendingBenchDropLguiPos = new DragTargetBench
					{
						LguiPos = target.Bench.Value.LguiPos
					};
				}
			}
		}
		DangoBrawlModel.Instance.GetViewRegistry()?.RegisterPendingProxy(visual.SourceUid, visual);
		return new DeferredShopBuyParams
		{
			SlotUid = visual.SourceUid,
			ConfigId = visual.ConfigId,
			ToBench = flag,
			BagSlot = val
		};
	}
}
