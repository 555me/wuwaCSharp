using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RegressBpBuyLevelView : UiViewBase
{
	private class EComponents
	{
		public const int ItemScrollView = 0;

		public const int TxtTitle = 1;

		public const int BtnCancel = 2;

		public const int BtnBuy = 3;

		public const int TxtDescribe = 4;

		public const int NumberControlItem = 5;

		public const int TxtCost = 6;

		public const int InsufficientTip = 7;

		public const int IconCost = 8;

		public const int TxtInsufficient = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshingGridsAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpBuyLevelView _003C_003E4__this;

		public int targetLevel;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RegressBpBuyLevelView regressBpBuyLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					regressBpBuyLevelView.IsRefreshingGrids = true;
					ActivityRegressModel.Instance.GetTargetLevelRewardList(targetLevel, regressBpBuyLevelView.RewardList);
					UniTask val = regressBpBuyLevelView.RewardScrollView.RefreshByDataAsync(regressBpBuyLevelView.RewardList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshingGridsAsync_003Ed__24>(ref val2, ref this);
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
				if (regressBpBuyLevelView.RewardList.Count > 8)
				{
					regressBpBuyLevelView.RewardScrollView?.ScrollToLeft(0);
				}
				regressBpBuyLevelView.IsRefreshingGrids = false;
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

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private List<TItem>? RewardList;

	private NumberSelectComponent? NumberSelect;

	private int CurrentLevel;

	private int CostId;

	private int CostCount;

	private int TargetLevel;

	private bool IsRefreshingGrids;

	public RegressBpBuyLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickCancel)),
			(3, new Action(OnClickBuy))
		};
	}

	private void OnClickCancel()
	{
		CloseMe();
	}

	private void OnClickBuy()
	{
		ActivityRegressController.Instance.RequestBuyBattlePassLevel(NumberSelect.GetSelectNumber());
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		CurrentLevel = ActivityRegressModel.Instance.ActivityData.GetCurLevelProgressData().Level;
		Nullable regressDisposableReward = ActivityRegressConfig.Instance.GetRegressDisposableReward(ActivityRegressModel.Instance.ActivityData.Id);
		if (regressDisposableReward.HasValue)
		{
			RegressDisposableReward value = regressDisposableReward.Value;
			CostId = value.BuyLvConsumeItem;
			Nullable config = ItemConfig.Instance.GetConfig(CostId);
			value = regressDisposableReward.Value;
			CostCount = value.BuyLvConsumeNum;
			ItemInfo value2 = config.Value;
			SetTextureByPath(value2.IconSmall, GetTexture(8));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(9);
			value2 = config.Value;
			instance.SetLocalText(text, "CurrencyNotEnough", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null)));
			RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(0), CreateRewardItem);
			RewardList = new List<TItem>();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.BattlePassMainViewHide, (Action)OnMainViewHide);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.BattlePassMainViewHide, (Action)OnMainViewHide);
	}

	private void OnMainViewHide()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CommonPopViewBase commonPopViewBase = ChildPopView?.PopItem;
		if (commonPopViewBase != null)
		{
			commonPopViewBase.SetCurrencyItemList(new int[1] { CostId });
			CommonCurrencyItem commonCurrencyItem = commonPopViewBase.GetCurrencyComponent().GetCurrencyItemList()[0];
			commonCurrencyItem.SetBeforeButtonFunction(BeforeEnterPayShop);
			commonCurrencyItem.SetToPayShopFunction();
		}
		NumberSelect = new NumberSelectComponent(GetItem(5));
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = ActivityRegressModel.Instance.ActivityData.GetMaxLevel() - CurrentLevel,
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(data);
	}

	private void BeforeEnterPayShop()
	{
		CloseMe();
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew("Text_BattlePassLevelBuy2_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		Refresh(selectValue);
	}

	private void Refresh(int buyLevel)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		int num = CurrentLevel + buyLevel;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Text_BattlePassLevelBuy1_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		int num2 = buyLevel * CostCount;
		UUIText text = GetText(6);
		text.SetText(num2.ToString(), true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(CostId);
		bool flag = itemCountByConfigId < num2;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(itemCountByConfigId >= num2);
		GetItem(7).SetUIActive(itemCountByConfigId < num2);
		TargetLevel = num;
		if (!IsRefreshingGrids)
		{
			RefreshGrids();
		}
	}

	private void RefreshGrids()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (TargetLevel > 0)
		{
			int targetLevel = TargetLevel;
			TargetLevel = 0;
			UniTaskExtensions.ContinueWith(RefreshingGridsAsync(targetLevel), (Action)RefreshGrids);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshingGridsAsync_003Ed__24))]
	private UniTask RefreshingGridsAsync(int targetLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshingGridsAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetLevel = targetLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshingGridsAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDestroy()
	{
		TargetLevel = 0;
		RewardScrollView = null;
		RewardList = null;
		NumberSelect.Destroy();
		NumberSelect = null;
	}
}
