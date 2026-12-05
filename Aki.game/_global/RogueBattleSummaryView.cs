using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RogueBattleSummaryView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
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
	private struct _003CRefreshTabListAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSummaryView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSummaryView rogueBattleSummaryView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				Awaiter val3;
				if (num != 0)
				{
					List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueBattleSummary);
					_003CisTabChanged_003E5__2 = rogueBattleSummaryView.TabDataList.Count != viewTabList.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < rogueBattleSummaryView.TabDataList.Count; i++)
						{
							val = rogueBattleSummaryView.TabDataList[i];
							string tabName = val.TabName;
							val = viewTabList[i];
							if (tabName != val.TabName)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					rogueBattleSummaryView.TabDataList = new List<UiDynamicTab>(viewTabList);
					int count = rogueBattleSummaryView.TabDataList.Count;
					List<CommonTabItemData> array = rogueBattleSummaryView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val2 = rogueBattleSummaryView.TabComponent.RefreshTabItemAsync(array, _003CisTabChanged_003E5__2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__19>(ref val3, ref this);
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
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int j = 0; j < rogueBattleSummaryView.TabDataList.Count; j++)
					{
						val = rogueBattleSummaryView.TabDataList[j];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = rogueBattleSummaryView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = j;
							break;
						}
					}
					rogueBattleSummaryView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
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

	protected TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	private double? LastClickTime;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private EUiTabViewName? CurSelectTabView;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: false);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: false);
		InitTabComponent();
		InitExtendToggle();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RogueBattleModel.Instance.CurrentMapSummaryBond = 0;
	}

	protected override void OnBeforeShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshTabListAsync());
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryTeamToBondUpdate, (Action)OnJumpToBondTab);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryTeamToBondUpdate, (Action)OnJumpToBondTab);
	}

	protected override void OnHandleLoadScene()
	{
		if (TsUiSceneRoleActor == null)
		{
			TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		}
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
		if (CurSelectTabView == EUiTabViewName.RogueBattleSummaryTeamTabView)
		{
			EventSystem.Instance.Emit(EEventName.RogueResMapSummaryTeamShowAgain);
		}
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
		TsUiSceneRoleActor = null;
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), data, OnCloseClicked);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
	}

	protected void InitExtendToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		EToggleState val = (EToggleState)(RogueBattleModel.Instance.DescMode != EDescModel.DETAIL);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnExtendToggleStateChange);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__19))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		OnTeamTabShow(eUiTabViewName == EUiTabViewName.RogueBattleSummaryTeamTabView);
		OnTokenTabShow(eUiTabViewName == EUiTabViewName.RogueBattleSummaryTokenTabView);
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex);
		CurSelectTabView = eUiTabViewName;
		RefreshTabHelpId(eUiTabViewName);
		RefreshElementInfo(eUiTabViewName);
	}

	private void OnTeamTabShow(bool isVisible)
	{
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(isVisible);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!isVisible);
		}
	}

	private void OnTokenTabShow(bool isOpen)
	{
		if (!isOpen)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		bool flag = RogueBattleModel.Instance.GetTokenData().Count == 0;
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(6);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
	}

	private void OnExtendToggleStateChange(EToggleState newState)
	{
		RogueBattleModel.Instance.ChangeDescMode();
	}

	private void OnJumpToBondTab()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if ((EUiTabViewName)val.ChildViewName == EUiTabViewName.RogueBattleMapSummaryFettersTabView)
			{
				TabComponent.SelectToggleByIndex(i);
				break;
			}
		}
	}

	private void RefreshElementInfo(EUiTabViewName viewName)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void RefreshTabHelpId(EUiTabViewName viewName)
	{
		TabComponent.SetHelpButtonShowState(state: false);
	}
}
