using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssShopView : UiViewBase, IUiViewCameraBehavior
{
	private enum EComponent
	{
		BackBtn,
		CostLayer,
		ItemScroller,
		Item,
		HalfButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssShopView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssShopView dangoAbyssShopView = _003C_003E4__this;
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
						goto IL_0166;
					}
					dangoAbyssShopView.CurrencyItemListComponent = new CommonCurrencyItemListComponent(dangoAbyssShopView.GetItem(1));
					UUILoopScrollViewComponent loopScrollViewComponent = dangoAbyssShopView.GetLoopScrollViewComponent(2);
					UUIItem item = dangoAbyssShopView.GetItem(3);
					dangoAbyssShopView.ActivityShopScrollItem = new ActivityShopScrollItem<ActivityShopGridItem>(loopScrollViewComponent, item, dangoAbyssShopView.GetViewId(), () => new ActivityShopGridItem());
					ActivityShopScrollItem<ActivityShopGridItem>? activityShopScrollItem = dangoAbyssShopView.ActivityShopScrollItem;
					AActor owner = ((UActorComponent)loopScrollViewComponent).GetOwner();
					val2 = activityShopScrollItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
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
				int openShopId = DangoAbyssModel.Instance.GetOpenShopId();
				if (openShopId > 0)
				{
					List<int> payShopInfoMoney = PayShopModel.Instance.GetPayShopInfoMoney((PayShopDefine.EPayShopTabType)openShopId);
					val2 = dangoAbyssShopView.CurrencyItemListComponent.SetCurrencyItemList(payShopInfoMoney.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0166;
				}
				goto end_IL_000e;
				IL_0166:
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

	private const string DANGOSHOP = "DangoAbyssShop";

	private const int MODELINDEX = 99;

	private const int CHANGECD = 1800;

	private CommonCurrencyItemListComponent? CurrencyItemListComponent;

	private ActivityShopScrollItem<ActivityShopGridItem>? ActivityShopScrollItem;

	private int ClickCount;

	private bool IfPlayAni;

	private long LastTimeClickTime;

	private TimerHandle? CurrentDelayBackHandle;

	public DangoAbyssShopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickBack)),
			(4, new Action(OnClickDango))
		};
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	protected override void OnHandleLoadScene()
	{
		DangoAbyssController.Instance.InitAbyssDangoObserver(99);
	}

	protected override void OnHandleReleaseScene()
	{
		DangoAbyssController.Instance.DestroyAbyssDangoObserver(99);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, RefreshGoodsList);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseViewFinish);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, RefreshGoodsList);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseViewFinish);
	}

	private void OnCloseViewFinish(EUiViewName viewName, int _)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (viewName == EUiViewName.CommonRewardView)
		{
			CancelTimerHandle();
			ChangeDangoAni(DangoAbyssConfig.Instance.GetBadDangoBuyAni(), ifLoop: false);
			CurrentDelayBackHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num) =>
			{
				ChangeDangoAni(DangoAbyssConfig.Instance.GetBadDangoStandAni(), ifLoop: true);
			}), (float)DangoAbyssConfig.Instance.GetDangoShopBuyTime(), (Stat)null, (string)null, true, 1f);
		}
	}

	private void RefreshGoodsList(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		ClickCount = 0;
	}

	private void OnClickDango()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		long num = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		if (num - LastTimeClickTime < 1800)
		{
			return;
		}
		LastTimeClickTime = num;
		ClickCount++;
		if (ClickCount > 3)
		{
			if (!IfPlayAni)
			{
				IfPlayAni = true;
				ChangeDangoAni(DangoAbyssConfig.Instance.GetBadDangoBadDangoPinkOverAni(), ifLoop: true);
				CancelTimerHandle();
			}
		}
		else
		{
			ChangeDangoAni(DangoAbyssConfig.Instance.GetBadDangoBadDangoPinkAni(), ifLoop: false);
			CancelTimerHandle();
			CurrentDelayBackHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				ChangeDangoAni(DangoAbyssConfig.Instance.GetBadDangoStandAni(), ifLoop: true);
			}), (float)DangoAbyssConfig.Instance.GetDangoShopClickTime(), (Stat)null, (string)null, true, 1f);
		}
	}

	private void ChangeDangoAni(string path, bool ifLoop)
	{
		DangoAbyssController.Instance.RefreshAbyssDangoAnimation(99, path, ifLoop);
	}

	private void CancelTimerHandle()
	{
		if (TimerSystem.GameplayTimeInstance.Has(CurrentDelayBackHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(CurrentDelayBackHandle);
			CurrentDelayBackHandle = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)"DangoAbyssShop", viewId, operationType);
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)"DangoAbyssShop", nextViewName, closeViewId, operationType);
	}

	protected override void OnBeforeShow()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		DangoAbyssController.Instance.RefreshAbyssDangoModel(99, 999, "MonsterCase2", null);
		PushCameraHandleByOpenView((EUiViewName)"DangoAbyssShop", GetViewId(), EUiCameraHandleOperationType.Blend);
		int openShopId = DangoAbyssModel.Instance.GetOpenShopId();
		UniTaskExtensions.Forget(ActivityShopScrollItem.Refresh(openShopId));
	}

	protected override void OnBeforeHide()
	{
		CancelTimerHandle();
	}
}
