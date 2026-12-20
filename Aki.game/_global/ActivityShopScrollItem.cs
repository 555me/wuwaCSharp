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

public class ActivityShopScrollItem<TGrid> : UiPanelBase where TGrid : IActivityGrid
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int shopId;

		public ActivityShopScrollItem<TGrid> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityShopScrollItem<TGrid> activityShopScrollItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId);
					UniTask val = activityShopScrollItem.LoopScrollView.RefreshByDataAsync(new List<IPayShopUnionData>(payShopTabData), keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__12>(ref val2, ref this);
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
				PayShopModel.Instance.ReadShopItemCheckFlag((PayShopDefine.EPayShopTabType)shopId);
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

	protected LoopScrollView<ActivityGrid, IPayShopUnionData>? LoopScrollView;

	private readonly UUILoopScrollViewComponent Scroller;

	private readonly UUIItem Item;

	private readonly int SourceViewId;

	private readonly Func<TGrid> GridConstructor;

	public ActivityShopScrollItem(UUILoopScrollViewComponent scroller, UUIItem item, int sourceViewId, Func<TGrid> gridConstructor)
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData(shopId);
		UniTaskExtensions.Forget(LoopScrollView.RefreshByDataAsync(new List<IPayShopUnionData>(payShopTabData), keepContentPosition: false, playGridAnim: true));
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
		Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "PayShop:DockyardBuyTabView 商品VersionCode不同步,打开弹窗", default(ReadOnlySpan<(string, object)>));
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent scroller = Scroller;
		AActor owner = ((UActorComponent)Item).GetOwner();
		LoopScrollView = new LoopScrollView<ActivityGrid, IPayShopUnionData>(scroller, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		AddEventListener();
	}

	private ActivityGrid InitItem()
	{
		return GridConstructor() as ActivityGrid;
	}

	[AsyncStateMachine(typeof(ActivityShopScrollItem<>._003CRefresh_003Ed__12))]
	public UniTask Refresh(int shopId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shopId = shopId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
