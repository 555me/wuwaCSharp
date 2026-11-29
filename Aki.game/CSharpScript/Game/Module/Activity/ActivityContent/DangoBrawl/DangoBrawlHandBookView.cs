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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		TabItemA,
		TabItemB,
		CaptionItem,
		ItemContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlHandBookView dangoBrawlHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlHandBookView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.DangoBrawlHandBookView);
					dangoBrawlHandBookView.CaptionItem = new PopupCaptionItem();
					dangoBrawlHandBookView.ItemTab = new DangoBrawlHandBookTabItem();
					dangoBrawlHandBookView.OccupationTab = new DangoBrawlHandBookTabItem();
					dangoBrawlHandBookView.TabViewComponent = new TabViewComponent<UiDynamicTab>(dangoBrawlHandBookView.GetItem(3));
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						dangoBrawlHandBookView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookView.GetItem(2)).GetOwner()),
						dangoBrawlHandBookView.ItemTab.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookView.GetItem(0)).GetOwner()),
						dangoBrawlHandBookView.OccupationTab.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlHandBookView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				dangoBrawlHandBookView.CaptionItem.SetHelpCallBack(dangoBrawlHandBookView.OnHelpBtnClick);
				dangoBrawlHandBookView.CaptionItem.SetCloseCallBack(dangoBrawlHandBookView.CloseClick);
				dangoBrawlHandBookView.ItemTab.RefreshTabIndex(0);
				dangoBrawlHandBookView.OccupationTab.RefreshTabIndex(1);
				dangoBrawlHandBookView.ItemTab.OnClickToggleBack = dangoBrawlHandBookView.ToggleCallBack;
				dangoBrawlHandBookView.OccupationTab.OnClickToggleBack = dangoBrawlHandBookView.ToggleCallBack;
				dangoBrawlHandBookView.RefreshTopTabRedDots();
				if (dangoBrawlHandBookView.GetOpenTab() == EDangoBrawlHandBookTab.Occupation)
				{
					dangoBrawlHandBookView.OccupationTab.SetToggleState((EToggleState)1, bFire: true);
				}
				else
				{
					dangoBrawlHandBookView.ItemTab.SetToggleState((EToggleState)1, bFire: true);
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

	private DangoBrawlHandBookTabItem? ItemTab;

	private DangoBrawlHandBookTabItem? OccupationTab;

	private PopupCaptionItem? CaptionItem;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private UUIExtendToggle? CurSelectToggle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	private void OnRedDotRefresh(int activityId)
	{
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		if (myActivityData != null && myActivityData.Id == activityId)
		{
			RefreshTopTabRedDots();
		}
	}

	private void RefreshTopTabRedDots()
	{
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		ItemTab?.SetRedDotVisible(myActivityData?.HasNewItemRedDot() ?? false);
		OccupationTab?.SetRedDotVisible(visible: false);
	}

	protected override void OnBeforeShow()
	{
		RefreshTopTabRedDots();
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
	}

	private void ToggleCallBack(int index, UUIExtendToggle toggle)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectToggle != null)
		{
			CurSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurSelectToggle = toggle;
		CurSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		TabViewComponent.ToggleCallBack(data, viewName, null, OpenParam as DangoBrawlHandBookViewOpenData);
	}

	private EDangoBrawlHandBookTab GetOpenTab()
	{
		object openParam = OpenParam;
		if (!(openParam is DangoBrawlHandBookViewOpenData { Tab: var tab }))
		{
			if (openParam is EDangoBrawlHandBookTab result)
			{
				return result;
			}
			return EDangoBrawlHandBookTab.Item;
		}
		return tab;
	}

	private void OnHelpBtnClick()
	{
		HelpController.Instance.OpenHelpById(682);
	}

	private void CloseClick()
	{
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (!(TabViewComponent?.GetCurrentTabView() is DangoBrawlOccupationTabView dangoBrawlOccupationTabView))
		{
			return null;
		}
		if (configParams.Length == 2 && configParams[0] == "CoreItem" && int.TryParse(configParams[1], out var result))
		{
			UUIItem weaponItemRootItem = dangoBrawlOccupationTabView.GetWeaponItemRootItem(result);
			if (weaponItemRootItem == null)
			{
				return null;
			}
			return new UUIItem[2] { weaponItemRootItem, weaponItemRootItem };
		}
		if (configParams.Length == 1 && configParams[0] == "CombineInfoBtn")
		{
			UUIItem itemTipsCombineInfoItem = dangoBrawlOccupationTabView.GetItemTipsCombineInfoItem();
			if (itemTipsCombineInfoItem == null)
			{
				return null;
			}
			return new UUIItem[2] { itemTipsCombineInfoItem, itemTipsCombineInfoItem };
		}
		return null;
	}
}
