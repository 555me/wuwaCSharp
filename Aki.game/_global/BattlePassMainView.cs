using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		TabComponent,
		TabRootItem,
		Bg,
		TxtCountDown,
		EffectPanel1,
		EffectPanel2,
		EffectPanel3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleOnBattlePassSkipImpAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassMainView _003C_003E4__this;

		public int skipId;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassMainView battlePassMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					UniTask val2 = BlackScreenController.Instance.AddBlackScreenAsync("Start", "BattlePassSkip");
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleOnBattlePassSkipImpAsync_003Ed__19>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = battlePassMainView.CloseMeAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHandleOnBattlePassSkipImpAsync_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
				val.GetResult();
				SkipTaskManager.RunByConfigId(skipId);
				BlackScreenController.Instance.RemoveBlackScreen("Close", "BattlePassSkip");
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

		public BattlePassMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Expected Obj, but got Unknown
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassMainView battlePassMainView = _003C_003E4__this;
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
						goto IL_015c;
					}
					battlePassMainView.TabDataList = new List<UiDynamicTab>(DynamicTabConfig.Instance.GetViewTabList(EUiViewName.BattlePassMainView));
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(battlePassMainView.ProxyCreate, battlePassMainView.ToggleCallBack, battlePassMainView.GetCommonData);
					battlePassMainView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(battlePassMainView.GetItem(0), data, battlePassMainView.CloseClick);
					val2 = battlePassMainView.TabComponent.RefreshTabItemByLengthAsync(battlePassMainView.TabDataList.Count);
					val = val2.GetAwaiter();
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
				val2 = battlePassMainView.TabComponent.CreatePopupToggleTab(battlePassMainView.OnClickPopupToggle);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_015c;
				IL_015c:
				val.GetResult();
				battlePassMainView.TabComponent.SetPopupToggleName("PrefabTextItem_3652268202_Text");
				battlePassMainView.TabViewComponent = new TabViewComponent<UiDynamicTab>(battlePassMainView.GetItem(1));
				battlePassMainView.PassEndTime = BattlePassModel.Instance.GetBattlePassEndTime();
				battlePassMainView.TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)battlePassMainView.RefreshLeftTime, 1000f, 1f, (Stat)null, (string)null, true);
				battlePassMainView.RefreshLeftTime(0f);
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

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private long PassEndTime;

	private TimerHandle? TimerHandle;

	private WeaponSkeletalObserverHandles? WeaponObservers;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		TabComponent.SelectToggleByIndex(0, bIgnored: true);
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, WeaponObservers);
		RefreshTabToggleState();
		GetItem(2).SetUIActive(eUiTabViewName != EUiTabViewName.BattlePassWeaponView);
		GetItem(4).SetUIActive(eUiTabViewName != EUiTabViewName.BattlePassWeaponView);
		GetItem(5).SetUIActive(eUiTabViewName != EUiTabViewName.BattlePassWeaponView);
		GetItem(6).SetUIActive(eUiTabViewName != EUiTabViewName.BattlePassWeaponView);
		TabComponent?.SetPopupToggleVisible(eUiTabViewName == EUiTabViewName.BattlePassWeaponView);
		AdventureGuideModel.Instance.CurrentGuideTabName = eUiTabViewName;
	}

	private void RefreshTabToggleState()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!(TabViewComponent.GetCurrentTabViewName() != EUiTabViewName.BattlePassWeaponView))
		{
			BattlePassWeaponView obj = TabViewComponent.GetCurrentTabView() as BattlePassWeaponView;
			EToggleState captionToggleState = TabComponent.GetCaptionToggleState();
			obj.RefreshToggleState(captionToggleState);
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void CloseClick()
	{
		CloseMe();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBattlePassLevelUpEvent, (Action)OnBattlePassLevelUp);
		EventSystem.Instance.Add<int>(EEventName.OnBattlePassSkip, HandleOnBattlePassSkip);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBattlePassLevelUpEvent, (Action)OnBattlePassLevelUp);
		EventSystem.Instance.Remove(EEventName.OnBattlePassSkip, (Delegate)new Action<int>(HandleOnBattlePassSkip));
	}

	private void OnBattlePassLevelUp()
	{
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Pop);
		if (topView == null)
		{
			topView = UiModel.Instance.GetTopView(ELayerType.Normal);
		}
		if (topView.ViewInfo.Name == ViewInfo.Name)
		{
			BattlePassController.Instance.TryShowUpLevelView(firstBuy: false);
		}
	}

	private void HandleOnBattlePassSkip(int skipId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(HandleOnBattlePassSkipImpAsync(skipId));
	}

	[AsyncStateMachine(typeof(_003CHandleOnBattlePassSkipImpAsync_003Ed__19))]
	private UniTask HandleOnBattlePassSkipImpAsync(int skipId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleOnBattlePassSkipImpAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skipId = skipId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleOnBattlePassSkipImpAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickPopupToggle(EToggleState state)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		EUiTabViewName? currentTabViewName = TabViewComponent.GetCurrentTabViewName();
		EUiTabViewName battlePassWeaponView = EUiTabViewName.BattlePassWeaponView;
		if (currentTabViewName.HasValue && !(currentTabViewName.GetValueOrDefault() != battlePassWeaponView) && TabViewComponent.GetCurrentTabView() is BattlePassWeaponView battlePassWeaponView2)
		{
			battlePassWeaponView2.OnClickFullLevelToggle(state);
		}
	}

	public void BindTabViewRed(EUiTabViewName tabName, ERedDotName redName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		foreach (UiDynamicTab tabData in TabDataList)
		{
			UiDynamicTab current = tabData;
			num++;
			if ((EUiTabViewName)current.ChildViewName == tabName)
			{
				break;
			}
		}
		TabComponent.GetTabItemByIndex(num).BindRedDot(redName, 0);
	}

	private void UnBindTabViewRed(EUiTabViewName tab)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		foreach (UiDynamicTab tabData in TabDataList)
		{
			UiDynamicTab current = tabData;
			num++;
			if ((EUiTabViewName)current.ChildViewName == tab)
			{
				break;
			}
		}
		TabComponent.GetTabItemByIndex(num).UnBindRedDot();
	}

	protected override void OnBeforeShow()
	{
		TabViewComponent.SetCurrentTabViewState(bShow: true);
		BindTabViewRed(EUiTabViewName.BattlePassRewardView, ERedDotName.BattlePassReward);
		BindTabViewRed(EUiTabViewName.BattlePassTaskView, ERedDotName.BattlePassTask);
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Emit(EEventName.BattlePassMainViewHide);
		TabViewComponent.SetCurrentTabViewState(bShow: false);
		UnBindTabViewRed(EUiTabViewName.BattlePassRewardView);
		UnBindTabViewRed(EUiTabViewName.BattlePassTaskView);
	}

	public void RefreshLeftTime(float _)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = (double)PassEndTime - serverTime;
		if (num < 0.0)
		{
			if (!WaitToDestroy)
			{
				BattlePassController.Instance.ShowTimePassConfirm();
			}
		}
		else
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(num);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_GachaRemainingTime_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
		}
	}

	protected override void OnBeforeDestroy()
	{
		TimerHandle? timerHandle = TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		TimerHandle = null;
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
		TabDataList = new List<UiDynamicTab>();
		UiSceneManager.Instance.DestroyWeaponObserver(WeaponObservers.WeaponObserver);
		UiSceneManager.Instance.DestroyWeaponScabbardObserver(WeaponObservers.WeaponScabbardObserver);
		WeaponObservers = null;
	}

	protected override void OnBeforeCreate()
	{
		SkeletalObserverHandle skeletalObserverHandle = UiSceneManager.Instance.InitWeaponObserver(needMeshStreaming: true);
		(skeletalObserverHandle.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingActive(state: false);
		SkeletalObserverHandle weaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
		WeaponObservers = new WeaponSkeletalObserverHandles(skeletalObserverHandle, weaponScabbardObserver);
	}
}
