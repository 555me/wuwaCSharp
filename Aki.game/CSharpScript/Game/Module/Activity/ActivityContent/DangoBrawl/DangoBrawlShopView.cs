using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopView : UiTickViewBase
{
	private enum EShopComponent
	{
		CaptionItem,
		LoopScrollView,
		LoopItem,
		TxtTime,
		Self
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshShopAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlShopView dangoBrawlShopView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)dangoBrawlShopView.ShopId);
					List<DangoBrawlShopItemProxy> list = new List<DangoBrawlShopItemProxy>();
					List<PayShopGoods>.Enumerator enumerator = payShopTabData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PayShopGoods current = enumerator.Current;
							DangoBrawlShopItemProxy dangoBrawlShopItemProxy = new DangoBrawlShopItemProxy();
							dangoBrawlShopItemProxy.ActivityId = dangoBrawlShopView.ActivityData.Id;
							dangoBrawlShopItemProxy.UpdateFromPayShopGoods(current);
							list.Add(dangoBrawlShopItemProxy);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = dangoBrawlShopView.LoopScrollView.RefreshByDataAsync(list, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshShopAsync_003Ed__18>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private LoopScrollView<DangoBrawlShopItem, DangoBrawlShopItemProxy>? LoopScrollView;

	private int ShopId = -1;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	public DangoBrawlShopView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityData.Id);
		if (activityConfigById.HasValue)
		{
			DangoBrawlActivity value = activityConfigById.Value;
			ShopId = value.ShopId;
		}
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LoopScrollView = new LoopScrollView<DangoBrawlShopItem, DangoBrawlShopItemProxy>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new DangoBrawlShopItem());
	}

	protected override void OnBeforeShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (ShopId > 0)
		{
			PayShop payShopConfig = PayShopConfig.Instance.GetPayShopConfig(ShopId);
			UniTaskExtensions.Forget(CaptionItem.SetCurrencyItemList(payShopConfig.Money()));
			CaptionItem.SetCurrencyItemVisible(bVisible: true);
			PayShopController.Instance.SendRequestPayShopUpdate((PayShopDefine.EPayShopTabType)ShopId, isSwitch: false);
		}
		ActivityData.MarkShopRead();
		RefreshRemainTime();
	}

	protected override void OnTick(float delta)
	{
		RefreshRemainTime();
	}

	private void RefreshRemainTime()
	{
		string text = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? "";
		string text2 = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, text) ?? "";
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	protected override void OnBeforeHide()
	{
		if (ShopId != -1)
		{
			PayShopModel.Instance.ReadShopItemCheckFlag((PayShopDefine.EPayShopTabType)ShopId);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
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

	private void RefreshShop()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (ShopId != -1)
		{
			UiAsyncTask task = new UiAsyncTask("RefreshShop", RefreshShopAsync);
			UniTaskExtensions.Forget(RunAsyncTask(task));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshShopAsync_003Ed__18))]
	private UniTask RefreshShopAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShopAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShopAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
