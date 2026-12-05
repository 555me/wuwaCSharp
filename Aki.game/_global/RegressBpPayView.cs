using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RegressBpPayView : UiViewBase
{
	private class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnClose = 1;

		public const int TxtTime = 2;

		public const int TxtTitle = 3;

		public const int TxtDesc = 4;

		public const int PanelGrid = 5;

		public const int ItemReward = 6;

		public const int TxtCost = 7;

		public const int TxtDiscount = 8;

		public const int BtnGold = 9;

		public const int PanelRedDot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RegressBpPayView _003C_003E4__this;

		private void MoveNext()
		{
			RegressBpPayView regressBpPayView = _003C_003E4__this;
			try
			{
				regressBpPayView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)regressBpPayView.GetGridLayout(5), regressBpPayView.CreateRewardItem);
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

	private TimerHandle? TimerHandle;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public RegressBpPayView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIGridLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnClose)),
			(9, new Action(OnClickBtnGold))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		StartTimer();
		RefreshTitle();
		RefreshRewardLayout();
		RefreshPayInfo();
		GetItem(10).SetUIActive(false);
	}

	protected override void OnBeforeHide()
	{
		ClearTimer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
		RewardLayout = null;
	}

	private void OnClickBtnClose()
	{
		CloseMe();
	}

	private void OnClickBtnGold()
	{
		int payGiftId = 46;
		PayGiftController.Instance.SdkPay(payGiftId);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void RefreshRewardLayout()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int? num = ActivityRegressModel.Instance.ActivityData?.Id;
		if (num.HasValue)
		{
			Nullable regressDisposableReward = ActivityRegressConfig.Instance.GetRegressDisposableReward(num.Value);
			if (regressDisposableReward.HasValue)
			{
				RewardConfig instance = RewardConfig.Instance;
				RegressDisposableReward value = regressDisposableReward.Value;
				List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.HighRewardPreviewId);
				RewardLayout?.RefreshByData(dropPackagePreviewItemList);
			}
		}
	}

	private void RefreshPayInfo()
	{
		UUIText text = GetText(7);
		UUIText text2 = GetText(8);
		if (text == null || text2 == null)
		{
			return;
		}
		PayPackageData payPackageData = PayGiftModel.Instance?.GetPayGiftDataById(46);
		if (payPackageData == null)
		{
			text.SetText("", true);
			((UUIItem)text2).SetUIActive(false);
			return;
		}
		PayShopGoods payShopGoods = payPackageData.GetPayShopGoods();
		bool flag = payShopGoods.IsDirect();
		IPriceData priceData = payShopGoods.GetPriceData();
		if (flag)
		{
			text.SetText(payShopGoods.GetDirectPriceText(), true);
		}
		else
		{
			text.SetText(priceData.NowPrice.ToString(), true);
		}
		int? originalPrice = priceData.OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)text2).SetUIActive(false);
			return;
		}
		((UUIItem)text2).SetUIActive(true);
		text2.SetText("<s>" + originalPrice.Value + "</s>", true);
	}

	private void StartTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		ClearTimer();
		TimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshTitle()
	{
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		var (flag, text, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(activityData);
		((UUIItem)GetText(2)).SetUIActive(flag);
		if (flag)
		{
			GetText(2).SetText(text, true);
		}
	}

	private void OnTimerRefresh(float gap)
	{
		RefreshTitle();
	}

	private void ClearTimer()
	{
		if (TimerSystem.Instance.Has(TimerHandle))
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
