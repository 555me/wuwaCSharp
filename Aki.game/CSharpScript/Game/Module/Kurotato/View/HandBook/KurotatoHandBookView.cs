using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.HandBook;

public class KurotatoHandBookView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		ItemCaption,
		ItemContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookView kurotatoHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(kurotatoHandBookView.TabItemProxyCreate, kurotatoHandBookView.ToggleCallBack, kurotatoHandBookView.GetCommonData);
					kurotatoHandBookView.TabViewComponent = new TabViewComponent<UiDynamicTab>(kurotatoHandBookView.GetItem(1));
					kurotatoHandBookView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(kurotatoHandBookView.GetItem(0), data, kurotatoHandBookView.OnClickBtnBack);
					kurotatoHandBookView.TabComponent.SetHelpButtonShowState(state: true);
					kurotatoHandBookView.TabComponent.SetHelpButtonCallBack(kurotatoHandBookView.OnClickBtnHelp);
					kurotatoHandBookView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.KurotatoHandBookView);
					int count = kurotatoHandBookView.TabDataList.Count;
					List<CommonTabItemData> array = kurotatoHandBookView.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = kurotatoHandBookView.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (OpenParam is KurotatoLevelSelectViewData { RoleId: var roleId } && roleId > 0)
		{
			TabComponent.SelectToggleByIndex(1);
		}
		else
		{
			TabComponent.SelectToggleByIndex(0);
		}
		BindRedDot();
	}

	protected override void OnBeforeHide()
	{
		ReadCurrentTabRedDot();
		UnBindRedDot();
	}

	private void OnClickBtnBack()
	{
		CloseMe();
	}

	private void OnClickBtnHelp()
	{
		HelpController.Instance.OpenHelpById(575);
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new KurotatoTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		KurotatoHandBookTabViewData extraParams = new KurotatoHandBookTabViewData
		{
			OnCloseView = OnClickBtnBack,
			LevelSelectViewData = (OpenParam as KurotatoLevelSelectViewData)
		};
		TabViewComponent.ToggleCallBack(data, viewName, tabItemByIndex, extraParams);
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void BindRedDot()
	{
		BindRedDotByName(EUiTabViewName.KurotatoHandBookRoleTabView, ERedDotName.RedDotKurotatoRole, bIsBind: true);
		BindRedDotByName(EUiTabViewName.KurotatoHandBookWeaponTabView, ERedDotName.RedDotKurotatoWeaponAndProp, bIsBind: true);
	}

	private void UnBindRedDot()
	{
		BindRedDotByName(EUiTabViewName.KurotatoHandBookRoleTabView, ERedDotName.RedDotKurotatoRole, bIsBind: false);
		BindRedDotByName(EUiTabViewName.KurotatoHandBookWeaponTabView, ERedDotName.RedDotKurotatoWeaponAndProp, bIsBind: false);
	}

	private void ReadCurrentTabRedDot()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = TabComponent.GetSelectedIndex();
		if (selectedIndex >= 0)
		{
			UiDynamicTab val = TabDataList[selectedIndex];
			EUiTabViewName eUiTabViewName = (EUiTabViewName)val.ChildViewName;
			KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
			if (eUiTabViewName == EUiTabViewName.KurotatoHandBookRoleTabView)
			{
				activityData.ReadRoleRedDot();
			}
			else if (eUiTabViewName == EUiTabViewName.KurotatoHandBookWeaponTabView)
			{
				activityData.ReadKurotatoItemRedDot();
				activityData.ReadKurotatoWeaponRedDot();
			}
		}
	}

	private void BindRedDotByName(EUiTabViewName viewName, ERedDotName redDotName, bool bIsBind)
	{
		int num = TabDataList.FindIndex((UiDynamicTab config) => (EUiTabViewName)config.ChildViewName == viewName);
		if (num < 0)
		{
			return;
		}
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(num);
		if (tabItemByIndex != null)
		{
			if (bIsBind)
			{
				tabItemByIndex.BindRedDot(redDotName, 0);
			}
			else
			{
				tabItemByIndex.UnBindRedDot();
			}
		}
	}
}
