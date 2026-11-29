using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurnitureShopScrollItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureShopScrollItem _003C_003E4__this;

		public int shopId;

		public FurnitureFilterConfig filterConfig;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureShopScrollItem furnitureShopScrollItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PayShopGoods> dataList = furnitureShopScrollItem.GetDataList(shopId, filterConfig);
					List<FurnitureShopGridItemProxy> list = new List<FurnitureShopGridItemProxy>();
					List<PayShopGoods>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayShopGoods current = enumerator.Current;
							FurnitureShopGridItemProxy furnitureShopGridItemProxy = new FurnitureShopGridItemProxy();
							furnitureShopGridItemProxy.UpdateFromPayShopGoods(current);
							list.Add(furnitureShopGridItemProxy);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = furnitureShopScrollItem.LoopScrollView.RefreshByDataAsync(list, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__7>(ref val2, ref this);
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

	protected LoopScrollView<FurnitureShopGridItem, FurnitureShopGridItemProxy> LoopScrollView;

	private readonly UUILoopScrollViewComponent? Scroller;

	private readonly UUIItem? Item;

	public FurnitureShopScrollItem(UUILoopScrollViewComponent scroller, UUIItem item)
	{
		Scroller = scroller;
		Item = item;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? scroller = Scroller;
		AActor owner = ((UActorComponent)Item).GetOwner();
		LoopScrollView = new LoopScrollView<FurnitureShopGridItem, FurnitureShopGridItemProxy>(scroller, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
	}

	private FurnitureShopGridItem InitItem()
	{
		return new FurnitureShopGridItem();
	}

	private List<PayShopGoods> GetDataList(int shopId, FurnitureFilterConfig filterConfig)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId);
		int[] array = filterConfig.TagList();
		List<PayShopGoods> list = new List<PayShopGoods>();
		foreach (PayShopGoods item in payShopTabData)
		{
			Furniture furnitureConfigByGoodsData = FurnitureModel.Instance.GetFurnitureConfigByGoodsData(item);
			if (Array.IndexOf(array, furnitureConfigByGoodsData.TagId) >= 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__7))]
	public UniTask Refresh(int shopId, FurnitureFilterConfig filterConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shopId = shopId;
		obj.filterConfig = filterConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
