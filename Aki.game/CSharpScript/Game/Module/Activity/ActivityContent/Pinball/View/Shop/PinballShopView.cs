using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;

public class PinballShopView : UiViewBase
{
	private enum EShopComponent
	{
		UiItemCatapultStoryCaption,
		SvGoods,
		UiItemShopList
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballShopView pinballShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballShopView.ShopId = PinballModel.Instance.ActivityData?.ShopId ?? 0;
					PayShop payShopConfig = PayShopConfig.Instance.GetPayShopConfig(pinballShopView.ShopId);
					pinballShopView.PopupCaption = new PopupCaptionItem(pinballShopView.GetItem(0));
					pinballShopView.PopupCaption.SetCloseCallBack(pinballShopView.OnClickBack);
					pinballShopView.PopupCaption.SetHelpBtnActive(state: false);
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = pinballShopView.GetScrollViewWithScrollbar(1);
					UUIItem? item = pinballShopView.GetItem(2);
					AActor owner = ((UActorComponent)item).GetOwner();
					AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
					pinballShopView.ScrollView = new GenericScrollViewNew<PinballShopRowItem, List<PinballShopItemProxy>>(scrollViewWithScrollbar, () => new PinballShopRowItem(), gridActor);
					item.SetUIActive(false);
					pinballShopView.PopupCaption.SetCurrencyItemResourceId("UiItem_CostBtn");
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						UniTask<bool>.op_Implicit(ActivityController.Instance.RequestActivityData()),
						pinballShopView.PopupCaption.SetCurrencyItemList(payShopConfig.Money()),
						UniTask<PayShopUpdateResponse>.op_Implicit(PayShopController.Instance.SendRequestPayShopUpdateAsync((PayShopDefine.EPayShopTabType)pinballShopView.ShopId, isSwitch: false))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CRefreshShopAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballShopView pinballShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)pinballShopView.ShopId);
					List<PinballShopItemProxy> list = new List<PinballShopItemProxy>();
					List<PayShopGoods>.Enumerator enumerator = payShopTabData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayShopGoods current = enumerator.Current;
							PinballShopItemProxy pinballShopItemProxy = new PinballShopItemProxy();
							pinballShopItemProxy.UpdateFromPayShopGoods(current);
							list.Add(pinballShopItemProxy);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<List<PinballShopItemProxy>> list2 = new List<List<PinballShopItemProxy>>();
					for (int i = 0; i < list.Count; i += 5)
					{
						List<PinballShopItemProxy> list3 = new List<PinballShopItemProxy>();
						for (int j = i; j < Math.Min(i + 5, list.Count); j++)
						{
							list3.Add(list[j]);
						}
						list2.Add(list3);
					}
					UniTask val = pinballShopView.ScrollView.RefreshByDataAsync(list2, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshShopAsync_003Ed__19>(ref val2, ref this);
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

	public PopupCaptionItem PopupCaption;

	private GenericScrollViewNew<PinballShopRowItem, List<PinballShopItemProxy>> ScrollView;

	private const int MAX_ITEMS_PER_ROW = 5;

	public PinballShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		HideCharacter();
		RefreshShop();
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
		ShowCharacter();
		foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)ShopId, 1, isSort: false))
		{
			int goodsId = payShopTabDatum.GetGoodsId();
			if (goodsId > 0)
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, goodsId);
			}
		}
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PayShopTabItemChecked);
		int num = PinballModel.Instance.ActivityData?.Id ?? 0;
		if (num > 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, num);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, IReadOnlyList<ActivityBuyItem>, string>(EEventName.ActivityPayShopGoodsBuy, OnActivityPayShopGoodsBuy);
		EventSystem.Instance.Add<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActivityPayShopGoodsBuy, (Delegate)new Action<int, IReadOnlyList<ActivityBuyItem>, string>(OnActivityPayShopGoodsBuy));
		EventSystem.Instance.Remove<int, bool>(EEventName.RefreshPayShop, OnRefreshPayShop);
	}

	private void OnActivityPayShopGoodsBuy(int payShopId, IReadOnlyList<ActivityBuyItem> buyItems, string version)
	{
		RefreshShop();
	}

	private void OnRefreshPayShop(int payShopId, bool ifItemRefresh)
	{
		if (payShopId == ShopId)
		{
			RefreshShop();
		}
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("PinballShopView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("PinballShopView");
	}

	private void HideCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: false, collision: true, movable: true, "PinballShopView");
		}
	}

	private void ShowCharacter()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			CreatureController.Instance.SetActorVisible((Entity)(object)getCurrentEntity.Entity, visible: true, collision: true, movable: true, "PinballShopView");
		}
	}

	private void RefreshShop()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RefreshShop", RefreshShopAsync);
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CRefreshShopAsync_003Ed__19))]
	private UniTask RefreshShopAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShopAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShopAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBack()
	{
		CloseMe();
	}
}
