using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CumulativeShopSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CumulativeShopSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CumulativeShopSubView cumulativeShopSubView = _003C_003E4__this;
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
						goto IL_0151;
					}
					UUIItem item = cumulativeShopSubView.GetItem(4);
					cumulativeShopSubView.BottomComponent = new ActivityFunctionalTypeA(cumulativeShopSubView.CumulativeShopData);
					val2 = cumulativeShopSubView.BottomComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				cumulativeShopSubView.BottomComponent.FunctionButton.SetFunction(cumulativeShopSubView.OnClickTaskBtn);
				cumulativeShopSubView.BottomComponent.FunctionButton.SetLocalTextNew("LeiXiao_GetScore");
				UUIItem item2 = cumulativeShopSubView.GetItem(0);
				cumulativeShopSubView.TitleComponent = new ActivityTitleTypeA();
				val2 = cumulativeShopSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0151;
				IL_0151:
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = cumulativeShopSubView.GetLoopScrollViewComponent(2);
				AActor owner = ((UActorComponent)cumulativeShopSubView.GetItem(3)).GetOwner();
				cumulativeShopSubView.LoopScrollView = new LoopScrollView<PayShopItem, IPayShopUnionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), cumulativeShopSubView.InitItem);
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

	private const int TIMEGAP = 1000;

	private CumulativeShopData? CumulativeShopData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityFunctionalTypeA? BottomComponent;

	private LoopScrollView<PayShopItem, IPayShopUnionData>? LoopScrollView;

	protected List<IPayShopUnionData> PayShopGoodsList = new List<IPayShopUnionData>();

	private TimerHandle? TimerHandle;

	private string RemainTimeText = "";

	private string TitleRemainTimeText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
	}

	protected override void OnSetData()
	{
		CumulativeShopData = ActivityBaseData as CumulativeShopData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.GoodsSoldOut, (Delegate)new Action<int>(OnGoodsSoldOut));
		EventSystem.Instance.Add(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Add(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GoodsSoldOut, (Delegate)new Action<int>(OnGoodsSoldOut));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.ShopVersionCodeChange, (Action)OnShopVersionCodeChange);
	}

	protected override void OnStart()
	{
		RemainTimeText = TextConfig.Instance.GetMultiTextByKey("LeiXiao_GetScore_prompt") ?? "";
		TitleRemainTimeText = TextConfig.Instance.GetMultiTextByKey("ActivityRemainingTime") ?? "";
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "keyActivity_105100001_Desc");
		TitleComponent.SetActivityBaseData(CumulativeShopData);
		TitleComponent.SetTitleByText(CumulativeShopData.GetTitle());
		TitleComponent.SetTimeTextVisible(bVisible: true);
		string timeTextByText = ActivityModel.Instance.GetRemainTimeText(CumulativeShopData.EndShowTime, TitleRemainTimeText) ?? "";
		TitleComponent.SetTimeTextByText(timeTextByText);
		RefreshLoopScroll();
		RefreshBottomShow();
	}

	protected override void OnRefreshView()
	{
		int num = CumulativeShopData?.CurrencyId ?? 0;
		EventSystem.Instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)new List<int> { num });
		RefreshRedDot();
		UUITexture texture = GetTexture(6);
		if (num > 0)
		{
			SetItemIcon(texture, num);
		}
		int num2 = CumulativeShopData?.TotalScore ?? 0;
		UUIText text = GetText(7);
		LguiUtil.Instance.SetLocalTextNew(text, "LeiXiao_AllScore", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
	}

	protected override void OnAfterShow()
	{
		AddTimer();
	}

	private void OnClickTaskBtn()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.CumulativeShopTaskView);
		});
	}

	private PayShopItem InitItem()
	{
		return new PayShopItem();
	}

	protected void RefreshLoopScroll()
	{
		int payShopId = CumulativeShopData?.ShopId ?? 0;
		PayShopGoodsList = new List<IPayShopUnionData>(PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)payShopId));
		LoopScrollView.ReloadProxyData(GetProxyData, PayShopGoodsList.Count, cacheData: false);
		LoopScrollView.GetUiAnimController().Play("", -1, false);
	}

	protected IPayShopUnionData GetProxyData(int gridIndex)
	{
		return PayShopGoodsList[gridIndex];
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (shopId == PayShopDefine.EPayShopTabType.CumulativeShop)
		{
			LoopScrollView.RefreshAllGridProxies();
		}
	}

	private void OnGoodsSoldOut(int goodsId)
	{
		RefreshLoopScroll();
	}

	private void OnShopVersionCodeChange()
	{
		ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			OnRefreshTimer();
			RefreshBottomShow();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeHide()
	{
		RemoveTimer();
	}

	private void OnRefreshTimer()
	{
		TitleComponent.SetTimeTextVisible(bVisible: true);
		string timeTextByText = ActivityModel.Instance.GetRemainTimeText(CumulativeShopData.EndShowTime, TitleRemainTimeText) ?? "";
		TitleComponent.SetTimeTextByText(timeTextByText);
		EventSystem.Instance.Emit(EEventName.DiscountShopTimerRefresh);
	}

	private void RefreshBottomShow()
	{
		long endOpenTime = CumulativeShopData.EndOpenTime;
		if ((double)endOpenTime <= TimeUtil.Instance.GetServerTime())
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "CumulativeShopOpenTimeEnd");
			BottomComponent.FunctionButton.SetEnableClick(state: false);
		}
		else
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(endOpenTime, RemainTimeText);
			GetText(9).SetText(remainTimeText, true);
		}
	}

	private void RefreshRedDot()
	{
		bool anyTaskRedDot = CumulativeShopData.GetAnyTaskRedDot();
		BottomComponent.SetFunctionRedDotVisible(anyTaskRedDot);
	}
}
