using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryShopScrollItem<TGrid> : UiPanelBase where TGrid : ActivityGrid
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryShopScrollItem<TGrid> _003C_003E4__this;

		public int shopId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryShopScrollItem<TGrid> honamiStoryShopScrollItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<IPayShopUnionData> canBuyDataList = honamiStoryShopScrollItem.GetCanBuyDataList((PayShopDefine.EPayShopTabType)shopId);
					UniTask val = honamiStoryShopScrollItem.LoopScrollView.RefreshByDataAsync(canBuyDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__13>(ref val2, ref this);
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

	protected LoopScrollView<TGrid, IPayShopUnionData>? LoopScrollView;

	private readonly UUILoopScrollViewComponent Scroller;

	private readonly UUIItem Item;

	private readonly int SourceViewId;

	private readonly Func<TGrid> GridConstructor;

	public HonamiStoryShopScrollItem(UUILoopScrollViewComponent scroller, UUIItem item, int sourceViewId, Func<TGrid> gridConstructor)
	{
		Scroller = scroller;
		Item = item;
		SourceViewId = sourceViewId;
		GridConstructor = gridConstructor;
	}

	public void AddEventListener()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	public void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Remove(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		List<IPayShopUnionData> canBuyDataList = GetCanBuyDataList(shopId);
		UniTaskExtensions.Forget(LoopScrollView.RefreshByDataAsync(canBuyDataList, keepContentPosition: false, playGridAnim: true));
	}

	private void OnShopVersionCodeChange()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
		Action value = () =>
		{
			UiManager.Instance.CloseViewById(SourceViewId);
		};
		confirmBoxDataNew.FunctionMap.Add(1, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "PayShop:DockyardBuyTabView 商品VersionCode不同步,打开弹窗", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent scroller = Scroller;
		AActor owner = ((UActorComponent)Item).GetOwner();
		LoopScrollView = new LoopScrollView<TGrid, IPayShopUnionData>(scroller, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		AddEventListener();
	}

	private TGrid InitItem()
	{
		return GridConstructor();
	}

	private List<IPayShopUnionData> GetCanBuyDataList(PayShopDefine.EPayShopTabType shopId)
	{
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData(shopId);
		List<IPayShopUnionData> list = new List<IPayShopUnionData>();
		foreach (PayShopGoods item in payShopTabData)
		{
			if (item.IfCanBuy())
			{
				list.Add(item);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(HonamiStoryShopScrollItem<>._003CRefresh_003Ed__13))]
	public UniTask Refresh(int shopId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shopId = shopId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
