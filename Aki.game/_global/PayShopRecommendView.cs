using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopRecommendView : UiTabViewBase, IUiTabViewRefresh
{
	public enum EPayShopRecommendViewDefine
	{
		GroupScroller,
		TabItem,
		TabPanel,
		PanelContent
	}

	private class RecommendData
	{
		public EUiTabViewName? TabViewName;

		public object? Param;

		public string TabName = string.Empty;

		public int Id;

		public int Sort;

		public string TabImage = "";

		public bool HasBought;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateTabs_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopRecommendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopRecommendView payShopRecommendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int count = payShopRecommendView.TabRecommendData.Count;
					UniTask val = payShopRecommendView.TabGroup.RefreshTabItemByLengthAsync(count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateTabs_003Ed__19>(ref val2, ref this);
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
				Dictionary<int, PayShopRecommendSwitchItem>.Enumerator enumerator = payShopRecommendView.TabGroup.GetTabItemMap().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, PayShopRecommendSwitchItem> current = enumerator.Current;
						int key = current.Key;
						PayShopRecommendSwitchItem value = current.Value;
						value.BindRedDot(ERedDotName.PayShopTab, payShopRecommendView.TabRecommendData[key].Id);
						value.UpdateTitle(payShopRecommendView.TabRecommendData[key].TabName);
						string resourcePath = UiResourceConfig.Instance.GetResourcePath(payShopRecommendView.TabRecommendData[key].TabImage);
						value.UpdateTabImage(resourcePath);
						UUIItem? rootItem = value.GetRootItem();
						rootItem.SetUIActive(false);
						rootItem.SetUIActive(true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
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

	protected TabComponent<PayShopRecommendSwitchItem>? TabGroup;

	protected TabViewComponent<int>? TabViewComponent;

	protected int CurrentSelectTabId;

	private double LastUpdateTime;

	private readonly List<RecommendData> TabRecommendData = new List<RecommendData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(0, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		TabGroup = new TabComponent<PayShopRecommendSwitchItem>(((ULGUIBehaviour)GetHorizontalLayout(0)).GetRootComponent(), TabItemProxyCreate, ToggleCallBack, GetItem(1));
		TabViewComponent = new TabViewComponent<int>(GetItem(3), EKeyMode.Index);
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 界面Start", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime - LastUpdateTime >= 1.0)
		{
			LastUpdateTime = serverTime;
			EventSystem.Instance.Emit(EEventName.DiscountShopTimerRefresh);
		}
	}

	private PayShopRecommendSwitchItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new PayShopRecommendSwitchItem();
	}

	private void ToggleCallBack(int gridIndex)
	{
		RecommendData recommendData = TabRecommendData[gridIndex];
		EUiTabViewName value = recommendData.TabViewName.Value;
		PayShopRecommendSwitchItem tabItemByIndex = TabGroup.GetTabItemByIndex(gridIndex);
		int id = recommendData.Id;
		TabViewComponent.ToggleCallBack(gridIndex, value, tabItemByIndex, id, recommendData.Id);
		OnClickPayShopTabLogEvent onClickPayShopTabLogEvent = new OnClickPayShopTabLogEvent();
		onClickPayShopTabLogEvent.i_shop_id = 1;
		onClickPayShopTabLogEvent.i_tab_id = recommendData.Id;
		LogReportController.Instance.LogReport(onClickPayShopTabLogEvent);
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		RefreshTab();
	}

	protected override void OnShowUiTabViewFromView()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: true);
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		TabViewComponent.SetCurrentTabViewState(bShow: false);
	}

	private void RefreshTab()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		InitRecommendData();
		int openTab = 0;
		if (ExtraParams != null)
		{
			int num = (int)ExtraParams;
			for (int i = 0; i < TabRecommendData.Count; i++)
			{
				if (TabRecommendData[i].Id == num)
				{
					openTab = i;
					break;
				}
			}
		}
		TabGroup.ResetLastSelectTab();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UpdateTabs(), (Action)(() =>
		{
			TabGroup.SelectToggleByIndex(openTab, bIgnored: true);
			TabViewComponent.SetCurrentTabViewState(bShow: true);
		})));
	}

	private void InitRecommendData()
	{
		TabRecommendData.Clear();
		List<PayShopRecommendData> needShowRecommendData = PayShopModel.Instance.GetNeedShowRecommendData();
		int count = needShowRecommendData.Count;
		for (int i = 0; i < count; i++)
		{
			PayShopRecommendData payShopRecommendData = needShowRecommendData[i];
			RecommendData recommendData = new RecommendData();
			if (payShopRecommendData.RecommendType == 1)
			{
				recommendData.TabViewName = PayShopDefine.RecommendTabView[PayShopDefine.ERecommendTabType.MonthCard];
			}
			else if (payShopRecommendData.RecommendType == 2)
			{
				recommendData.TabViewName = PayShopDefine.RecommendTabView[PayShopDefine.ERecommendTabType.RoleSkinRecommendView];
			}
			else if (payShopRecommendData.RecommendType == 3)
			{
				if (!WeekCardModel.Instance.GetViewModel(EWeekCardKind.Normal).IsKindOpen())
				{
					continue;
				}
				recommendData.TabViewName = PayShopDefine.RecommendTabView[PayShopDefine.ERecommendTabType.WeekCard];
			}
			else if (payShopRecommendData.RecommendType == 4)
			{
				recommendData.TabViewName = PayShopDefine.RecommendTabView[PayShopDefine.ERecommendTabType.MotorSkin];
			}
			else if (payShopRecommendData.RecommendType == 5)
			{
				recommendData.TabViewName = PayShopDefine.RecommendTabView[PayShopDefine.ERecommendTabType.MechaSkin];
			}
			recommendData.TabName = payShopRecommendData.TabName;
			recommendData.TabImage = payShopRecommendData.TabImage;
			recommendData.Param = payShopRecommendData.RecommendId;
			recommendData.Id = payShopRecommendData.Id;
			recommendData.Sort = payShopRecommendData.Sort;
			int boughtParam = ((payShopRecommendData.RecommendType == 4 || payShopRecommendData.RecommendType == 2 || payShopRecommendData.RecommendType == 5) ? payShopRecommendData.RecommendId : (-1));
			recommendData.HasBought = PayShopModel.Instance.CheckRecommendHasBought(payShopRecommendData.RecommendType, boughtParam);
			TabRecommendData.Add(recommendData);
		}
		TabRecommendData.Sort(CompareSortListItems);
	}

	private int CompareSortListItems(RecommendData a, RecommendData b)
	{
		if (a.HasBought != b.HasBought)
		{
			if (!a.HasBought)
			{
				return -1;
			}
			return 1;
		}
		return a.Sort.CompareTo(b.Sort);
	}

	protected override void OnAfterShow()
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:TabView 界面AfterShow", new ReadOnlySpan<(string, object)>(("ViewName", (object)GetViewName())));
	}

	[AsyncStateMachine(typeof(_003CUpdateTabs_003Ed__19))]
	private UniTask UpdateTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateTabs_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateTabs_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TabGroup.Destroy();
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
	}

	public void RefreshView(object? @params)
	{
		RefreshTab();
	}
}
