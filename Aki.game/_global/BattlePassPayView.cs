using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassPayView : UiViewBase
{
	private enum EComponents
	{
		ExitBtn,
		PrimaryGrid,
		PrimaryPrice,
		PrimaryPayBtn,
		HighGrid,
		HighPrice,
		HighPayBtn,
		TxtCountDown,
		DetailBtn,
		PrimaryBuyItem,
		HighBuyItem,
		PrimaryDoneItem,
		HighDoneItem,
		PrimaryCloudGameDesc,
		HighCloudGameDesc,
		CloudGameTip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00de;
					}
					val2 = PayGiftController.Instance.SendPayGiftInfoRequestAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				if (PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					UniTask val3 = PayGiftController.Instance.QueryPayGiftInfoAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00de;
				}
				goto end_IL_0007;
				IL_00de:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003COpenThirdPartyMessageBox_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenMessageBox(PlayerInfoModel.Instance.GetThirdPartyUserId(), (ESdkMessageBoxMode)3, (ESdkMessageBoxType)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CQueryProductPriceAndRefresh_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassPayView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassPayView battlePassPayView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cc;
				}
				if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					List<string> list = new List<string>();
					int[] needRequestGoodId = battlePassPayView.GetNeedRequestGoodId();
					foreach (int id in needRequestGoodId)
					{
						PayPackageData payGiftDataById = PayGiftModel.Instance.GetPayGiftDataById(id);
						list.Add(payGiftDataById.ProductId.ToString());
					}
					val = PayItemController.Instance.QueryProductInfoAsync(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductPriceAndRefresh_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00cc;
				}
				goto end_IL_000e;
				IL_00cc:
				val.GetResult();
				battlePassPayView.RefreshButtonView();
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

	private GenericLayout<CommonItemSmallItemGrid, TItem>? PrimaryGridLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? HighGridLayout;

	private List<TItem>? PrimaryRewardList;

	private List<TItem>? HighRewardList;

	private long PassEndTime;

	private TimerHandle? TimerHandle;

	private const int PLAYSTATIONICONPOSITION = 0;

	public BattlePassPayView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIGridLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickPrimaryPayBtn));
		num++;
		span2[num] = (6, new Action(OnClickHighPayBtn));
		num++;
		span2[num] = (0, new Action(OnClickExitBtn));
		num++;
		span2[num] = (8, new Action(OnClickDetailBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnReceiveBattlePassPaid, (Action)OnClickExitBtn);
		EventSystem.Instance.Add<ESdkDialogResult>(EEventName.SdkPayEnd, SdkPayEnd);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnReceiveBattlePassPaid, (Action)OnClickExitBtn);
		EventSystem.Instance.Remove(EEventName.SdkPayEnd, (Delegate)new Action<ESdkDialogResult>(SdkPayEnd));
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName != EUiViewName.SdkPayProductInformationView)
		{
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.ShowPlayStationStoreIcon(0);
			}
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (viewName != EUiViewName.SdkPayProductInformationView)
		{
			PlatformSdkManagerNew.Instance.GetPlatformSdk().HidePlayStationStoreIcon();
		}
	}

	private void OnClickExitBtn()
	{
		CloseMe();
	}

	private void SdkPayEnd(ESdkDialogResult eSdkDialogResult)
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.ShowPlayStationStoreIcon(0);
		}
	}

	private void OnClickPrimaryPayBtn()
	{
		BattlePassController.Instance.PayPrimaryBattlePass();
	}

	private void OnClickHighPayBtn()
	{
		BattlePassController.Instance.PayHighBattlePass();
	}

	private void OnClickDetailBtn()
	{
		WeaponPreviewViewParam param = new WeaponPreviewViewParam
		{
			WeaponDataList = BattlePassModel.Instance.GetWeaponDataList().ToArray(),
			SelectedIndex = 0,
			WeaponObservers = (OpenParam as WeaponSkeletalObserverHandles)
		};
		UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
	}

	protected override void OnStart()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		PrimaryRewardList = new List<TItem>();
		HighRewardList = new List<TItem>();
		BattlePassConfig.Instance.GetBattlePassUnlockReward(EBattlePassUnlockType.Primary, PrimaryRewardList);
		BattlePassConfig.Instance.GetBattlePassUnlockReward(EBattlePassUnlockType.Upgrade, HighRewardList);
		PrimaryGridLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetGridLayout(1), CreateRewardItem);
		HighGridLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetGridLayout(4), CreateRewardItem);
		PrimaryGridLayout.RefreshByData(PrimaryRewardList);
		HighGridLayout.RefreshByData(HighRewardList);
		PassEndTime = BattlePassModel.Instance.GetBattlePassEndTime();
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)RefreshLeftTime, 1000f, 1f, (Stat)null, (string)null, true);
		RefreshLeftTime(0f);
		RefreshButtonView();
		CheckSdkProductInfoConfirmIfCanShow();
	}

	protected override void OnBeforeShow()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.ShowPlayStationStoreIcon(0);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(QueryProductPriceAndRefresh());
	}

	[AsyncStateMachine(typeof(_003CQueryProductPriceAndRefresh_003Ed__23))]
	private UniTask QueryProductPriceAndRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductPriceAndRefresh_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductPriceAndRefresh_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckSdkProductInfoConfirmIfCanShow()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedConfirmSdkProductInfo())
		{
			int[] needRequestGoodId = GetNeedRequestGoodId();
			foreach (int id in needRequestGoodId)
			{
				string productId = PayGiftModel.Instance.GetPayGiftDataById(id).ProductId;
				if (PayItemModel.Instance.GetProductInfoByGoodsId(productId) == null)
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CannotFindSdkProduct);
					confirmBoxDataNew.FunctionMap.Add(1, confirmCallback);
					confirmBoxDataNew.IsEscViewTriggerCallBack = false;
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
					UniTaskExtensions.Forget(OpenThirdPartyMessageBox());
					return false;
				}
			}
		}
		return true;
		static void confirmCallback()
		{
			UiManager.Instance.CloseView(EUiViewName.BattlePassPayView);
		}
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__25))]
	private UniTask OpenThirdPartyMessageBox()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int[] GetNeedRequestGoodId()
	{
		return new int[3]
		{
			BattlePassModel.Instance.GetPrimaryBattlePassGoodsId(),
			BattlePassModel.Instance.GetHighBattlePassGoodsId(),
			BattlePassModel.Instance.GetSupplyBattlePassGoodsId()
		};
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	protected override void OnBeforeHide()
	{
		PlatformSdkManagerNew.Instance.GetPlatformSdk().HidePlayStationStoreIcon();
	}

	protected override void OnBeforeDestroy()
	{
		PrimaryRewardList.Clear();
		PrimaryRewardList = null;
		HighRewardList.Clear();
		HighRewardList = null;
		PrimaryGridLayout = null;
		HighGridLayout = null;
		TimerHandle.Remove();
		TimerHandle = null;
		PlatformSdkManagerNew.Instance.GetPlatformSdk().HidePlayStationStoreIcon();
	}

	private void RefreshButtonView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		BattlePassPayStatus payType = BattlePassModel.Instance.PayType;
		GetItem(9).SetUIActive((int)payType == 0);
		GetItem(11).SetUIActive((int)payType > 0);
		GetItem(10).SetUIActive((int)payType != 2);
		GetItem(12).SetUIActive((int)payType == 2);
		if ((int)payType == 0)
		{
			string text = PayGiftModel.Instance.GetPayShopGoodsById(BattlePassModel.Instance.GetPrimaryBattlePassGoodsId())?.GetDirectPriceText();
			GetText(2).SetText(text ?? "", true);
			string text2 = PayGiftModel.Instance.GetPayShopGoodsById(BattlePassModel.Instance.GetHighBattlePassGoodsId())?.GetDirectPriceText();
			GetText(5).SetText(text2 ?? "", true);
		}
		else if ((int)payType == 1)
		{
			string text3 = PayGiftModel.Instance.GetPayShopGoodsById(BattlePassModel.Instance.GetSupplyBattlePassGoodsId())?.GetDirectPriceText();
			GetText(5).SetText(text3 ?? "", true);
		}
		RefreshCloudGameInfo();
	}

	private void RefreshCloudGameInfo()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		UUIText text = GetText(13);
		UUIText text2 = GetText(14);
		UUIItem item = GetItem(15);
		BattlePassPayStatus payType = BattlePassModel.Instance.PayType;
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(BattlePassModel.Instance.GetPrimaryBattlePassGoodsId());
		if (!payShopGoodsById.HasCloudGameInfo())
		{
			((UUIItem)text).SetUIActive(false);
			((UUIItem)text2).SetUIActive(false);
			item.SetUIActive(false);
			return;
		}
		int id = (((int)payType == 1) ? BattlePassModel.Instance.GetSupplyBattlePassGoodsId() : BattlePassModel.Instance.GetHighBattlePassGoodsId());
		PayShopGoods payShopGoodsById2 = PayGiftModel.Instance.GetPayShopGoodsById(id);
		((UUIItem)text).SetUIActive((int)payType != 2);
		((UUIItem)text2).SetUIActive(true);
		item.SetUIActive(true);
		text.SetText(payShopGoodsById.GetCloudGameDesc(), true);
		text2.SetText(payShopGoodsById2.GetCloudGameDesc(), true);
	}

	public void RefreshLeftTime(float _)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = (double)PassEndTime - serverTime;
		if (!(num < 0.0))
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(num);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "Text_GachaRemainingTime_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
		}
	}
}
