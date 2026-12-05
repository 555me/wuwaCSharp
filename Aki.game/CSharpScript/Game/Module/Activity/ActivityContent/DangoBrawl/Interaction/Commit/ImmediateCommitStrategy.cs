using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;

public class ImmediateCommitStrategy : ICommitStrategy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCommitToBag_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPlaceResult> _003C_003Et__builder;

		public ImmediateCommitStrategy _003C_003E4__this;

		public DragTarget target;

		public IDragVisual visual;

		public IDragSourceAdapter adapter;

		public ItemSucAnchor anchor;

		private Awaiter<(bool Ok, List<DangoBrawlBackpackItemData> BenchedFollowers)> _003C_003Eu__1;

		private Awaiter<EPlaceResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ImmediateCommitStrategy immediateCommitStrategy = _003C_003E4__this;
			EPlaceResult result;
			try
			{
				Awaiter<(bool, List<DangoBrawlBackpackItemData>)> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				Awaiter<EPlaceResult> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026b;
				}
				DangoBrawlBackpackData bagpackData = immediateCommitStrategy.Data.BagpackData;
				if (bagpackData == null || !target.Bag.HasValue)
				{
					result = EPlaceResult.Reject;
				}
				else
				{
					if (DangoBrawlPlaceUtil.EvaluatePrimaryMode(bagpackData, visual, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate) == EDangoBrawlPlaceMode.Direct)
					{
						if (adapter is BagSourceAdapter bagSourceAdapter)
						{
							val = bagSourceAdapter.CommitToBagBestEffort(visual, target, anchor).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<DangoBrawlBackpackItemData>)>, _003CCommitToBag_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_0105;
						}
						val2 = immediateCommitStrategy.RunAdapterCommit(adapter, visual, target, anchor).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CCommitToBag_003Ed__5>(ref val2, ref this);
							return;
						}
						goto IL_026b;
					}
					result = EPlaceResult.Holding;
				}
				goto end_IL_000e;
				IL_0105:
				bool item = val.GetResult().Item1;
				if (!item)
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[ImmediateCommit] Bag 直落失败被回退 uid={visual.SourceUid} target=[{target.Bag.Value.LeftTopPos.RowIndex},{target.Bag.Value.LeftTopPos.ColIndex}]r{(int)target.Bag.Value.Rotate}（裁决 primaryMode=Direct 却提交失败）", default(ReadOnlySpan<(string, object)>));
				}
				result = ((!item) ? EPlaceResult.Reject : EPlaceResult.Success);
				goto end_IL_000e;
				IL_026b:
				result = val2.GetResult();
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
	private struct _003CCommitToShop_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPlaceResult> _003C_003Et__builder;

		public IDragVisual visual;

		public ImmediateCommitStrategy _003C_003E4__this;

		public IDragSourceAdapter adapter;

		public DragTarget target;

		public ItemSucAnchor anchor;

		private Awaiter<EPlaceResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ImmediateCommitStrategy immediateCommitStrategy = _003C_003E4__this;
			EPlaceResult result;
			try
			{
				Awaiter<EPlaceResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (visual.Source != EDragSourceKind.Shop)
				{
					val = immediateCommitStrategy.RunAdapterCommit(adapter, visual, target, anchor).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CCommitToShop_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				result = EPlaceResult.Reject;
				goto end_IL_000e;
				IL_0092:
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
	private struct _003CRunAdapterCommit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPlaceResult> _003C_003Et__builder;

		public IDragSourceAdapter adapter;

		public IDragVisual visual;

		public DragTarget target;

		public ItemSucAnchor anchor;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EPlaceResult result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = adapter.Commit(visual, target, anchor).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRunAdapterCommit_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = ((!val.GetResult()) ? EPlaceResult.Reject : EPlaceResult.Success);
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

	private readonly ActivityDangoBrawlData Data;

	public ImmediateCommitStrategy(ActivityDangoBrawlData data)
	{
		Data = data;
	}

	public UniTask<EPlaceResult> Commit(IDragSourceAdapter adapter, IDragVisual visual, DragTarget? target, ItemSucAnchor? anchor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			return UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject);
		}
		return target.Kind switch
		{
			EDragTargetKind.Shop => CommitToShop(adapter, visual, target, anchor), 
			EDragTargetKind.Bench => CommitToBench(adapter, visual, target, anchor), 
			EDragTargetKind.Bag => CommitToBag(adapter, visual, target, anchor), 
			_ => UniTask.FromResult<EPlaceResult>(EPlaceResult.Reject), 
		};
	}

	[AsyncStateMachine(typeof(_003CCommitToShop_003Ed__3))]
	private UniTask<EPlaceResult> CommitToShop(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToShop_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlaceResult>.Create();
		obj._003C_003E4__this = this;
		obj.adapter = adapter;
		obj.visual = visual;
		obj.target = target;
		obj.anchor = anchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToShop_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask<EPlaceResult> CommitToBench(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return RunAdapterCommit(adapter, visual, target, anchor);
	}

	[AsyncStateMachine(typeof(_003CCommitToBag_003Ed__5))]
	private UniTask<EPlaceResult> CommitToBag(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCommitToBag_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlaceResult>.Create();
		obj._003C_003E4__this = this;
		obj.adapter = adapter;
		obj.visual = visual;
		obj.target = target;
		obj.anchor = anchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCommitToBag_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunAdapterCommit_003Ed__6))]
	private UniTask<EPlaceResult> RunAdapterCommit(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAdapterCommit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlaceResult>.Create();
		obj.adapter = adapter;
		obj.visual = visual;
		obj.target = target;
		obj.anchor = anchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAdapterCommit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
