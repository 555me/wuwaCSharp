using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapSummaryView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleMapSummaryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleMapSummaryView rogueBattleMapSummaryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rogueBattleMapSummaryView.RefreshTabListAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__11>(ref val2, ref this);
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
	private struct _003CRefreshTabListAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleMapSummaryView _003C_003E4__this;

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
			RogueBattleMapSummaryView rogueBattleMapSummaryView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				Awaiter val3;
				if (num != 0)
				{
					List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RogueBattleMapSummaryView);
					_003CisTabChanged_003E5__2 = rogueBattleMapSummaryView.TabDataList.Count != viewTabList.Count;
					if (!_003CisTabChanged_003E5__2)
					{
						for (int i = 0; i < rogueBattleMapSummaryView.TabDataList.Count; i++)
						{
							val = rogueBattleMapSummaryView.TabDataList[i];
							string tabName = val.TabName;
							val = viewTabList[i];
							if (tabName != val.TabName)
							{
								_003CisTabChanged_003E5__2 = true;
								break;
							}
						}
					}
					rogueBattleMapSummaryView.TabDataList = new List<UiDynamicTab>(viewTabList);
					int count = rogueBattleMapSummaryView.TabDataList.Count;
					List<CommonTabItemData> array = rogueBattleMapSummaryView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val2 = rogueBattleMapSummaryView.TabComponent.RefreshTabItemAsync(array, _003CisTabChanged_003E5__2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__17>(ref val3, ref this);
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
					for (int j = 0; j < rogueBattleMapSummaryView.TabDataList.Count; j++)
					{
						val = rogueBattleMapSummaryView.TabDataList[j];
						EUiTabViewName value = (EUiTabViewName)val.ChildViewName;
						EUiTabViewName? curSelectTabView = rogueBattleMapSummaryView.CurSelectTabView;
						if (value == curSelectTabView)
						{
							index = j;
							break;
						}
					}
					rogueBattleMapSummaryView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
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
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryTeamToBondUpdate, (Action)OnJumpToBondTab);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryTeamToBondUpdate, (Action)OnJumpToBondTab);
	}

	protected override void OnStart()
	{
		TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(visible: false);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: false);
		InitTabComponent();
		if (OpenParam != null)
		{
			IRogueBattleMapSummeryOpenInfo rogueBattleMapSummeryOpenInfo = (IRogueBattleMapSummeryOpenInfo)OpenParam;
			CurSelectTabView = rogueBattleMapSummeryOpenInfo.TabName;
			RogueBattleModel.Instance.CurrentMapSummaryBond = rogueBattleMapSummeryOpenInfo.FetterId.GetValueOrDefault();
			if (rogueBattleMapSummeryOpenInfo.FetterId.HasValue && rogueBattleMapSummeryOpenInfo.FetterId.Value > 0)
			{
				RogueBattleModel.Instance.IsMapSummaryBondJumping = true;
			}
		}
		else
		{
			RogueBattleModel.Instance.CurrentMapSummaryBond = 0;
		}
		InitExtendToggle();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
	}

	protected override void OnHandleLoadScene()
	{
		if (TsUiSceneRoleActor == null)
		{
			TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		}
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
		if (CurSelectTabView == EUiTabViewName.RogueBattleMapSummaryTeamTabView)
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
		TabComponent.SetHelpButtonShowState(state: false);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__17))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__17>(ref obj);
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
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)intConfig.Value)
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
		OnTeamTabShow(eUiTabViewName == EUiTabViewName.RogueBattleMapSummaryTeamTabView);
		OnTokenTabShow(eUiTabViewName == EUiTabViewName.RogueBattleSummaryTokenTabView);
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex);
		CurSelectTabView = eUiTabViewName;
	}

	private void OnTeamTabShow(bool isVisible)
	{
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelDataComponent>())?.SetVisible(isVisible);
		UUIItem? item = GetItem(4);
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
			UUIItem? item2 = GetItem(5);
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
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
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

	private void OnExtendToggleStateChange(EToggleState newState)
	{
		RogueBattleModel.Instance.ChangeDescMode();
	}

	protected void InitExtendToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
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
}
