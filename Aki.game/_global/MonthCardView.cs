using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MonthCardView : UiTabViewBase
{
	private enum EMonthlyCardComponents
	{
		TextReceived,
		TextRemaining,
		ButtonHelp,
		TextPrice,
		ButtonBuy,
		OnceRewardItem,
		DailyRewardItem,
		TextRepeatBuy,
		PanelBuyLimit,
		TextDesc,
		CloudGameDesc,
		CloudGameIcon,
		TotalTopUpTagRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBuildRewardItems_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonthCardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonthCardView monthCardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0112;
					}
					monthCardView.OnceRewardItem = new GetItemPanel();
					val2 = monthCardView.OnceRewardItem.CreateByActorAsync(((UActorComponent)monthCardView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBuildRewardItems_003Ed__9>(ref val, ref this);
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
				monthCardView.AddChild(monthCardView.OnceRewardItem);
				monthCardView.DailyRewardItem = new GetItemPanel();
				val2 = monthCardView.DailyRewardItem.CreateByActorAsync(((UActorComponent)monthCardView.GetItem(6)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBuildRewardItems_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0112;
				IL_0112:
				val.GetResult();
				monthCardView.AddChild(monthCardView.DailyRewardItem);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonthCardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonthCardView monthCardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0181;
					}
					string text = TotalTopUpController.Instance?.GetCurrentTagResourcesId() ?? "";
					UniTask val2 = UniTask.CompletedTask;
					if (text != "")
					{
						monthCardView.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
						val2 = monthCardView.TotalTopUpTagItem.CreateByResourceIdAsync(text, monthCardView.GetItem(12));
					}
					monthCardView.CheckSdkProductInfoConfirmIfCanShow();
					val3 = UniTask.WhenAll(new UniTask[4]
					{
						UniTask<bool>.op_Implicit(PayGiftController.Instance.SendPayGiftInfoRequestAsync()),
						MonthCardController.Instance.RequestMonthCardData(),
						monthCardView.BuildRewardItems(),
						val2
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				if (PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					val3 = PayGiftController.Instance.QueryPayGiftInfoAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0181;
				}
				goto end_IL_000e;
				IL_0181:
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
	private struct _003COpenThirdPartyMessageBox_003Ed__13 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenThirdPartyMessageBox_003Ed__13>(ref val, ref this);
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
	private struct _003CQueryProductPriceAndRefresh_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MonthCardView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MonthCardView monthCardView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (!PlatformSdkManagerNew.Instance.GetPlatformSdk().GetIfNeedQueryProductInfoForce())
				{
					PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(42);
					List<string> productIds = new List<string> { payShopGoodsById.GetGetPayGiftData().ProductId };
					val = PayItemController.Instance.QueryProductInfoAsync(productIds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CQueryProductPriceAndRefresh_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				monthCardView.RefreshPrice();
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

	private ButtonAndTextItem? BuyButtonItem;

	private GetItemPanel? OnceRewardItem;

	private GetItemPanel? DailyRewardItem;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	private bool CanBuyMonthCard;

	private const int MONTH_CARD_HELP_ID = 9;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickedHelpButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBuildRewardItems_003Ed__9))]
	private UniTask BuildRewardItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBuildRewardItems_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBuildRewardItems_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		CheckIfNeedShowPlayStationStoreIcon((ESdkDialogResult)0);
	}

	protected override void OnStart()
	{
		BuyButtonItem = new ButtonAndTextItem(GetItem(4));
		BuyButtonItem.BindCallback(OnClickedBuyButton);
		TItem? localOnceReward = MonthCardModel.Instance.LocalOnceReward;
		TItem? localDailyReward = MonthCardModel.Instance.LocalDailyReward;
		OnceRewardItem.Refresh(localOnceReward.Value.ItemData.ItemId, localOnceReward.Value.Count);
		DailyRewardItem.Refresh(localDailyReward.Value.ItemData.ItemId, localDailyReward.Value.Count);
		OnReceiveMonthCardData();
		RefreshPrice();
		RefreshCloudGameInfo();
		GetText(9).ShowTextNew("MonthCardDes_1");
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer()).PlayLevelSequenceByName("Loop");
		TotalTopUpTagItem?.RefreshByGoodsId(42);
	}

	private bool CheckSdkProductInfoConfirmIfCanShow()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSdkManagerNew.Instance.GetPlatformSdk().NeedConfirmSdkProductInfo())
		{
			string productId = PayGiftModel.Instance.GetPayShopGoodsById(42).GetGetPayGiftData().ProductId;
			if (PayItemModel.Instance.GetProductInfoByGoodsId(productId) != null)
			{
				return true;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CannotFindSdkProduct);
			confirmBoxDataNew.FunctionMap.Add(1, confirmCallback);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			UniTaskExtensions.Forget(OpenThirdPartyMessageBox());
			return false;
		}
		return true;
		static void confirmCallback()
		{
			UiManager.Instance.CloseView(EUiViewName.PayShopRootView);
		}
	}

	[AsyncStateMachine(typeof(_003COpenThirdPartyMessageBox_003Ed__13))]
	private UniTask OpenThirdPartyMessageBox()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COpenThirdPartyMessageBox_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenThirdPartyMessageBox_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshPrice()
	{
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(42);
		GetText(3).SetText(payShopGoodsById.GetDirectPriceText(), true);
	}

	private void RefreshCloudGameInfo()
	{
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(42);
		bool flag = payShopGoodsById.HasCloudGameInfo();
		UUIText text = GetText(10);
		UUITexture texture = GetTexture(11);
		((UUIItem)text).SetUIActive(flag);
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			text.SetText(payShopGoodsById.GetCloudGameDesc(), true);
			SetTextureShowUntilLoaded(payShopGoodsById.GetCloudGameIcon(), texture);
		}
	}

	protected override void OnBeforeHide()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.HidePlayStationStoreIcon();
		}
	}

	protected override void OnBeforeDestroy()
	{
		BuyButtonItem?.Destroy();
		BuyButtonItem = null;
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(9);
	}

	private void OnClickedBuyButton()
	{
		if (CanBuyMonthCard)
		{
			PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(42);
			PayGiftController.Instance.SdkPay(payShopGoodsById.GetGoodsData().Id);
		}
	}

	private void OnReceiveMonthCardData()
	{
		RefreshView();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ReceiveMonthCardDataEvent, (Action)OnReceiveMonthCardData);
		EventSystem.Instance.Add<ESdkDialogResult>(EEventName.SdkPayEnd, CheckIfNeedShowPlayStationStoreIcon);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ReceiveMonthCardDataEvent, (Action)OnReceiveMonthCardData);
		EventSystem.Instance.Remove(EEventName.SdkPayEnd, (Delegate)new _003C_003Ef__AnonymousDelegate2<ESdkDialogResult>(CheckIfNeedShowPlayStationStoreIcon));
	}

	private void CheckIfNeedShowPlayStationStoreIcon(ESdkDialogResult eSdkDialogResult = (ESdkDialogResult)0)
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.ShowPlayStationStoreIcon(0);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		(GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer()).PlayLevelSequenceByName("Start");
		MonthCardModel.Instance.RefreshNextShowPayButtonRedDotTime();
		UniTaskExtensions.Forget(QueryProductPriceAndRefresh());
	}

	[AsyncStateMachine(typeof(_003CQueryProductPriceAndRefresh_003Ed__25))]
	private UniTask QueryProductPriceAndRefresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryProductPriceAndRefresh_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryProductPriceAndRefresh_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRemainDays()
	{
		bool flag = MonthCardModel.Instance.GetRemainDays() >= 0;
		GetItem(0).SetUIActive(flag);
		((UUIItem)GetText(1)).SetUIActive(flag);
		if (flag)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(MonthCardModel.Instance.GetRemainDayText("f55e66"), true);
			}
		}
	}

	public void RefreshView()
	{
		RefreshRemainDays();
		RefreshBuyInfo();
	}

	private void RefreshBuyInfo()
	{
		bool flag = MonthCardModel.Instance.IsRemainDayInMaxLimit();
		UUIItem item = GetItem(8);
		UUIItem item2 = GetItem(7);
		if (flag)
		{
			CanBuyMonthCard = true;
			BuyButtonItem.RefreshEnable(isEnable: true);
			BuyButtonItem.SetActive(visibility: true);
			item2.SetUIActive(true);
			item.SetUIActive(false);
			TotalTopUpTagItem?.RefreshByGoodsId(42);
		}
		else
		{
			CanBuyMonthCard = false;
			BuyButtonItem.RefreshEnable(isEnable: false);
			BuyButtonItem.SetActive(visibility: false);
			item2.SetUIActive(false);
			item.SetUIActive(true);
			TotalTopUpTagItem?.SetUiActive(visibility: false);
		}
	}
}
