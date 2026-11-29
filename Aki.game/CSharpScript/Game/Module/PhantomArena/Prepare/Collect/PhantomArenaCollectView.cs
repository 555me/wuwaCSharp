using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class PhantomArenaCollectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int ItemCaption = 0;

		public const int TextNum = 1;

		public const int ItemContent = 2;

		public const int ItemTabPanel = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCollectView phantomArenaCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaCollectView.ActivityId = (int)phantomArenaCollectView.OpenParam;
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(phantomArenaCollectView.TabItemProxyCreate, phantomArenaCollectView.ToggleCallBack, phantomArenaCollectView.GetCommonData);
					phantomArenaCollectView.TabViewComponent = new TabViewComponent<UiDynamicTab>(phantomArenaCollectView.GetItem(2));
					phantomArenaCollectView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(phantomArenaCollectView.GetItem(0), data, phantomArenaCollectView.OnClickBtnBack);
					phantomArenaCollectView.TabComponent.SetHelpButtonShowState(state: true);
					phantomArenaCollectView.TabComponent.SetHelpButtonCallBack(phantomArenaCollectView.OnClickBtnHelp);
					phantomArenaCollectView.TabDataList = PhantomArenaModel.Instance.GetCollectTabDataList(phantomArenaCollectView.ViewInfo.Name);
					int count = phantomArenaCollectView.TabDataList.Count;
					List<CommonTabItemData> array = phantomArenaCollectView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = phantomArenaCollectView.TabComponent.RefreshTabItemAsync(array);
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

	protected int ActivityId;

	private int SelectIndex;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabComponentWithCaptionItem<CommonTabItem> TabComponent;

	private TabViewComponent<UiDynamicTab> TabViewComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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
		TabComponent.SelectToggleByIndex(SelectIndex);
		if (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId))
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnCardInfoUpdate));
	}

	private void RefreshCount(EUiTabViewName viewName)
	{
		int num = 0;
		int num2 = 0;
		string textStringId = "";
		if (viewName == EUiTabViewName.PhantomArenaCollectBadgeTabView)
		{
			num = PhantomArenaModel.Instance.GetBadgeUnlockCount(ActivityId);
			num2 = PhantomArenaModel.Instance.GetBadgeAllCount(ActivityId);
			textStringId = "PhantomBattle_1118";
		}
		else if (viewName == EUiTabViewName.PhantomArenaCollectCardTabView || viewName == EUiTabViewName.PhantomArenaCollectCardTabViewNew)
		{
			num = PhantomArenaModel.Instance.GetCardUnlockCount(ActivityId);
			num2 = PhantomArenaModel.Instance.GetCardAllCount(ActivityId);
			textStringId = "PhantomBattle_1119";
		}
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void OnClickBtnBack()
	{
		CloseMe();
	}

	private void OnClickBtnHelp()
	{
		int helpGroupId = (PhantomArenaModel.Instance.IsNewPhantomArenaActivity(ActivityId) ? 477 : 338);
		HelpController.Instance.OpenHelpById(helpGroupId);
	}

	private CommonTabItem TabItemProxyCreate(UUIItem uiItem, int? _)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		SelectIndex = index;
		TabViewComponent.ToggleCallBack(data, viewName, tabItemByIndex, ActivityId);
		RefreshCount(viewName);
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void OnCardInfoUpdate(int cardId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[SelectIndex];
		EUiTabViewName viewName = (EUiTabViewName)val.ChildViewName;
		RefreshCount(viewName);
	}

	private void BindRedDot()
	{
		BindRedDotByName(EUiTabViewName.PhantomArenaCollectBadgeTabView.ToString(), ERedDotName.RedDotPhantomArenaBadgeReward.ToEnumString(), bIsBind: true);
		BindRedDotByName(EUiTabViewName.PhantomArenaCollectCardTabView.ToString(), ERedDotName.RedDotPhantomArenaCardReward.ToEnumString(), bIsBind: true);
	}

	private void UnBindRedDot()
	{
		BindRedDotByName(EUiTabViewName.PhantomArenaCollectBadgeTabView.ToString(), ERedDotName.RedDotPhantomArenaBadgeReward.ToEnumString(), bIsBind: false);
		BindRedDotByName(EUiTabViewName.PhantomArenaCollectCardTabView.ToString(), ERedDotName.RedDotPhantomArenaCardReward.ToEnumString(), bIsBind: false);
	}

	private void BindRedDotByName(string viewName, string redDotName, bool bIsBind)
	{
		int num = TabDataList.FindIndex((UiDynamicTab config) => config.ChildViewName == viewName);
		if (num >= 0)
		{
			CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(num);
			if (bIsBind)
			{
				tabItemByIndex?.BindRedDot((ERedDotName)Enum.Parse(typeof(ERedDotName), redDotName), ActivityId);
			}
			else
			{
				tabItemByIndex?.UnBindRedDot();
			}
		}
	}
}
