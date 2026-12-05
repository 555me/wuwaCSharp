using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;

public sealed class SellOperation : IInteractionOperation
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int targetUid;

		private DangoBrawlBackpackView _003CbackpackView_003E5__2;

		private bool _003CplayFly_003E5__3;

		private int _003Ctoken_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private List<DangoBrawlBackpackItemData> _003CfollowerItems_003E5__5;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
				{
					DangoBrawlBackpackData dangoBrawlBackpackData = Touch?.Data.BagpackData;
					DangoBrawlBenchData dangoBrawlBenchData = Touch?.Data.BenchData;
					if (dangoBrawlBackpackData == null || dangoBrawlBenchData == null)
					{
						result = false;
						break;
					}
					DangoBrawlBackpackItemData item = dangoBrawlBackpackData.GetItem(targetUid);
					if (item == null)
					{
						result = false;
						break;
					}
					ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
					_003CbackpackView_003E5__2 = Registry?.GetBackpackView();
					bool deferSoldEvent = _003CbackpackView_003E5__2 != null;
					EDangoBrawlTemplateType myTemplateType = item.MyTemplateType;
					if (myTemplateType != EDangoBrawlTemplateType.Bag)
					{
						if (myTemplateType == EDangoBrawlTemplateType.Item)
						{
							_003CplayFly_003E5__3 = DangoBrawlUtil.GetSellPrice(item.MyConfigId) > 0;
							_003Ctoken_003E5__4 = _003CbackpackView_003E5__2?.BeginSellCoinHold() ?? 0;
							val2 = instance.RequestShopSell(targetUid, fromBench: false, null, deferSoldEvent).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteAsync_003Ed__8>(ref val2, ref this);
								return;
							}
							goto IL_0145;
						}
						result = false;
						break;
					}
					_003CfollowerItems_003E5__5 = dangoBrawlBackpackData.GetBagFollowerItems(targetUid);
					if (!dangoBrawlBenchData.HasCapacityFor(_003CfollowerItems_003E5__5.Count))
					{
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[Sell] 售卖背包取消：备战席容量不足以容纳 {_003CfollowerItems_003E5__5.Count} 个 followers", default(ReadOnlySpan<(string, object)>));
						result = false;
						break;
					}
					int[] array = new int[_003CfollowerItems_003E5__5.Count];
					for (int i = 0; i < _003CfollowerItems_003E5__5.Count; i++)
					{
						array[i] = _003CfollowerItems_003E5__5[i].MyUid;
					}
					_003CplayFly_003E5__3 = DangoBrawlUtil.GetSellPrice(item.MyConfigId) > 0;
					_003Ctoken_003E5__4 = _003CbackpackView_003E5__2?.BeginSellCoinHold() ?? 0;
					val2 = instance.RequestShopSell(targetUid, fromBench: false, array, deferSoldEvent).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteAsync_003Ed__8>(ref val2, ref this);
						return;
					}
					goto IL_0349;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e2;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0349;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0419;
					}
					IL_0145:
					if (!val2.GetResult())
					{
						_003CbackpackView_003E5__2?.CancelSell(_003Ctoken_003E5__4);
						result = false;
						break;
					}
					val3 = DangoBrawlUtil.FinishSellAsync(targetUid, _003Ctoken_003E5__4, 1.3f, "Sell", _003CplayFly_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01e2;
					IL_0349:
					if (!val2.GetResult())
					{
						_003CbackpackView_003E5__2?.CancelSell(_003Ctoken_003E5__4);
						Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[Sell] 售卖背包主体失败", default(ReadOnlySpan<(string, object)>));
						result = false;
						break;
					}
					DangoBrawlMigrateUtil.MoveItemsToBenchDataOnly(_003CfollowerItems_003E5__5);
					DangoBrawlMigrateUtil.EmitBagToBenchForItems(_003CfollowerItems_003E5__5);
					val3 = DangoBrawlUtil.FinishSellAsync(targetUid, _003Ctoken_003E5__4, 1.3f, "Sell", _003CplayFly_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0419;
					IL_0419:
					val.GetResult();
					result = true;
					break;
					IL_01e2:
					val.GetResult();
					result = true;
					break;
				}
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

	public EDangoBrawlOptionType Type => EDangoBrawlOptionType.Sell;

	private static DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance?.GetViewRegistry();

	private static DangoBrawlTouchController? Touch => DangoBrawlModel.Instance?.GetTouchController();

	public bool CanExecute(in OperationContext ctx)
	{
		if (ctx.TargetUid == -1)
		{
			return false;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = Touch?.Data.BagpackData?.GetItem(ctx.TargetUid);
		if (dangoBrawlBackpackItemData != null)
		{
			return !DangoBrawlUtil.IsItemBlockSell(dangoBrawlBackpackItemData.MyConfigId);
		}
		return false;
	}

	public UniTask<bool> Execute(in OperationContext ctx)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteAsync(ctx.TargetUid);
	}

	[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__8))]
	private static UniTask<bool> ExecuteAsync(int targetUid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.targetUid = targetUid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	bool IInteractionOperation.CanExecute(in OperationContext ctx)
	{
		return CanExecute(in ctx);
	}

	UniTask<bool> IInteractionOperation.Execute(in OperationContext ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Execute(in ctx);
	}
}
