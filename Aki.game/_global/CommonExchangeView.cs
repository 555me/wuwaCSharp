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

public class CommonExchangeView : UiTickViewBase
{
	private class ECommonExchangeCom
	{
		public const int TitleText = 0;

		public const int SrcTexture = 1;

		public const int DestTexture = 2;

		public const int SrcNameText = 3;

		public const int DestNameText = 4;

		public const int ConsumeTexture = 5;

		public const int ConsumeCountText = 6;

		public const int CancelBtn = 7;

		public const int ConfirmBtn = 8;

		public const int CancelInteractionGroup = 9;

		public const int ConfirmInteractionGroup = 10;

		public const int SrcNameCountText = 11;

		public const int DestNameCountText = 12;

		public const int NumberSelect = 13;

		public const int NoEnoughItem = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonExchangeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonExchangeView commonExchangeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				commonExchangeView.CurrentExchangeViewData = commonExchangeView.OpenParam as CommonExchangeViewData;
				if (commonExchangeView.GetExChangeData().ShowPayGold)
				{
					commonExchangeView.CurrencyItem = new CommonCurrencyItem();
					UniTask val2 = commonExchangeView.CurrencyItem.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				goto end_IL_000e;
				IL_009a:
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

	private NumberSelectComponent? NumberSelect;

	private CommonCurrencyItem? CurrencyItem;

	private CommonExchangeViewData? CurrentExchangeViewData;

	private CommonExchangeData GetExChangeData()
	{
		return ((CommonExchangeViewData)OpenParam).ExchangeData;
	}

	private int GetExChangeItemId()
	{
		return GetExChangeData().GetDestItemId();
	}

	public CommonExchangeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (10, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(CancelBtn));
		num++;
		span2[num] = (8, new Action(ConfirmBtn));
		BtnBindInfo = list2;
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("ExChangeCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		Refresh(selectValue);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ChildPopView?.PopItem.OverrideBackBtnCallBack(CancelBtn);
		CommonExchangeData exChangeData = GetExChangeData();
		LguiUtil.Instance.SetLocalText(GetText(0), "ExChangeTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(exChangeData.GetDestName()));
		SetItemIcon(GetTexture(1), exChangeData.GetSrcItemId());
		SetItemIcon(GetTexture(2), exChangeData.GetDestItemId());
		SetItemIcon(GetTexture(5), exChangeData.GetSrcItemId());
		InitNumberSelect();
		if (CurrentExchangeViewData.StartSliderValue > 0)
		{
			NumberSelect?.ChangeValue(CurrentExchangeViewData.StartSliderValue, forceRefresh: false);
		}
		InitConfirmState();
	}

	protected override void OnBeforeShow()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (GetExChangeData().ShowPayGold)
		{
			CommonCurrencyItem? currencyItem = CurrencyItem;
			if (currencyItem != null)
			{
				UUIItem? originalItem = currencyItem.GetOriginalItem();
				if (originalItem != null)
				{
					originalItem.SetUIParent(ChildPopView?.PopItem?.GetCostParent(), false);
				}
			}
			int playerMoney = PlayerInfoModel.Instance.GetPlayerMoney(4);
			CurrencyItem.RefreshTemp(4, playerMoney.ToString());
			CurrencyItem.RefreshAddButtonActive();
			CurrencyItem.SetBeforeButtonFunction(BeforeEnterPayShop);
			CurrencyItem.SetToPayShopFunction();
		}
		ChildPopView?.PopItem.SetCurrencyItemList(CurrentExchangeViewData.ShowCurrencyList.ToArray());
	}

	private void BeforeEnterPayShop()
	{
		CloseMe();
	}

	private void InitNumberSelect()
	{
		NumberSelect = new NumberSelectComponent(GetItem(13));
		NumberSelect.SetLimitMaxValueForce(99999);
		int maxExchangeTime = CurrentExchangeViewData.MaxExchangeTime;
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = maxExchangeTime,
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(data);
		NumberSelect.SetMaxBtnShowState(state: true);
		NumberSelect.SetAddReduceButtonActive(state: true);
		NumberSelect.SetAddReduceButtonInteractive(maxExchangeTime > 1);
	}

	protected void SetMaxValue()
	{
		NumberSelect.SelectMax();
	}

	private void InitConfirmState()
	{
		int maxExchangeTime = CurrentExchangeViewData.MaxExchangeTime;
		GetInteractionGroup(10).SetInteractable(maxExchangeTime > 0);
	}

	private void Refresh(int exchangeTime)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		CommonExchangeData exChangeData = GetExChangeData();
		int exChangeItemId = GetExChangeItemId();
		int num = CurrentExchangeViewData.GetConsumeCount(exChangeItemId, exchangeTime);
		GetText(3).SetText(exChangeData.GetSrcName(), true);
		LguiUtil.Instance.SetLocalText(GetText(11), "ExChangeCountDescribe2", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		int num2 = CurrentExchangeViewData.GetGainCount(exChangeItemId, exchangeTime);
		GetText(4).SetText(exChangeData.GetDestName(), true);
		LguiUtil.Instance.SetLocalText(GetText(12), "ExChangeCountDescribe2", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
		UUIText text = GetText(6);
		int num3 = CurrentExchangeViewData.GetConsumeTotalCount(num, exchangeTime);
		text.SetText(num3.ToString(), true);
		int ownSrcItemNum = CurrentExchangeViewData.OwnSrcItemNum;
		bool flag = ownSrcItemNum < num3;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		GetItem(14).SetUIActive(ownSrcItemNum < num3);
	}

	private void ConfirmBtn()
	{
		CommonExchangeData exChangeData = GetExChangeData();
		if (exChangeData != null && exChangeData.ConfirmCallBack != null)
		{
			int selectNumber = NumberSelect.GetSelectNumber();
			exChangeData.ConfirmCallBack(exChangeData.GetDestItemId(), selectNumber);
		}
		if (!exChangeData.ConfirmNoClose)
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		CurrencyItem?.Destroy();
	}

	private void CancelBtn()
	{
		(GetExChangeData()?.CancelCallBack)?.Invoke();
		CloseMe();
	}
}
