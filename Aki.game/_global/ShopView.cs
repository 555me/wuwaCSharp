using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShopView : UiTickViewBase, IUiViewCameraBehavior
{
	private enum EShopViewDefine
	{
		RefreshTimeText,
		RefreshTimeItem,
		NpcName,
		DialogueText,
		ScrollView,
		InfoPanel,
		GridItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshShopItemList_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass37_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_0103: Unknown result type (might be due to invalid IL or missing references)
				//IL_010b: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass37_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						if (obj._003C_003E4__this.ShopItemInfoList == null)
						{
							List<ShopItemFullInfo> shopItemList = ShopModel.Instance.GetShopItemList(obj._003C_003E4__this.ShopId);
							obj._003C_003E4__this.ShopItemInfoList = shopItemList;
						}
						else
						{
							for (int i = 0; i < obj._003C_003E4__this.ShopItemInfoList.Count; i++)
							{
								ShopItemFullInfo shopItemFullInfo = obj._003C_003E4__this.ShopItemInfoList[i];
								ShopItemFullInfo shopItemFullInfoByShopIdAndItemId = ShopModel.Instance.GetShopItemFullInfoByShopIdAndItemId(obj._003C_003E4__this.ShopId, shopItemFullInfo.Id);
								if (shopItemFullInfoByShopIdAndItemId != null)
								{
									obj._003C_003E4__this.ShopItemInfoList[i] = shopItemFullInfoByShopIdAndItemId;
								}
							}
						}
						UniTask val = obj._003C_003E4__this.ShopItemScrollView.RefreshByDataAsync(obj._003C_003E4__this.ShopItemInfoList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshShopItemList_003Eb__0_003Ed>(ref val2, ref this);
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
					if (obj.isFirstRefresh)
					{
						obj._003C_003E4__this.ShopItemScrollView.ClearSelectInfo();
						obj._003C_003E4__this.ShopItemScrollView.SelectGridProxy(0, fireEvent: true);
						obj._003C_003E4__this.OpenItemInfoEvent();
					}
					else if (obj.refreshItemInfo)
					{
						obj._003C_003E4__this.OpenItemInfoEvent();
					}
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

		public ShopView _003C_003E4__this;

		public bool isFirstRefresh;

		public bool refreshItemInfo;

		[AsyncStateMachine(typeof(_003C_003CRefreshShopItemList_003Eb__0_003Ed))]
		internal UniTask _003CRefreshShopItemList_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshShopItemList_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshShopItemList_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShopView shopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					shopView.ShopItemInfoPanelInternal = new ShopItemInfoDetailPanel();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						shopView.ShopItemInfoPanelInternal.CreateThenShowByActorAsync(((UActorComponent)shopView.GetItem(5)).GetOwner()),
						ShopController.Instance.SendShopInfoRequest(ShopModel.Instance.VersionId).AsUniTask()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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

	private int ShopId;

	protected LoopScrollView<ShopMediumItemGrid, ShopItemFullInfo>? ShopItemScrollView;

	private ShopItemInfoDetailPanel? ShopItemInfoPanelInternal;

	private readonly List<CommonCurrencyItem> CurrencyItemList = new List<CommonCurrencyItem>();

	private List<ShopItemFullInfo>? ShopItemInfoList;

	private int? SecondsToRefreshInner;

	private UiCameraHandleData? ViewHandleData;

	public Shop? ShopInfo => ShopModel.Instance.GetShopInfo(ShopId);

	private uint? RefreshTime => ShopInfo?.UpdateTime;

	public int? SecondsToRefresh
	{
		get
		{
			return SecondsToRefreshInner;
		}
		set
		{
			if (value.HasValue && value.Value <= 0 && SecondsToRefreshInner.HasValue && SecondsToRefreshInner.Value > 0)
			{
				ShowRefreshBox();
			}
			SecondsToRefreshInner = value;
		}
	}

	public ShopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		IShopOpenParam shopOpenParam = OpenParam as IShopOpenParam;
		string handleName = "";
		if (shopOpenParam != null && shopOpenParam.UiCameraName != null && shopOpenParam.UiCameraName != "")
		{
			handleName = shopOpenParam.UiCameraName;
		}
		else if (shopOpenParam != null)
		{
			ShopInfo shopInfoConfig = ShopConfig.Instance.GetShopInfoConfig(shopOpenParam.ShopId);
			handleName = shopInfoConfig.UiCamera;
		}
		ViewHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName(handleName);
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraModel.Instance.PopCameraHandle(ViewHandleData);
	}

	protected override void OnBeforeCreate()
	{
		if (OpenParam is IShopOpenParam shopOpenParam)
		{
			string commonPopBgKey = $"ShopView{10000 + shopOpenParam.ShopId}";
			ViewInfo.CommonPopBgKey = commonPopBgKey;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(4, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	private void OnExtendToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		ShopItemFullInfo shopItemFullInfo = callbackParameter.Data as ShopItemFullInfo;
		if (ShopItemInfoList != null && shopItemFullInfo != null)
		{
			int num = ShopItemInfoList.IndexOf(shopItemFullInfo);
			ShopItemScrollView.DeselectCurrentGridProxy();
			if (num >= 0)
			{
				ShopItemScrollView.SelectGridProxy(num);
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (OpenParam is IShopOpenParam shopOpenParam)
		{
			ShopId = shopOpenParam.ShopId;
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		ShopItemScrollView = new LoopScrollView<ShopMediumItemGrid, ShopItemFullInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () =>
		{
			ShopMediumItemGrid shopMediumItemGrid = new ShopMediumItemGrid();
			shopMediumItemGrid.BindOnExtendToggleStateChanged(OnExtendToggleStateChanged);
			return shopMediumItemGrid;
		});
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
		UpdateCurrency();
		SetShopName();
		RefreshShopItemList(isFirstRefresh: true);
		RefreshTimeOnTick();
		GetItem(1).SetUIActive(RefreshTime.HasValue && RefreshTime > 0);
		ShopModel.Instance.CurrentInteractCreatureDataLongId = InteractionModel.Instance.InteractCreatureDataLongId;
	}

	private void ShowNpcName(ShopInfo shopInfo)
	{
		string text = "";
		Entity val = EntitySystem.Instance.Get(ShopModel.Instance.InteractTarget);
		if (val != null)
		{
			text = val.GetComponent<PawnInfoManageComponent>()?.PawnName ?? "";
		}
		GetText(2).SetText(text, true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OpenItemInfo, (Action)OpenItemInfoEvent);
		EventSystem.Instance.Add(EEventName.CloseItemInfo, (Action)CloseItemInfoEvent);
		EventSystem.Instance.Add<int, int>(EEventName.BoughtItem, OnBuyItem);
		EventSystem.Instance.Add<int?>(EEventName.ShopUpdate, OnShopUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OpenItemInfo, (Action)OpenItemInfoEvent);
		EventSystem.Instance.Remove(EEventName.CloseItemInfo, (Action)CloseItemInfoEvent);
		EventSystem.Instance.Remove(EEventName.BoughtItem, (Delegate)new Action<int, int>(OnBuyItem));
		EventSystem.Instance.Remove(EEventName.ShopUpdate, (Delegate)new Action<int?>(OnShopUpdate));
	}

	private void OnSequenceFinish()
	{
		ShopPanelData shopPanelData = new ShopPanelData();
		ShopItemFullInfo openItemInfo = ShopModel.Instance.OpenItemInfo;
		shopPanelData.ItemId = openItemInfo.ItemId;
		shopPanelData.ParamData = openItemInfo.Id;
		shopPanelData.CurrencyId = openItemInfo.GetMoneyId();
		shopPanelData.SingleBuyCount = openItemInfo.StackSize;
		shopPanelData.SingleBuyPrice = openItemInfo.DefaultPrice.CoinPrice;
		shopPanelData.BoughtCount = openItemInfo.BoughtCount;
		shopPanelData.BuyLimit = openItemInfo.BuyLimit;
		shopPanelData.IsLock = openItemInfo.IsLocked;
		shopPanelData.LockText = openItemInfo.LockInfo;
		shopPanelData.InSellTime = openItemInfo.InSellTime();
		shopPanelData.BuySuccessFunction = RequestServer;
		ShopItemInfoPanelInternal.UpdatePanel(shopPanelData);
	}

	private void RequestServer(int itemId, int buyCount, int currencyId, object param)
	{
		ShopController.Instance.SendShopBuyRequest(ShopId, (int)param, currencyId, buyCount, () =>
		{
			ShopPanelData shopPanelData = new ShopPanelData();
			ShopModel.Instance.OpenItemInfo = ShopModel.Instance.GetShopItemFullInfoByShopIdAndItemId(ShopId, ShopModel.Instance.OpenItemInfo.Id);
			ShopItemFullInfo openItemInfo = ShopModel.Instance.OpenItemInfo;
			shopPanelData.ItemId = openItemInfo.ItemId;
			shopPanelData.ParamData = openItemInfo.Id;
			shopPanelData.CurrencyId = openItemInfo.GetMoneyId();
			shopPanelData.SingleBuyCount = openItemInfo.StackSize;
			shopPanelData.SingleBuyPrice = openItemInfo.DefaultPrice.CoinPrice;
			shopPanelData.BoughtCount = openItemInfo.BoughtCount;
			shopPanelData.BuyLimit = openItemInfo.BuyLimit;
			shopPanelData.IsLock = openItemInfo.IsLocked;
			shopPanelData.LockText = openItemInfo.LockInfo;
			shopPanelData.InSellTime = openItemInfo.InSellTime();
			shopPanelData.BuySuccessFunction = RequestServer;
			ShopItemInfoPanelInternal.UpdatePanel(shopPanelData);
		});
	}

	protected override void OnTick(float delta)
	{
		RefreshTimeOnTick();
	}

	private void RefreshTimeOnTick()
	{
		if (!RefreshTime.HasValue || RefreshTime == 0)
		{
			GetItem(1).SetUIActive(false);
			return;
		}
		string text = FormatCountdown();
		if (text != null)
		{
			LguiUtil.Instance.SetLocalText(GetText(0), "RefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(text));
		}
	}

	protected override void OnBeforeDestroy()
	{
		ShopItemInfoList?.Clear();
		if (ShopItemScrollView != null)
		{
			ShopItemScrollView.ClearGridProxies();
		}
		if (ShopItemInfoPanelInternal != null)
		{
			ShopItemInfoPanelInternal.Destroy();
		}
		foreach (CommonCurrencyItem currencyItem in CurrencyItemList)
		{
			currencyItem.Destroy();
		}
		AUIBaseActor rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnBuyItem(int shopId, int id)
	{
		RefreshShopItemList();
		UpdateCurrency();
	}

	private void OnShopUpdate(int? shopId)
	{
		if (ShopId == shopId)
		{
			RefreshShopItemList(isFirstRefresh: false, refreshItemInfo: true);
		}
	}

	private void OpenItemInfoEvent()
	{
		PlaySequence("Sle", OnSequenceFinish);
		ShopModel.Instance.OpenItemInfo = ShopModel.Instance.GetShopItemFullInfoByShopIdAndItemId(ShopId, ShopModel.Instance.OpenItemInfo.Id);
		ShopPanelData shopPanelData = new ShopPanelData();
		ShopItemFullInfo openItemInfo = ShopModel.Instance.OpenItemInfo;
		shopPanelData.ItemId = openItemInfo.ItemId;
		shopPanelData.ParamData = openItemInfo.Id;
		shopPanelData.CurrencyId = openItemInfo.GetMoneyId();
		shopPanelData.SingleBuyCount = openItemInfo.StackSize;
		shopPanelData.SingleBuyPrice = openItemInfo.DefaultPrice.CoinPrice;
		shopPanelData.BoughtCount = openItemInfo.BoughtCount;
		shopPanelData.BuyLimit = openItemInfo.BuyLimit;
		shopPanelData.IsLock = openItemInfo.IsLocked;
		shopPanelData.LockText = openItemInfo.LockInfo;
		shopPanelData.InSellTime = openItemInfo.InSellTime();
		shopPanelData.BuySuccessFunction = RequestServer;
		ShopItemInfoPanelInternal.UpdatePanel(shopPanelData);
	}

	private void CloseItemInfoEvent()
	{
		if (UiViewSequence != null)
		{
			UiViewSequence.PlaySequence("UnSle");
		}
	}

	protected void SetShopName()
	{
	}

	protected void UpdateCurrency()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable shopConfig = ShopModel.Instance.GetShopConfig(ShopId);
		if (shopConfig.HasValue)
		{
			ShowNpcName(shopConfig.Value);
		}
	}

	protected void RefreshShopItemList(bool isFirstRefresh = false, bool refreshItemInfo = false)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isFirstRefresh = isFirstRefresh;
		CS_0024_003C_003E8__locals4.refreshItemInfo = refreshItemInfo;
		UiAsyncTask task = new UiAsyncTask("ShopView.RefreshShopItemList", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass37_0._003C_003CRefreshShopItemList_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass37_0._003C_003CRefreshShopItemList_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass37_0._003C_003CRefreshShopItemList_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	protected string? FormatCountdown()
	{
		uint? refreshTime = RefreshTime;
		if (!refreshTime.HasValue)
		{
			return null;
		}
		int num = (int)Math.Truncate((double)refreshTime.Value - TimeUtil.Instance.GetServerTime());
		SecondsToRefresh = num;
		if (num <= 0)
		{
			ShopController.Instance.SendShopUpdateRequest(ShopId);
			return null;
		}
		return ShopUtils.FormatTime(num);
	}

	private void ShowRefreshBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ShowTimeDownTips);
		Action value = () =>
		{
			ShopController.Instance.SendShopUpdateRequest(ShopId);
		};
		confirmBoxDataNew.FunctionMap[1] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
