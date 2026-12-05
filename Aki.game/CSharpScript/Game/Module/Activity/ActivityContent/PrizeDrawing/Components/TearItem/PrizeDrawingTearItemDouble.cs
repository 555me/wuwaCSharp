using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components.TearItem;

public class PrizeDrawingTearItemDouble : PrizeDrawingTearItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrizeDrawingTearItemDouble _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrizeDrawingTearItemDouble prizeDrawingTearItemDouble = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				}
				if (prizeDrawingTearItemDouble.RewardList != null && prizeDrawingTearItemDouble.RewardList.Count > 0)
				{
					IKujiAwardData kujiAwardData = prizeDrawingTearItemDouble.RewardList[0];
					IKujiAwardData kujiAwardData2 = prizeDrawingTearItemDouble.RewardList[1];
					UUIText? text = prizeDrawingTearItemDouble.GetText(7);
					if (text != null)
					{
						text.SetText("x" + kujiAwardData.Count, true);
					}
					UUIText? text2 = prizeDrawingTearItemDouble.GetText(2);
					if (text2 != null)
					{
						text2.SetText("x" + kujiAwardData.Times, true);
					}
					UUIText? text3 = prizeDrawingTearItemDouble.GetText(8);
					if (text3 != null)
					{
						text3.SetText("x" + kujiAwardData2.Count, true);
					}
					UUIText? text4 = prizeDrawingTearItemDouble.GetText(5);
					if (text4 != null)
					{
						text4.SetText("x" + kujiAwardData2.Times, true);
					}
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						prizeDrawingTearItemDouble.SetItemIconAsync(prizeDrawingTearItemDouble.GetTexture(0), kujiAwardData.ItemId),
						prizeDrawingTearItemDouble.SetTextureAsync(prizeDrawingTearItemDouble.RareIdToTexPath(kujiAwardData.Rare), prizeDrawingTearItemDouble.GetTexture(9)),
						prizeDrawingTearItemDouble.SetItemIconAsync(prizeDrawingTearItemDouble.GetTexture(3), kujiAwardData2.ItemId),
						prizeDrawingTearItemDouble.SetTextureAsync(prizeDrawingTearItemDouble.RareIdToTexPath(kujiAwardData2.Rare), prizeDrawingTearItemDouble.GetTexture(10))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_01ee;
				}
				Log.Instance.Error((ELogModule)199, (ELogAuthor)91, "一番赏刮奖卡传入奖励数据为空！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01ee:
				val.GetResult();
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

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__1))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
