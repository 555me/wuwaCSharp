using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.VehicleSystem;
using Aki.Game.Module.VehicleSystem.View.Item;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item.Views;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleRootView : UiViewBase
{
	private static class EMotorRootComponent
	{
		public const int TabRootItem = 0;

		public const int TabComponent = 1;

		public const int BtnVehicleChange2 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabListAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleRootView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleRootView motorcycleRootView = _003C_003E4__this;
			try
			{
				List<CommonTabItemData> list = default;
				UiDynamicTab val;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: true);
					List<UiDynamicTab> motorTabList = MotorcycleDevelopModel.Instance.GetMotorTabList();
					_003CisTabChanged_003E5__2 = motorcycleRootView.TabDataList.Count != motorTabList.Count;
					motorcycleRootView.TabDataList = motorTabList;
					int count = motorcycleRootView.TabDataList.Count;
					list = motorcycleRootView.TabComponent.CreateTabItemDataByLength(count);
					for (int i = 0; i < count; i++)
					{
						val = motorcycleRootView.TabDataList[i];
						EUiTabViewName tabViewName = (EUiTabViewName)val.ChildViewName;
						list[i].RedDotName = motorcycleRootView.GetRedDotName(tabViewName);
					}
				}
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = motorcycleRootView.TabComponent.RefreshTabItemAsync(list, _003CisTabChanged_003E5__2);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__23>(ref val3, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: false);
					}
				}
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int j = 0; j < motorcycleRootView.TabDataList.Count; j++)
					{
						val = motorcycleRootView.TabDataList[j];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = motorcycleRootView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = j;
							break;
						}
					}
					motorcycleRootView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				}
				else
				{
					motorcycleRootView.TabViewComponent?.SetCurrentTabViewState(bShow: true);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	protected TabComponentWithCaptionItem<MotorcycleTabItem>? TabComponent;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected VehicleSwitchButtonItem SwitchButton;

	private EUiTabViewName? CurSelectTabView;

	private double? LastClickTime;

	protected UUIItem BtnVehicleChange2 => GetItem(2);

	public MotorcycleRootView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SwitchButton = new VehicleSwitchButtonItem(EFunctionType.MotorDevelop);
		return UniTask.WhenAll(new UniTask[1] { SwitchButton.CreateThenShowByActorAsync(((UActorComponent)BtnVehicleChange2).GetOwner()) });
	}

	protected override void OnStart()
	{
		if (OpenParam is MotorDevelopRootData motorDevelopRootData)
		{
			CurSelectTabView = motorDevelopRootData.OpenTabView;
			if (motorDevelopRootData.TreeType.HasValue)
			{
				MotorcycleDevelopModel.Instance.UpdateSelectedTreeType(motorDevelopRootData.TreeType.Value);
			}
		}
		InitTabComponent();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			MotorcycleUiModelUtil.Instance.LoadEquippedMotor(VehicleSkeletalHandle);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshTabListAsync();
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
	}

	protected override void OnBeforeHide()
	{
		if (GetLastChild() is ItemTipsView itemTipsView)
		{
			itemTipsView.CloseMe();
		}
	}

	protected override void OnAfterHide()
	{
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnBeforeDestroy()
	{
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
		if (SwitchButton != null)
		{
			SwitchButton.Destroy();
			SwitchButton = null;
		}
		MotorcycleDevelopModel.Instance.UpdateSelectedTreeType(0);
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<MotorDevelopRootData>(EEventName.MotorDevelopRootUpdate, OnRootUpdate);
		EventSystem.Instance.Add<EUiTabViewName>(EEventName.SelectMotorDevelopTab, OnSelectDevelopTab);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDevelopRootUpdate, (Delegate)new Action<MotorDevelopRootData>(OnRootUpdate));
		EventSystem.Instance.Remove(EEventName.SelectMotorDevelopTab, (Delegate)new Action<EUiTabViewName>(OnSelectDevelopTab));
	}

	public override string GetBlackScreenStyleOnOpen()
	{
		if (!VehicleSystemController.Instance.IsSwitchingVehicleFunction())
		{
			return base.GetBlackScreenStyleOnOpen();
		}
		return "VehicleSwitch";
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<MotorcycleTabItem> data = new CommonTabComponentData<MotorcycleTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<MotorcycleTabItem>(GetItem(1), data, CloseClick);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(0));
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__23))]
	protected UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)intConfig.Value)
		{
			return true;
		}
		return false;
	}

	private MotorcycleTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new MotorcycleTabItem
		{
			OnRegisterViewCallback = (UiTabViewBase view) =>
			{
				if (view is MotorcycleTechTreeTabView motorcycleTechTreeTabView)
				{
					motorcycleTechTreeTabView.GetModelHandle = () => (!IsShowOrShowing) ? null : VehicleSkeletalHandle;
				}
			}
		};
	}

	private void ToggleCallBack(int index)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		MotorcycleTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, viewName, tabItemByIndex);
		CurSelectTabView = viewName;
		if (viewName != EUiTabViewName.MotorcycleTechTreeTabView)
		{
			TabComponent.SetCurrencyItemList(new List<int>());
		}
		TabComponent.SetHelpButtonCallBack(() =>
		{
			if (viewName == EUiTabViewName.MotorcycleDiyMainView)
			{
				HelpController.Instance.OpenHelpById(424);
			}
			else
			{
				HelpController.Instance.OpenHelpById(466);
			}
		});
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected ERedDotName? GetRedDotName(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.MotorcycleLevelInfoTabView)
		{
			return ERedDotName.MotorcycleLevelTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleTechTreeTabView)
		{
			return ERedDotName.MotorcycleTechTreeTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleTaskTabView)
		{
			return ERedDotName.MotorcycleTaskTab;
		}
		if (tabViewName == EUiTabViewName.MotorcycleDiyMainView)
		{
			return ERedDotName.MotorcycleDiyTab;
		}
		return null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Tab")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = TabComponent?.GetTabItemByIndex(index)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void OnRootUpdate(MotorDevelopRootData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (data.Currency != null)
		{
			List<int> currencyItemList = new List<int>(data.Currency);
			TabComponent.SetCurrencyItemList(currencyItemList);
		}
		if (!data.IsObserving.HasValue)
		{
			return;
		}
		bool state = data.IsObserving.Value;
		if (!state)
		{
			TabComponent.SetUiActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				TabComponent.SetUiActive(!state);
			}, blockClick: true);
		}
	}

	private void OnSelectDevelopTab(EUiTabViewName tabViewName)
	{
		int index = TabDataList.FindIndex((UiDynamicTab tabData) => (EUiTabViewName)tabData.ChildViewName == tabViewName);
		TabComponent.SelectToggleByIndex(index);
	}

	protected void CloseClick()
	{
		CloseMe();
	}
}
