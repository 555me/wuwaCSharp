using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsHandbookView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitHandbookTab_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsHandbookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsHandbookView survivorsHandbookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsHandbookView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SurvivorsHandbookView);
					UniTask val = survivorsHandbookView.CaptionItem.RefreshTabItemByLengthAsync(survivorsHandbookView.TabDataList.Count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHandbookTab_003Ed__11>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsHandbookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsHandbookView survivorsHandbookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsHandbookView.TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
					(survivorsHandbookView.TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: false);
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(survivorsHandbookView.TabItemProxyCreate, survivorsHandbookView.ToggleCallBack, survivorsHandbookView.GetCommonData);
					survivorsHandbookView.CaptionItem = new TabComponentWithCaptionItem<CommonTabItem>(survivorsHandbookView.GetItem(1), data, survivorsHandbookView.OnClickBackBtn);
					survivorsHandbookView.CaptionItem.SetHelpButtonShowState(state: false);
					UniTask val = survivorsHandbookView.InitHandbookTab();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				survivorsHandbookView.InitTabViewComponent();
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

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private TabComponentWithCaptionItem<CommonTabItem>? CaptionItem;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private int? DefaultSelectId;

	private bool IsFirstShow = true;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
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

	protected override void OnBeforeShow()
	{
		if (IsFirstShow)
		{
			InitUiSceneRoleActor();
			ISurvivorsHandbookViewOpenParams survivorsHandbookViewOpenParams = OpenParam as ISurvivorsHandbookViewOpenParams;
			int num = 0;
			if (survivorsHandbookViewOpenParams != null)
			{
				ESurvivorsRogueItemType selectTabType = survivorsHandbookViewOpenParams.SelectTabType;
				EUiTabViewName? viewName = GetTabViewName(selectTabType);
				if (viewName.HasValue)
				{
					num = TabDataList.FindIndex((UiDynamicTab data) =>
					{
						string childViewName = data.ChildViewName;
						EUiTabViewName? eUiTabViewName = viewName;
						return childViewName == (eUiTabViewName.HasValue ? ((string)eUiTabViewName.GetValueOrDefault()) : null);
					});
					if (num == -1)
					{
						num = 0;
					}
				}
				DefaultSelectId = survivorsHandbookViewOpenParams.SelectCfgId;
			}
			CaptionItem?.SelectToggleByIndex(num, bIgnored: true);
			IsFirstShow = false;
		}
		SurvivorsActivityController.Instance.CheckIsActivityClose();
	}

	private void InitUiSceneRoleActor()
	{
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
	}

	[AsyncStateMachine(typeof(_003CInitHandbookTab_003Ed__11))]
	private UniTask InitHandbookTab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitHandbookTab_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitHandbookTab_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTabViewComponent()
	{
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(0));
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = CaptionItem.GetTabItemByIndex(index);
		TabViewComponent?.ToggleCallBack(data, viewName, tabItemByIndex, DefaultSelectId);
		if (DefaultSelectId.HasValue)
		{
			DefaultSelectId = null;
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		SurvivorsRogueModel.Instance.SaveCacheHandbookClickedMap();
		if (TsUiSceneRoleActor != null)
		{
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
			TsUiSceneRoleActor = null;
		}
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
	}

	protected override void OnAfterDestroy()
	{
		if (TsUiSceneRoleActor != null)
		{
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
			TsUiSceneRoleActor = null;
		}
	}

	private EUiTabViewName? GetTabViewName(ESurvivorsRogueItemType type)
	{
		return type switch
		{
			ESurvivorsRogueItemType.Normal => (EUiTabViewName?)EUiTabViewName.SurvivorsItemTabView, 
			ESurvivorsRogueItemType.Character => EUiTabViewName.SurvivorsRoleTabView, 
			ESurvivorsRogueItemType.Weapon => EUiTabViewName.SurvivorsWeaponTabView, 
			_ => null, 
		};
	}
}
