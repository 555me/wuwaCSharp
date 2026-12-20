using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GameplayExchangePopView : UiViewBase
{
	private enum EComponent
	{
		EndTimeIcon,
		EndTimeText,
		ItemAttach,
		CurrencyIcon,
		CurrencyCount,
		DescribeText,
		CancelButton,
		ConfirmButton,
		TipTitleItem,
		NumberSelect,
		LimitText,
		LockItem,
		LockText,
		ItemPanel,
		LeftTimeDescText,
		LeftTimeItem,
		LeftTimeText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshCurrency_003Eb__20_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameplayExchangePopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayExchangePopView gameplayExchangePopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = gameplayExchangePopView.RefreshCurrencyAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshCurrency_003Eb__20_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameplayExchangePopView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayExchangePopView gameplayExchangePopView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				GameplayExchangePopView gameplayExchangePopView2 = _003C_003E4__this;
				gameplayExchangePopView.ViewProxy = gameplayExchangePopView.OpenParam as IGameplayShopExchangePopViewProxy;
				if (gameplayExchangePopView.ViewProxy != null)
				{
					CustomPromise<bool> promise = new CustomPromise<bool>();
					LguiPrefabManager.Instance.LoadPrefabByResourceIdAsync(gameplayExchangePopView.ViewProxy.ShopItemResource, null, (AActor? item, string str, ELguiLoadResultType _) =>
					{
						gameplayExchangePopView2.ShopItem = gameplayExchangePopView2.ViewProxy.ShopItemCreate();
						gameplayExchangePopView2.ShopItem.CreateThenShowByActor(item);
						UUIItem item2 = gameplayExchangePopView2.GetItem(2);
						gameplayExchangePopView2.ShopItem.GetOriginalItem().SetUIParent(item2, false);
						promise.SetResult(true);
					}, "js_undefined", (EResourceLoadPriority)100);
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				goto end_IL_000e;
				IL_00d3:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshCurrencyAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GameplayExchangePopView _003C_003E4__this;

		private CommonPopViewBase _003CpopItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayExchangePopView gameplayExchangePopView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				List<CommonCurrencyItem> list;
				if (gameplayExchangePopView.ViewProxy != null)
				{
					_003CpopItem_003E5__2 = gameplayExchangePopView.ChildPopView.PopItem;
					list = null;
					string currencyItemResourceId = gameplayExchangePopView.ViewProxy.CurrencyItemResourceId;
					UniTask val2;
					if (string.IsNullOrEmpty(currencyItemResourceId))
					{
						val2 = _003CpopItem_003E5__2.SetCurrencyItemList(gameplayExchangePopView.ViewProxy.CurrencyIdList.ToArray());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrencyAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_0181;
					}
					UUIItem costParent = _003CpopItem_003E5__2.GetCostParent();
					if (costParent != null)
					{
						if (gameplayExchangePopView.CustomCurrencyItemList == null)
						{
							gameplayExchangePopView.CustomCurrencyItemList = new CommonCurrencyItemListComponent(costParent);
						}
						gameplayExchangePopView.CustomCurrencyItemList.SetResourceId(currencyItemResourceId);
						val2 = gameplayExchangePopView.CustomCurrencyItemList.SetCurrencyItemList(gameplayExchangePopView.ViewProxy.CurrencyIdList.ToArray());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrencyAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00f9;
					}
				}
				goto end_IL_000e;
				IL_0199:
				if (list != null)
				{
					List<CommonCurrencyItem>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							CommonCurrencyItem current = enumerator.Current;
							current.SetBeforeButtonFunction(gameplayExchangePopView.BeforeEnterPayShop);
							current.SetToPayShopFunction();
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
				goto end_IL_000e;
				IL_00f9:
				val.GetResult();
				list = gameplayExchangePopView.CustomCurrencyItemList.GetCurrencyItemList();
				goto IL_0199;
				IL_0181:
				val.GetResult();
				list = _003CpopItem_003E5__2.GetCurrencyComponent().GetCurrencyItemList();
				goto IL_0199;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpopItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpopItem_003E5__2 = null;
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

	private const string COLOR = "FED12E";

	protected IGameplayShopExchangePopViewProxy? ViewProxy;

	protected TimerHandle? ResellTimerId;

	protected UiPanelBase? ShopItem;

	protected NumberSelectComponent? NumberSelect;

	private CommonCurrencyItemListComponent? CustomCurrencyItemList;

	public GameplayExchangePopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnCancelClick));
		num++;
		span2[num] = (7, new Action(OnConfirmClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (ViewProxy != null)
		{
			NumberSelect = CreateNumberSelectComponent(GetItem(9));
			INumberSelectData data = new INumberSelectData
			{
				MaxNumber = ViewProxy.MaxBuyCount,
				GetExchangeTableText = GetExchangeTableText,
				ValueChangeFunction = ValueChangeFunction
			};
			NumberSelect.Init(data);
			RefreshNumberSelectComponentButtonState();
			GetItem(13).SetUIActive(true);
		}
	}

	protected virtual NumberSelectComponent CreateNumberSelectComponent(UUIItem item)
	{
		return new NumberSelectComponent(item);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		NumberSelect.Destroy();
		ShopItem.Destroy();
		RemoveResellTimer();
	}

	public void RefreshView()
	{
		RefreshShopItem();
		RefreshDescribeText();
		RefreshConfirmButtonState();
		RefreshPriceInfo();
		RefreshCurrency();
		RefreshLockText();
		RefreshNumberSelectComponentButtonState();
		RefreshTipTitleItem();
	}

	public void RefreshShopItem()
	{
		if (ViewProxy != null)
		{
			ViewProxy.ShopItemRefresh();
		}
	}

	public void RefreshDescribeText()
	{
		if (ViewProxy != null)
		{
			GameplayShopUtil.SetText(GetText(5), ViewProxy.DescribeTextData);
		}
	}

	public void RefreshConfirmButtonState()
	{
		bool selfInteractive = ViewProxy.CheckConfirmButtonCanInteract();
		((UUISelectableComponent)GetButton(7)).SetSelfInteractive(selfInteractive);
	}

	public void RefreshPriceInfo()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (ViewProxy != null)
		{
			SetItemIcon(GetTexture(3), ViewProxy.CurrencyId);
			UUIText text = GetText(4);
			int num = ViewProxy.BuyCount * ViewProxy.Price;
			bool flag = ViewProxy.CheckMoneyEnough();
			text.SetText(num.ToString(), true);
			bool flag2 = !flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
	}

	public void RefreshLimitText()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (ViewProxy != null)
		{
			UUIText text = GetText(16);
			bool limitTextItemVisible = ViewProxy.LimitTextItemVisible;
			((UUIItem)text).SetUIActive(limitTextItemVisible);
			if (limitTextItemVisible)
			{
				GameplayShopUtil.SetText(text, ViewProxy.LimitTextData);
				((UUIItem)text).SetColor(FColor.FromHex("FED12E"));
			}
		}
	}

	public void RefreshCurrency()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (ViewProxy != null)
		{
			UiAsyncTask task = new UiAsyncTask("RefreshCurrency", [AsyncStateMachine(typeof(_003C_003CRefreshCurrency_003Eb__20_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CRefreshCurrency_003Eb__20_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CRefreshCurrency_003Eb__20_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrencyAsync_003Ed__21))]
	private UniTask RefreshCurrencyAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrencyAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrencyAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshLockText()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		RemoveResellTimer();
		if (ViewProxy != null)
		{
			bool lockItemVisible = ViewProxy.LockItemVisible;
			GetItem(11).SetUIActive(lockItemVisible);
			if (lockItemVisible)
			{
				GameplayShopUtil.SetText(GetText(12), ViewProxy.LockTextData);
			}
			if (ViewProxy.ReSellTime > 0)
			{
				ResellTimerId = TimerSystem.RealTimeInstance.Delay((TTimerAction)RefreshReSellText, (float)(ViewProxy.ReSellTime * 1000), (Stat)null, (string)null, true, 1f);
			}
		}
	}

	public void RefreshReSellText(float _)
	{
		if (ViewProxy != null)
		{
			ViewProxy.OnResellTimeRefresh();
			RefreshLockText();
		}
	}

	public void RemoveResellTimer()
	{
		if (ResellTimerId != null)
		{
			TimerSystem.RealTimeInstance.Remove(ResellTimerId);
			ResellTimerId = null;
		}
	}

	public void RefreshLeftTimeText()
	{
		if (ViewProxy == null)
		{
			return;
		}
		GetItem(15).SetUIActive(ViewProxy.LeftTimeItemVisible);
		if (ViewProxy.LeftTimeItemVisible)
		{
			GameplayShopUtil.SetText(GetText(14), ViewProxy.LeftTimeDescTextData);
			bool leftTimeTextVisible = ViewProxy.LeftTimeTextVisible;
			UUIText text = GetText(16);
			((UUIItem)text).SetUIActive(leftTimeTextVisible);
			if (leftTimeTextVisible)
			{
				GameplayShopUtil.SetText(text, ViewProxy.LeftTimeTextData);
			}
		}
	}

	public void RefreshTipTitleItem()
	{
		if (ViewProxy != null)
		{
			GetItem(8).SetUIActive(ViewProxy.TipTitleItemVisible);
			if (ViewProxy.TipTitleItemVisible)
			{
				RefreshLimitText();
				RefreshLeftTimeText();
			}
		}
	}

	public void RefreshNumberSelectComponentButtonState()
	{
		if (NumberSelect.GetIfLimit())
		{
			NumberSelect.SetAddReduceButtonActive(state: true);
			NumberSelect.SetAddReduceButtonInteractive(state: false);
		}
	}

	private void BeforeEnterPayShop()
	{
		CloseMe();
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		string text = ViewProxy?.ExchangeTableTextId;
		return new TableTextArgNew((!string.IsNullOrEmpty(text) && !StringUtils.IsEmpty(text)) ? text : "Text_BugCount_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		ViewProxy.BuyCount = selectValue;
		RefreshPriceInfo();
	}

	private void OnCancelClick()
	{
		CloseMe();
	}

	private void OnConfirmClick()
	{
		if (ViewProxy != null)
		{
			ViewProxy.OnConfirmButtonClick(GetViewId());
		}
	}
}
