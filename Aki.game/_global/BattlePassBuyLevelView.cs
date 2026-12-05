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

public class BattlePassBuyLevelView : UiViewBase
{
	private enum EComponents
	{
		ItemScrollView,
		TxtTitle,
		BtnCancel,
		BtnBuy,
		TxtDescribe,
		NumberControlItem,
		TxtCost,
		InsufficientTip,
		IconCost,
		TxtInsufficient
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshingGrids_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassBuyLevelView _003C_003E4__this;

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
			BattlePassBuyLevelView battlePassBuyLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					battlePassBuyLevelView.IsRefreshingGrids = true;
					BattlePassModel.Instance.GetTargetLevelRewardList(targetLevel, battlePassBuyLevelView.RewardList);
					UniTask val = battlePassBuyLevelView.RewardScrollView.RefreshByDataAsync(battlePassBuyLevelView.RewardList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshingGrids_003Ed__24>(ref val2, ref this);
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
				if (battlePassBuyLevelView.RewardList.Count > 8)
				{
					battlePassBuyLevelView.RewardScrollView?.ScrollToLeft(0);
				}
				battlePassBuyLevelView.IsRefreshingGrids = false;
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

	public BattlePassBuyLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickCancel));
		num++;
		span2[num] = (3, new Action(OnClickBuy));
		BtnBindInfo = list2;
	}

	private void OnClickCancel()
	{
		CloseMe();
	}

	private void OnClickBuy()
	{
		BattlePassController.Instance.RequestBuyBattlePassLevel(NumberSelect.GetSelectNumber());
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		CurrentLevel = BattlePassModel.Instance.BattlePassLevel;
		BattlePass value = BattlePassConfig.Instance.GetBattlePassData(BattlePassModel.Instance.BattlePassId).Value;
		CostId = value.ConsumeId;
		ItemInfo value2 = ItemConfig.Instance.GetConfig(CostId).Value;
		CostCount = value.ConsumeCount;
		SetTextureByPath(value2.IconSmall, GetTexture(8));
		LguiUtil.Instance.SetLocalText(GetText(9), "CurrencyNotEnough", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null)));
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(0), CreateRewardItem);
		RewardList = new List<TItem>();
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
			UniTaskExtensions.Forget(commonPopViewBase.SetCurrencyItemList(new int[1] { CostId }));
			CommonCurrencyItem commonCurrencyItem = commonPopViewBase.GetCurrencyComponent().GetCurrencyItemList()[0];
			commonCurrencyItem.SetBeforeButtonFunction(BeforeEnterPayShop);
			commonCurrencyItem.SetToPayShopFunction();
		}
		NumberSelect = new NumberSelectComponent(GetItem(5));
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = BattlePassModel.Instance.GetMaxLevel() - CurrentLevel,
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int targetLevel = TargetLevel;
		if (targetLevel > 0)
		{
			TargetLevel = 0;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RefreshingGrids(targetLevel), (Action)RefreshGrids));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshingGrids_003Ed__24))]
	private UniTask RefreshingGrids(int targetLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshingGrids_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetLevel = targetLevel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshingGrids_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDestroy()
	{
		TargetLevel = 0;
		RewardScrollView = null;
		RewardList.Clear();
		RewardList = null;
		NumberSelect.Destroy();
		NumberSelect = null;
	}
}
