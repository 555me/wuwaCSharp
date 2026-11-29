using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaActivityRewardItem : GridProxyAbstract<CiacconaGalRewardData>
{
	private class EComponentDefine
	{
		public const int BtnE = 0;

		public const int BtnB = 1;

		public const int TextUnfinished = 2;

		public const int ItemFinished = 3;

		public const int TextTitle = 4;

		public const int TextDesc = 5;

		public const int ScrollView = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaActivityRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaActivityRewardItem ciacconaActivityRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaActivityRewardItem.BtnE = new ButtonItem();
					ciacconaActivityRewardItem.BtnB = new ButtonItem();
					ciacconaActivityRewardItem.BtnB.SetFunction(ciacconaActivityRewardItem.OnReceive);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						ciacconaActivityRewardItem.BtnE.CreateByActorAsync(((UActorComponent)ciacconaActivityRewardItem.GetItem(0)).GetOwner()),
						ciacconaActivityRewardItem.BtnB.CreateByActorAsync(((UActorComponent)ciacconaActivityRewardItem.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? ScrollView;

	private ButtonItem? BtnE;

	private ButtonItem? BtnB;

	private CiacconaGalRewardData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreateItem);
	}

	public override void Refresh(CiacconaGalRewardData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), data.Desc);
		BtnB.SetActive(data.CanReceive && !data.IsReceived);
		BtnB.SetRedDotVisible(data.CanReceive && !data.IsReceived);
		BtnE.SetActive(visibility: false);
		((UUIItem)GetText(2)).SetUIActive(!data.CanReceive);
		GetItem(3).SetUIActive(data.IsReceived);
		ScrollView.RefreshByData(data.RewardItemDataList);
	}

	private CommonItemSmallItemGrid CreateItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnReceive(int _)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int id = CiacconaGalModel.Instance.ActivityData.Id;
		CiacconaGalController.Instance.RequestGetActivityProgressReward(id, Data.Id);
	}
}
