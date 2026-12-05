using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopRootView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		Content,
		TimeItem,
		TimeText,
		UidText,
		ServiceItem,
		ServiceButton,
		ServiceRedDot,
		ExchangeShopTip,
		ShopRuleButton,
		AccumulateCurrencyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopRootView _003C_003E4__this;

		private bool _003CpayShopResult_003E5__2;

		private bool _003CtotalTopUpResult_003E5__3;

		private Awaiter<(bool, bool)> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopRootView payShopRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<(bool, bool)> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a5;
					}
					val2 = UniTask.WhenAll<bool, bool>(PayShopController.Instance.SendRequestPayShopInfo(needErrorCode: true, UiDefine.UI_REQUEST_TIMEOUT), (TotalTopUpController.Instance != null) ? TotalTopUpController.Instance.RequestScoreInfoAsync(UiDefine.UI_REQUEST_TIMEOUT) : UniTask.FromResult<bool>(true)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, bool)>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(bool, bool) result = val2.GetResult();
				_003CpayShopResult_003E5__2 = result.Item1;
				_003CtotalTopUpResult_003E5__3 = result.Item2;
				payShopRootView.AccumulateItem = new PayShopAccumulateItem();
				List<UniTask> list = new List<UniTask>();
				UniTask item = payShopRootView.AccumulateItem.CreateByActorAsync(((UActorComponent)payShopRootView.GetItem(10)).GetOwner());
				list.Add(item);
				TotalTopUpController instance = TotalTopUpController.Instance;
				if (instance != null && instance.CheckCurrentTotalUpRunning())
				{
					string currentEnterResourcesId = TotalTopUpController.Instance.GetCurrentEnterResourcesId();
					if (currentEnterResourcesId != "")
					{
						payShopRootView.TotalTopUpEnterItem = new TotalTopUpPageActivityEnterPanel();
						UniTask item2 = payShopRootView.TotalTopUpEnterItem.CreateByResourceIdAsync(currentEnterResourcesId, payShopRootView.GetItem(1));
						list.Add(item2);
					}
				}
				UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_01a5;
				IL_01a5:
				val.GetResult();
				payShopRootView.TotalTopUpEnterItem?.SetUiActive(visibility: false);
				if (!(_003CpayShopResult_003E5__2 & _003CtotalTopUpResult_003E5__3))
				{
					payShopRootView.CloseMe();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrency_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopDefine.EPayShopTabType payShopId;

		public PayShopRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopRootView payShopRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney(payShopId);
					UniTask val = payShopRootView.RefreshCurrencyByMoney(payShopInfoMoney);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__38>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrencyByMoney_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopRootView _003C_003E4__this;

		public IReadOnlyList<int> money;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopRootView payShopRootView = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00a9;
					}
					if (payShopRootView.TabComponent != null)
					{
						UniTask val2 = payShopRootView.TabComponent.SetCurrencyItemList(NoLinq.ToList<int>((IEnumerable<int>)money));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrencyByMoney_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_00a9;
					}
					Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 刷新货币栏失败  RefreshCurrencyByMoney this.TabComponent Null", default(ReadOnlySpan<(string, object)>));
					goto end_IL_0011;
					IL_00a9:
					val.GetResult();
					payShopRootView.AccumulateItem?.RefreshCurrencyTex(money[0]);
					List<CommonCurrencyItem> currencyItemList = payShopRootView.TabComponent.GetCurrencyItemList();
					if (currencyItemList == null)
					{
						Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 刷新货币栏失败  RefreshCurrencyByMoney currentCurrencyList Null", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						List<CommonCurrencyItem>.Enumerator enumerator = currencyItemList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								CommonCurrencyItem current = enumerator.Current;
								if (current == null)
								{
									Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 跳过货币格子刷新，格子为空", new ReadOnlySpan<(string, object)>(("PayShopId", (object)payShopRootView.PayShopId)));
								}
								else if (current.IsCreating || current.IsDestroyOrDestroying)
								{
									Log instance = Log.Instance;
									_003C_003Ey__InlineArray5<(string, object)> buffer = default;
									buffer[0] = ("PayShopId", payShopRootView.PayShopId);
									buffer[1] = ("ComponentId", current.ComponentId);
									buffer[2] = ("ItemId", current.ItemId);
									buffer[3] = ("IsCreating", current.IsCreating);
									buffer[4] = ("IsDestroyOrDestroying", current.IsDestroyOrDestroying);
									instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 跳过货币格子刷新，格子正在创建或已进入销毁流程", (ReadOnlySpan<(string, object)>)buffer);
								}
								else
								{
									if (payShopRootView.PayShopId == PayShopDefine.EPayShopTabType.Recharge)
									{
										current.SetButtonActive(bActive: false);
									}
									else
									{
										current.RefreshAddButtonActive();
									}
									current.SetToPayShopFunction();
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 刷新货币栏失败", new ReadOnlySpan<(string, object)>(("Exception", (object)ex.ToString())));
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

	protected PayShopDefine.EPayShopTabType? PayShopId = PayShopDefine.EPayShopTabType.Recommend;

	protected TabComponentWithCaptionItem<PayShopTabItem>? TabComponent;

	protected TabViewComponent<PayShopDefine.EPayShopTabType>? TabViewComponent;

	protected List<int> TabShopList = new List<int>();

	protected bool CountDownTextActive;

	protected UUIText? CountDownText;

	protected double? UpdateInterval;

	protected List<PayShopGoods> GoodsList = new List<PayShopGoods>();

	protected bool AllowTick;

	private bool SendRequestState;

	protected PayShopViewData? PayShopViewData;

	private PayShopDefine.EPayShopTabType? TargetPayShopId;

	private PayShopAccumulateItem? AccumulateItem;

	private TotalTopUpPageActivityEnterPanel? TotalTopUpEnterItem;

	protected override void OnBeforeCreate()
	{
		PayShopViewData = OpenParam as PayShopViewData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickService));
		num++;
		span2[num] = (9, new Action(OnClickShopRuleButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		TotalTopUpEnterItem?.PlayStartSequence();
	}

	protected override void OnStart()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		CommonTabComponentData<PayShopTabItem> data = new CommonTabComponentData<PayShopTabItem>(TabItemProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<PayShopTabItem>(GetItem(0), data, BackClick);
		TabViewComponent = new TabViewComponent<PayShopDefine.EPayShopTabType>(GetItem(1));
		RefreshUid();
		PayShopId = null;
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetRaycastTarget(true);
		CountDownText = GetText(3);
		CountDownTextActive = GetItem(2).bIsUIActive;
		GetItem(2).SetUIActive(false);
		CountDownTextActive = false;
		TabComponent.SetTitle("");
		TabComponent.SetTitleIconVisible(state: false);
		BindServiceRedDot();
		RefreshShopRuleButtonState();
		RefreshTotalTopUpEnterItem();
	}

	private void BindServiceRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.CustomerService, GetItem(7));
	}

	private void UnBindServiceRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.CustomerService, GetItem(7));
	}

	private void OnClickService()
	{
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 打开客服反馈", default(ReadOnlySpan<(string, object)>));
		KuroSdkController.Instance.OpenCustomerService(EKuroSdkOpenCustomerServerType.Pay);
	}

	private void OnClickShopRuleButton()
	{
		string text = "";
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		if (packageLanguage == "ko")
		{
			text = CommonConfig.Instance.GetKoShopRuleUrl();
		}
		else if (packageLanguage == "ja")
		{
			text = CommonConfig.Instance.GetJaShopRuleUrl();
		}
		if (text != "")
		{
			KuroSdkController.Instance.OpenExternalUrl(text);
		}
		else
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)10, "PayShop:Root 打开商城规则失败，没有配置链接", new ReadOnlySpan<(string, object)>(("url", (object)text)));
		}
	}

	private void RefreshShopRuleButtonState()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		bool flag = packageLanguage == "ko" || packageLanguage == "ja";
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(flag && KuroSdkController.Instance.GetIfGlobalSdk());
	}

	private void RefreshTotalTopUpEnterItem()
	{
		bool flag = (PayShopViewData?.ShowShopIdList?.Count).GetValueOrDefault() == 0;
		bool flag2 = TotalTopUpController.Instance?.CheckCurrentTotalUpRunning() ?? false;
		bool uiActive = flag & flag2;
		TotalTopUpEnterItem?.SetUiActive(uiActive);
	}

	private void BackClick()
	{
		CloseMe();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, RefreshAllPayShop);
		EventSystem.Instance.Add(EEventName.SwitchPayShopTabItem, (Delegate)new Action<PayShopDefine.EPayShopTabType, int>(SwitchPayShopTabItem));
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, RefreshGoods);
		EventSystem.Instance.Add<PayShopDefine.EPayShopTabType>(EEventName.SwitchPayShopView, SwitchPayShop);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, RefreshPayShop);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.RefreshGoodsList, RefreshGoodsList);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, HashSet<int>>>(EEventName.UnLockGoods, UnLockGoods);
		EventSystem.Instance.Add(EEventName.ShopVersionCodeChange, (Action)ShopVersionCodeChange);
		EventSystem.Instance.Add<string, IReadOnlyList<string>>(EEventName.RefreshShopAccumulateCurrency, OnAccumulateCurrencyUpdate);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.TryRefreshRootShopMoney, TryRefreshRootShopMoney);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccessForRefresh);
		EventSystem.Instance.Add<int>(EEventName.GoodsSoldOut, OnGoodsSoldOutForRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IEnumerable<PayShopDefine.EPayShopTabType>>(EEventName.RefreshAllPayShop, RefreshAllPayShop);
		EventSystem.Instance.Remove(EEventName.SwitchPayShopTabItem, (Delegate)new Action<PayShopDefine.EPayShopTabType, int>(SwitchPayShopTabItem));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(RefreshGoods));
		EventSystem.Instance.Remove<PayShopDefine.EPayShopTabType>(EEventName.SwitchPayShopView, SwitchPayShop);
		EventSystem.Instance.Remove(EEventName.RefreshPayShop, (Delegate)new Action<int, bool>(RefreshPayShop));
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.RefreshGoodsList, RefreshGoodsList);
		EventSystem.Instance.Remove(EEventName.UnLockGoods, (Delegate)new Action<IReadOnlyDictionary<int, HashSet<int>>>(UnLockGoods));
		EventSystem.Instance.Remove(EEventName.ShopVersionCodeChange, (Action)ShopVersionCodeChange);
		EventSystem.Instance.Remove<string, IReadOnlyList<string>>(EEventName.RefreshShopAccumulateCurrency, OnAccumulateCurrencyUpdate);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.TryRefreshRootShopMoney, TryRefreshRootShopMoney);
		EventSystem.Instance.Remove<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccessForRefresh);
		EventSystem.Instance.Remove<int>(EEventName.GoodsSoldOut, OnGoodsSoldOutForRefresh);
	}

	private PayShopTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = TabShopList[index];
		int payShopInfoDynamicTabId = PayShopModel.Instance.GetPayShopInfoDynamicTabId((PayShopDefine.EPayShopTabType)num);
		UiDynamicTab tabViewConfById = DynamicTabConfig.Instance.GetTabViewConfById(payShopInfoDynamicTabId);
		EUiTabViewName eUiTabViewName = (EUiTabViewName)tabViewConfById.ChildViewName;
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 点击切换界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)eUiTabViewName)));
		RefreshServiceButton(num);
		TargetPayShopId = (PayShopDefine.EPayShopTabType)num;
		PayShopController.Instance.SendRequestPayShopUpdate((PayShopDefine.EPayShopTabType)num, isSwitch: true);
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int payShopId = TabShopList[index];
		Nullable tabInfoByPayShopIdId = PayShopModel.Instance.GetTabInfoByPayShopIdId(payShopId);
		UiDynamicTab value = tabInfoByPayShopIdId.Value;
		string icon = value.Icon;
		value = tabInfoByPayShopIdId.Value;
		return new CommonTabData(icon, new CommonTabTitleData(value.TabName));
	}

	protected override void OnAfterShow()
	{
		if (!PayShopId.HasValue)
		{
			SelectDefaultPayShop();
			RefreshCountDownText();
		}
		else
		{
			TabViewComponent.SetCurrentTabViewState(bShow: true);
		}
	}

	private void RefreshServiceButton(int? payShopId)
	{
		UUIItem item = GetItem(5);
		if (!payShopId.HasValue)
		{
			item.SetUIActive(false);
		}
		else if (!KuroSdkController.Instance.NeedShowCustomerService())
		{
			item.SetUIActive(false);
		}
		else
		{
			item.SetUIActive(payShopId == 100);
		}
	}

	private void RefreshUid()
	{
		LguiUtil.Instance.SetLocalText(GetText(4), "FriendMyUid", new _003C_003Ez__ReadOnlySingleElementList<object>(FunctionModel.Instance.PlayerId.ToString()));
	}

	protected override void OnAfterHide()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: false);
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.HidePlayStationStoreIcon();
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindServiceRedDot();
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
		TabShopList.Clear();
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__38))]
	protected UniTask RefreshCurrency(PayShopDefine.EPayShopTabType payShopId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.payShopId = payShopId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryRefreshRootShopMoney(IReadOnlyList<int> money)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshCurrencyByMoney(money);
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrencyByMoney_003Ed__40))]
	private UniTask RefreshCurrencyByMoney(IReadOnlyList<int> money)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrencyByMoney_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.money = money;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrencyByMoney_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectDefaultPayShop()
	{
		PayShopJumpParam payShopJumpParam = PayShopViewData?.JumpTabResolver?.Invoke();
		if (payShopJumpParam != null && PayShopViewData != null)
		{
			PayShopViewData.PayShopId = payShopJumpParam.PayShopId;
			PayShopViewData.SwitchId = payShopJumpParam.SwitchId;
		}
		TabShopList = BuildTabShopList();
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 页签数据", new ReadOnlySpan<(string, object)>(("TabShopList", (object)TabShopList)));
		if (PayShopViewData != null && PayShopViewData.PayShopId != PayShopDefine.EPayShopTabType.Default)
		{
			int num = TabShopList.IndexOf((int)PayShopViewData.PayShopId);
			RefreshTabItem(TabShopList, (num >= 0) ? num : 0);
		}
		else
		{
			RefreshTabItem(TabShopList);
		}
	}

	private List<int> BuildTabShopList()
	{
		bool iosAuditFirstDownloadTip = BaseConfigController.Instance.GetIosAuditFirstDownloadTip();
		PayShopViewData? payShopViewData = PayShopViewData;
		List<int> list;
		if (payShopViewData != null && payShopViewData.ShowShopIdList?.Count > 0)
		{
			list = new List<int>(PayShopViewData.ShowShopIdList);
		}
		else
		{
			list = new List<int>();
			foreach (PayShopDefine.EPayShopTabType payShopId in PayShopModel.Instance.GetPayShopIdList())
			{
				int payShopInfoTabViewType = PayShopModel.Instance.GetPayShopInfoTabViewType(payShopId);
				if (iosAuditFirstDownloadTip)
				{
					foreach (PayShopDefine.EShopTabViewType item in PayShopDefine.iosLimitModePayShopViewType)
					{
						if (item == (PayShopDefine.EShopTabViewType)payShopInfoTabViewType)
						{
							list.Add((int)payShopId);
							break;
						}
					}
					continue;
				}
				foreach (PayShopDefine.EShopTabViewType item2 in PayShopDefine.payShopViewTabType)
				{
					if (item2 == (PayShopDefine.EShopTabViewType)payShopInfoTabViewType)
					{
						list.Add((int)payShopId);
						break;
					}
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (int item3 in list)
		{
			if (PayShopModel.Instance.IsPayShopVisible((PayShopDefine.EPayShopTabType)item3))
			{
				list2.Add(item3);
			}
		}
		return list2;
	}

	private void OnPayItemSuccessForRefresh(PayItemSuccess _)
	{
		TryRefreshTabShopList();
	}

	private void OnGoodsSoldOutForRefresh(int _)
	{
		TryRefreshTabShopList();
	}

	private void TryRefreshTabShopList()
	{
		if (TabComponent == null)
		{
			return;
		}
		List<int> list = BuildTabShopList();
		if (IsSameShopList(TabShopList, list))
		{
			return;
		}
		PayShopDefine.EPayShopTabType? payShopId = PayShopId;
		int num = 0;
		if (payShopId.HasValue)
		{
			int num2 = list.IndexOf((int)payShopId.Value);
			if (num2 >= 0)
			{
				num = num2;
			}
		}
		TabShopList = list;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("TabShopList", list);
		buffer[1] = ("SelectIndex", num);
		instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root TabShopList可见性变更", (ReadOnlySpan<(string, object)>)buffer);
		RefreshTabItem(TabShopList, num);
	}

	private bool IsSameShopList(List<int> a, List<int> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshAllPayShop(IEnumerable<PayShopDefine.EPayShopTabType> idList)
	{
		RefreshTabItem(TabShopList);
	}

	private void RefreshTabItem(List<int> numberList, int selectedIndex = 0)
	{
		int length = numberList.Count;
		Action callBack = () =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < length; i++)
			{
				PayShopTabItem? tabItemByIndex = TabComponent.GetTabItemByIndex(i);
				int num = TabShopList[i];
				UUIText nameTextComponent = tabItemByIndex.GetNameTextComponent();
				UiDynamicTab value = PayShopModel.Instance.GetTabInfoByPayShopIdId(num).Value;
				tabItemByIndex.RefreshContentItem((PayShopDefine.EPayShopTabType)num);
				tabItemByIndex.BindRedDot(ERedDotName.PayShopInstance, num);
				LguiUtil.Instance.SetLocalTextNew(nameTextComponent, value.TabName);
			}
			Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 选择页签", new ReadOnlySpan<(string, object)>(("Index", (object)selectedIndex)));
			TabComponent?.SelectToggleByIndex(selectedIndex);
		};
		TabComponent.RefreshTabItemByLength(length, callBack);
	}

	public void SwitchPayShopTabItem(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		int index = TabShopList.IndexOf((int)payShopId);
		if (PayShopViewData != null)
		{
			PayShopViewData.SwitchId = tabId;
		}
		else
		{
			PayShopViewData = new PayShopViewData();
			PayShopViewData.PayShopId = payShopId;
			PayShopViewData.SwitchId = tabId;
		}
		TabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	private void RefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (shopId == PayShopId)
		{
			((IUiTabViewRefresh)TabViewComponent.GetCurrentTabView()).RefreshView(tabId);
		}
	}

	private void SwitchPayShop(PayShopDefine.EPayShopTabType payShopId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (TargetPayShopId == payShopId)
		{
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.HidePlayStationStoreIcon();
			}
			int payShopInfoDynamicTabId = PayShopModel.Instance.GetPayShopInfoDynamicTabId(payShopId);
			UiDynamicTab tabViewConfById = DynamicTabConfig.Instance.GetTabViewConfById(payShopInfoDynamicTabId);
			EUiTabViewName eUiTabViewName = (EUiTabViewName)tabViewConfById.ChildViewName;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", eUiTabViewName);
			buffer[1] = ("Switch", PayShopViewData?.SwitchId);
			instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 切换界面", (ReadOnlySpan<(string, object)>)buffer);
			TabComponent?.SetTitleIconVisible(state: true);
			PayShopId = payShopId;
			RefreshCurrency(payShopId);
			int index = TabShopList.IndexOf((int)payShopId);
			PayShopTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
			if (payShopId == PayShopDefine.EPayShopTabType.Recommend)
			{
				TabViewComponent.ToggleCallBack(payShopId, eUiTabViewName, tabItemByIndex, PayShopViewData?.RecommendId);
			}
			else
			{
				TabViewComponent.ToggleCallBack(payShopId, eUiTabViewName, tabItemByIndex, PayShopViewData?.SwitchId);
			}
			TabComponent?.LateScrollToToggleByIndex(index);
			UpdateGoodsList();
			UpdateInterval = 0.0;
			if (PayShopViewData != null)
			{
				PayShopViewData.SwitchId = null;
				PayShopViewData.RecommendId = null;
			}
			if (payShopId == PayShopDefine.EPayShopTabType.Recharge)
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.PayShopRechargeRedDot, value: true);
				EventSystem.Instance.Emit(EEventName.RefreshPayShopInstanceRedDot, payShopId);
			}
		}
	}

	private void RefreshPayShop(int payShopId, bool ifItemRefresh)
	{
		if (ifItemRefresh)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			Action value = () =>
			{
				UpdatePayShopView();
				CloseExchangePopView();
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 商品数据不同步,打开弹窗", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void UpdatePayShopView()
	{
		((IUiTabViewRefresh)TabViewComponent.GetCurrentTabView()).RefreshView();
		UpdateGoodsList();
		ICountDown payShopCountDownData = PayShopModel.Instance.GetPayShopCountDownData(PayShopId.Value);
		if (payShopCountDownData != null && payShopCountDownData.RemainingTime > TimeUtil.Instance.TimeDeviation)
		{
			UpdateInterval = payShopCountDownData.RemainingTime * 1000.0;
		}
		SendRequestState = false;
		TryRefreshTabShopList();
	}

	private void RefreshGoodsList(IReadOnlySet<int> tabSet)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
		Action value = () =>
		{
			((IUiTabViewRefresh)TabViewComponent.GetCurrentTabView()).RefreshView(tabSet);
			UpdateGoodsList();
			CloseExchangePopView();
		};
		confirmBoxDataNew.FunctionMap.Add(1, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ShopVersionCodeChange()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
		Action value = () =>
		{
			CloseMe();
			CloseExchangePopView();
		};
		confirmBoxDataNew.FunctionMap.Add(1, value);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:Root 商品VersionCode不同步,打开弹窗", default(ReadOnlySpan<(string, object)>));
	}

	private void OnAccumulateCurrencyUpdate(string textId, IReadOnlyList<string> args)
	{
		AccumulateItem?.SetUiActive(visibility: true);
		AccumulateItem?.RefreshTextById(textId, args);
	}

	private void CloseExchangePopView()
	{
		UiManager.Instance.CloseView(EUiViewName.GiftPackageDetailsView);
		UiManager.Instance.CloseView(EUiViewName.ExchangePopView);
	}

	private void UnLockGoods(IReadOnlyDictionary<int, HashSet<int>> payShopSet)
	{
		if (payShopSet.TryGetValue((int)PayShopId.Value, out HashSet<int> value))
		{
			((IUiTabViewRefresh)TabViewComponent.GetCurrentTabView()).RefreshView(value);
		}
	}

	protected void UpdateTime(float delta)
	{
		if (!UpdateInterval.HasValue)
		{
			return;
		}
		if (UpdateInterval > 0.0)
		{
			UpdateInterval -= delta;
			return;
		}
		RefreshCountDownText();
		ICountDown payShopCountDownData = PayShopModel.Instance.GetPayShopCountDownData(PayShopId.Value);
		if (payShopCountDownData != null)
		{
			UpdateInterval = payShopCountDownData.RemainingTime * 1000.0;
		}
	}

	protected void RefreshCountDownText()
	{
		if (!PayShopId.HasValue)
		{
			CountDownTextActive = false;
			GetItem(2).SetUIActive(false);
			UpdateInterval = null;
			return;
		}
		ICountDown payShopCountDownData = PayShopModel.Instance.GetPayShopCountDownData(PayShopId.Value);
		if (payShopCountDownData == null)
		{
			CountDownTextActive = false;
			GetItem(2).SetUIActive(false);
			UpdateInterval = null;
		}
		else if (payShopCountDownData.CountDownText == null)
		{
			CountDownTextActive = false;
			GetItem(2).SetUIActive(false);
			if (UpdateInterval.HasValue && UpdateInterval <= 0.0 && !SendRequestState)
			{
				PayShopController.Instance.SendRequestPayShopUpdate(PayShopId.Value, isSwitch: false);
				SendRequestState = true;
			}
			UpdateInterval = null;
		}
		else
		{
			if (!CountDownTextActive)
			{
				GetItem(2).SetUIActive(true);
				CountDownTextActive = true;
			}
			string endTimeShowText = PayShopGoods.GetEndTimeShowText(PayShopModel.Instance.GetPayShopUpdateTime(PayShopId.Value));
			LguiUtil.Instance.SetLocalText(CountDownText, "RefreshTime", new _003C_003Ez__ReadOnlySingleElementList<object>(endTimeShowText));
		}
	}

	protected void UpdateGoodsList()
	{
		GoodsList = PayShopModel.Instance.GetNeedCheckGoods(PayShopId.Value);
		AllowTick = true;
	}

	protected void TickGoodList()
	{
		if (!AllowTick)
		{
			return;
		}
		if (GoodsList == null || GoodsList.Count <= 0)
		{
			AllowTick = false;
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (PayShopGoods goods in GoodsList)
		{
			if (goods.NeedUpdate())
			{
				if (goods.IsDirect())
				{
					list.Add(goods.GetGoodsId());
				}
				else
				{
					list2.Add(goods.GetGoodsId());
				}
			}
		}
		if (list2.Count > 0 || list.Count > 0)
		{
			AllowTick = false;
			Log.Instance.Info((ELogModule)65, (ELogAuthor)28, "请求刷新商品", new ReadOnlySpan<(string, object)>(("goodsList", (object)list2)));
			if (list2.Count > 0)
			{
				PayShopController.Instance.SendRequestPayShopItemUpdate(list2.ToArray());
			}
			if (list.Count > 0)
			{
				PayGiftController.Instance.SendPayGiftInfoRequest(needRefreshEvent: true);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		TickGoodList();
		UpdateTime(delta);
		TotalTopUpEnterItem?.OnTick();
	}
}
