using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingTearItemDouble : SolarSchoolPrizeDrawingTearItemBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingTearItemDouble _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingTearItemDouble solarSchoolPrizeDrawingTearItemDouble = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				}
				if (solarSchoolPrizeDrawingTearItemDouble.RewardList != null && solarSchoolPrizeDrawingTearItemDouble.RewardList.Count > 0)
				{
					ISolarSchoolPrizeAwardData solarSchoolPrizeAwardData = solarSchoolPrizeDrawingTearItemDouble.RewardList[0];
					ISolarSchoolPrizeAwardData solarSchoolPrizeAwardData2 = solarSchoolPrizeDrawingTearItemDouble.RewardList[1];
					UUIText? text = solarSchoolPrizeDrawingTearItemDouble.GetText(7);
					if (text != null)
					{
						text.SetText("x" + solarSchoolPrizeAwardData.Count, true);
					}
					UUIText? text2 = solarSchoolPrizeDrawingTearItemDouble.GetText(2);
					if (text2 != null)
					{
						text2.SetText("x" + solarSchoolPrizeAwardData.Times, true);
					}
					UUIText? text3 = solarSchoolPrizeDrawingTearItemDouble.GetText(8);
					if (text3 != null)
					{
						text3.SetText("x" + solarSchoolPrizeAwardData2.Count, true);
					}
					UUIText? text4 = solarSchoolPrizeDrawingTearItemDouble.GetText(5);
					if (text4 != null)
					{
						text4.SetText("x" + solarSchoolPrizeAwardData2.Times, true);
					}
					solarSchoolPrizeDrawingTearItemDouble.SetTextureByPath(solarSchoolPrizeDrawingTearItemDouble.GetItemIconPath(solarSchoolPrizeAwardData.ItemId), solarSchoolPrizeDrawingTearItemDouble.GetTexture(0));
					solarSchoolPrizeDrawingTearItemDouble.SetTextureByPath(solarSchoolPrizeDrawingTearItemDouble.GetItemIconPath(solarSchoolPrizeAwardData2.ItemId), solarSchoolPrizeDrawingTearItemDouble.GetTexture(3));
					UniTask val2 = UniTask.WhenAll(new UniTask[2]
					{
						solarSchoolPrizeDrawingTearItemDouble.SetTextureAsync(solarSchoolPrizeDrawingTearItemDouble.RareIdToTexPath(solarSchoolPrizeAwardData.Rare), solarSchoolPrizeDrawingTearItemDouble.GetTexture(9)),
						solarSchoolPrizeDrawingTearItemDouble.SetTextureAsync(solarSchoolPrizeDrawingTearItemDouble.RareIdToTexPath(solarSchoolPrizeAwardData2.Rare), solarSchoolPrizeDrawingTearItemDouble.GetTexture(10))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_0202;
				}
				Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 一番赏刮奖卡传入奖励数据为空！", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0202:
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
