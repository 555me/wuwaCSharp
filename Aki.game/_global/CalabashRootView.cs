using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CalabashRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ECompDefine
	{
		TabItem,
		TabViewMountItem,
		DetailToggle,
		DetailItem,
		BtnShared,
		DetailToggleTxt
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabComponent_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashRootView calabashRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CalabashTabItem> data = new CommonTabComponentData<CalabashTabItem>(calabashRootView.TabItemProxyCreate, calabashRootView.ToggleCallBack, calabashRootView.GetCommonData);
					calabashRootView.TabComponent = new TabComponentWithCaptionItem<CalabashTabItem>(calabashRootView.GetItem(0), data, calabashRootView.CloseClick);
					calabashRootView.TabComponent.SetHelpButtonCallBack(calabashRootView.OnHelpBtnClick);
					int length = calabashRootView.TabDataList.Length;
					UniTask val = calabashRootView.TabComponent.RefreshTabItemByLengthAsync(length);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabComponent_003Ed__23>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CalabashRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CalabashRootView calabashRootView = _003C_003E4__this;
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
						goto IL_012c;
					}
					calabashRootView.IsViewFirstShow = true;
					val2 = HandBookController.Instance.SendIllustratedInfoRequestAsync(new List<EHandBookTabType> { EHandBookTabType.Phantom });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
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
				CalabashModel.Instance.CheckSimpleStateSave();
				EToggleState val3 = (EToggleState)(!CalabashModel.Instance.GetIfSimpleState());
				UUIExtendToggle? extendToggle = calabashRootView.GetExtendToggle(2);
				if (extendToggle != null)
				{
					extendToggle.SetToggleState(val3, false, false, false);
				}
				calabashRootView.CalabashCollectParams = calabashRootView.OpenParam as ICalabashRootViewData;
				calabashRootView.InitTabDataList();
				val2 = calabashRootView.InitTabComponent();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
					return;
				}
				goto IL_012c;
				IL_012c:
				val.GetResult();
				calabashRootView.InitTabViewComponent();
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

	private const int CALABASH_LEVEL_UP_HELP_ID = 48;

	private const int CALABASH_COLLECT_HELP_ID = 47;

	private const int VISION_RECOVERY_HELP_ID = 70;

	private const int VISION_REFINE_HELP_ID = 512;

	private Dictionary<string, int> viewHelpId = new Dictionary<string, int>
	{
		{
			EUiTabViewName.CalabashLevelUpTabView.ToString(),
			48
		},
		{
			EUiTabViewName.CalabashCollectTabView.ToString(),
			47
		},
		{
			EUiTabViewName.VisionRecoveryTabView.ToString(),
			70
		},
		{
			EUiTabViewName.PhantomManageConfigNewView.ToString(),
			356
		},
		{
			EUiTabViewName.VisionRefineTabView.ToString(),
			512
		}
	};

	private UiDynamicTab[]? TabDataList;

	private TabComponentWithCaptionItem<CalabashTabItem>? TabComponent;

	private TabViewComponent<object>? TabViewComponent;

	private ICalabashRootViewData? CalabashCollectParams;

	private bool IsViewFirstShow;

	private int HelpId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action<EToggleState>(OnSimplyToggleChange)),
			(4, new Action(OnClickedShared))
		};
	}

	private void CloseClick()
	{
		if (!CheckTabViewCloseToRoot())
		{
			CloseMe();
		}
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(HelpId);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.JumpToCalabashCollect, (Delegate)new Action<int>(JumpToCalabashCollect));
		EventSystem.Instance.Add(EEventName.JumpToPhantomBattleFettersTabView, (Delegate)new Action<int>(JumpPhantomBattleFettersTabView));
		EventSystem.Instance.Add(EEventName.CalabashEnterInternalView, (Action)OnEnterInternalView);
		EventSystem.Instance.Add(EEventName.CalabashQuitInternalView, (Action)OnQuitInternalView);
		EventSystem.Instance.Add(EEventName.OnRefreshCalabashTabShowState, (Delegate)new Action<bool>(OnRefreshTabShowState));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.JumpToCalabashCollect, (Delegate)new Action<int>(JumpToCalabashCollect));
		EventSystem.Instance.Remove(EEventName.JumpToPhantomBattleFettersTabView, (Delegate)new Action<int>(JumpPhantomBattleFettersTabView));
		EventSystem.Instance.Remove(EEventName.CalabashEnterInternalView, (Action)OnEnterInternalView);
		EventSystem.Instance.Remove(EEventName.CalabashQuitInternalView, (Action)OnQuitInternalView);
		EventSystem.Instance.Remove(EEventName.OnRefreshCalabashTabShowState, (Delegate)new Action<bool>(OnRefreshTabShowState));
	}

	private void JumpToCalabashCollect(int monsterId)
	{
		int index = -1;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if (TabDataList[i].ChildViewName == EUiTabViewName.CalabashCollectTabView.ToString())
			{
				index = i;
				break;
			}
		}
		CalabashCollectViewData param = new CalabashCollectViewData
		{
			MonsterId = monsterId
		};
		if (CalabashCollectParams == null)
		{
			CalabashCollectParams = new CalabashRootViewData
			{
				TabViewName = EUiTabViewName.CalabashCollectTabView,
				Param = param
			};
		}
		else
		{
			CalabashCollectParams.TabViewName = EUiTabViewName.CalabashCollectTabView;
			CalabashCollectParams.Param = param;
		}
		TabComponent.SelectToggleByIndex(index);
	}

	private void JumpPhantomBattleFettersTabView(int id)
	{
		int index = -1;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if (TabDataList[i].ChildViewName == EUiTabViewName.PhantomBattleFettersTabView.ToString())
			{
				index = i;
				break;
			}
		}
		if (CalabashCollectParams == null)
		{
			CalabashCollectParams = new CalabashRootViewData
			{
				TabViewName = EUiTabViewName.PhantomBattleFettersTabView,
				Param = id
			};
		}
		else
		{
			CalabashCollectParams.TabViewName = EUiTabViewName.PhantomBattleFettersTabView;
			CalabashCollectParams.Param = id;
		}
		TabComponent.SelectToggleByIndex(index);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Emit(EEventName.OnVisionRefineSubNeedAck);
		EUiTabViewName? eUiTabViewName = CalabashCollectParams?.TabViewName;
		ICalabashCollectViewData calabashCollectViewData = CalabashCollectParams?.Param as ICalabashCollectViewData;
		EUiTabViewName? eUiTabViewName2 = eUiTabViewName;
		EUiTabViewName calabashCollectTabView = EUiTabViewName.CalabashCollectTabView;
		if (eUiTabViewName2.HasValue && eUiTabViewName2.GetValueOrDefault() == calabashCollectTabView && calabashCollectViewData != null && calabashCollectViewData.OnlyShow == true)
		{
			BlackScreenController.Instance.AddBlackScreen("None", "CalabashCollectOnlyShow");
		}
	}

	private void InitTabDataList()
	{
		TabDataList = CalabashModel.Instance.GetViewTabList();
	}

	[AsyncStateMachine(typeof(_003CInitTabComponent_003Ed__23))]
	private UniTask InitTabComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabComponent_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabComponent_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CalabashTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CalabashTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)val.ChildViewName;
		CalabashTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		EUiTabViewName value = eUiTabViewName;
		EUiTabViewName? eUiTabViewName2 = CalabashCollectParams?.TabViewName;
		object obj = ((!(value == eUiTabViewName2)) ? null : CalabashCollectParams?.Param);
		if (eUiTabViewName == EUiTabViewName.VisionRecoveryTabView)
		{
			obj = new VisionRecoveryTabViewParam
			{
				RecoveryMode = (obj as EVisionRecoveryMode?),
				OnQuitInternalView = OnQuitInternalView
			};
		}
		TabViewComponent.ToggleCallBackNew(val, eUiTabViewName, tabItemByIndex, obj);
		if (CalabashCollectParams != null)
		{
			CalabashCollectParams.Param = null;
		}
		viewHelpId.TryGetValue(eUiTabViewName.ToString(), out var value2);
		HelpId = ((value2 > 0) ? value2 : (-1));
		TabComponent.SetHelpButtonShowState(HelpId > 0);
		UpdateDetailItem(eUiTabViewName);
		ShowCostItemCaption(Array.Empty<int>());
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void InitTabViewComponent()
	{
		TabViewComponent = new TabViewComponent<object>(GetItem(1));
	}

	private void UpdateDetailItem(EUiTabViewName viewName)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		bool flag = viewName == EUiTabViewName.CalabashCollectTabView || viewName == EUiTabViewName.PhantomManageConfigNewView;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			return;
		}
		bool uIActive = viewName == EUiTabViewName.CalabashCollectTabView;
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(uIActive);
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(viewName == EUiTabViewName.PhantomManageConfigNewView);
			}
		}
	}

	private void InitSelectedIndex()
	{
		EUiTabViewName? eUiTabViewName = CalabashCollectParams?.TabViewName;
		int index = 0;
		if (!eUiTabViewName.HasValue)
		{
			int selectedIndex = TabComponent.GetSelectedIndex();
			index = ((selectedIndex != -1) ? selectedIndex : 0);
		}
		else
		{
			for (int i = 0; i < TabDataList.Length; i++)
			{
				if (TabDataList[i].ChildViewName == eUiTabViewName.ToString())
				{
					index = i;
					break;
				}
			}
		}
		TabComponent.SelectToggleByIndex(index);
	}

	private void BindRedDot()
	{
		BindRedDotByName(EUiTabViewName.CalabashLevelUpTabView, ERedDotName.CalabashTab, bIsBind: true);
		BindRedDotByName(EUiTabViewName.VisionRecoveryTabView, ERedDotName.VisionRecovery, bIsBind: true);
		BindRedDotByName(EUiTabViewName.VisionRefineTabView, ERedDotName.VisionRefine, bIsBind: true);
	}

	private void BindRedDotByName(EUiTabViewName viewName, ERedDotName redDotName, bool bIsBind)
	{
		int num = -1;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if (TabDataList[i].ChildViewName == viewName.ToString())
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			CalabashTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(num);
			if (bIsBind)
			{
				tabItemByIndex?.BindRedDot(redDotName, 0);
			}
			else
			{
				tabItemByIndex?.UnBindRedDot();
			}
		}
	}

	private void OnSimplyToggleChange(EToggleState toggleState)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		CalabashModel.Instance.SaveIfSimpleState((int)toggleState != 1);
	}

	private void OnClickedShared()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomManagerConfigSharePopItem);
	}

	protected override void OnBeforeShow()
	{
		if (IsViewFirstShow)
		{
			InitSelectedIndex();
		}
		else
		{
			TabViewComponent.SetCurrentTabViewState(bShow: true);
		}
		IsViewFirstShow = false;
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
		TabViewComponent.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnAfterHide()
	{
		if (TabViewComponent.GetTabViewByTabKey(EUiTabViewName.VisionRecoveryTabView) is VisionRecoveryTabView visionRecoveryTabView)
		{
			visionRecoveryTabView.RemoveAllVisionItemOutside();
		}
	}

	private void UnBindRedDot()
	{
		BindRedDotByName(EUiTabViewName.CalabashLevelUpTabView, ERedDotName.CalabashTab, bIsBind: false);
		BindRedDotByName(EUiTabViewName.VisionRecoveryTabView, ERedDotName.VisionRecovery, bIsBind: false);
		BindRedDotByName(EUiTabViewName.VisionRefineTabView, ERedDotName.VisionRefine, bIsBind: false);
	}

	protected override void OnBeforeDestroy()
	{
		TabComponent.Destroy();
		TabViewComponent.DestroyTabViewComponent();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Tab")
		{
			return TabViewComponent.GetCurrentTabView()?.GetGuideUiItemAndUiItemForShowEx(configParams[1..]);
		}
		int num = int.Parse(configParams[0]);
		int index = -1;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if (TabDataList[i].Id == num)
			{
				index = i;
				break;
			}
		}
		UUIItem val = TabComponent.GetTabItemByIndex(index)?.GetRootItem();
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}

	private bool CheckTabViewCloseToRoot()
	{
		if (TabViewComponent != null && TabViewComponent.GetCurrentTabViewName() == EUiTabViewName.VisionRefineTabView)
		{
			return (TabViewComponent.GetCurrentTabView() as VisionRefineTabView)?.OnClickCloseRoot() ?? false;
		}
		return false;
	}

	private void OnEnterInternalView()
	{
		TabComponent?.HideItem();
	}

	private void OnQuitInternalView()
	{
		TabComponent?.ShowItem();
	}

	private void OnRefreshTabShowState(bool isShow)
	{
		if (isShow)
		{
			UiViewSequence.PlaySequence("SwitchA");
		}
		else
		{
			UiViewSequence.PlaySequence("SwitchB");
		}
	}

	public bool GetIsVisionRecoveryTabViewOpen()
	{
		if (!(TabViewComponent.GetTabViewByTabKey(EUiTabViewName.VisionRecoveryTabView) is VisionRecoveryTabView visionRecoveryTabView))
		{
			return false;
		}
		return visionRecoveryTabView.GetRootItem().IsUIActiveSelf();
	}

	public void ShowCostItemCaption(int[] itemIdList)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		TabComponent?.SetCurrencyItemList(new List<int>(itemIdList));
	}
}
