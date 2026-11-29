using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SkinRootView : UiViewBase
{
	private enum EComponentDefine
	{
		CaptionItem,
		ContentItem,
		DragItem,
		ItemGamePadKeyTipA,
		ItemGamePadKeyTipB
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHandlePostLoadSceneAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkinRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkinRootView skinRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (skinRootView.ViewModel.TsUiSceneRoleActor == null)
				{
					if (skinRootView.ViewModel.NeedLoadRole || skinRootView.NeedReloadRole)
					{
						UniTask val2 = skinRootView.TryLoadRoleActor();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
					skinRootView.ViewModel.TsUiSceneRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
					skinRootView.FadeAnimController.TsUiSceneRoleActor = roleSystemRoleActor;
				}
				goto end_IL_000e;
				IL_00be:
				val.GetResult();
				skinRootView.NeedReloadRole = false;
				end_IL_000e:;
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
	private struct _003CTryLoadRoleActor_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SkinRootView _003C_003E4__this;

		private TsUiSceneRoleActor _003CroleActor_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkinRootView skinRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CroleActor_003E5__2 = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
					skinRootView.ViewModel.TsUiSceneRoleActor = _003CroleActor_003E5__2;
					skinRootView.FadeAnimController.TsUiSceneRoleActor = _003CroleActor_003E5__2;
					RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(skinRootView.ViewModel.RoleId);
					if (roleInstanceById == null)
					{
						goto IL_00e3;
					}
					UniTask val = RoleController.Instance.RefreshUiSceneRoleActorAsync(skinRootView.ViewModel.TsUiSceneRoleActor, skinRootView.ViewModel.RoleId, roleInstanceById.GetRoleSkinId());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryLoadRoleActor_003Ed__17>(ref val2, ref this);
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
				goto IL_00e3;
				IL_00e3:
				if (UiSceneManager.Instance.GetActorByTag("RoleCase") != null)
				{
					(_003CroleActor_003E5__2.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
				}
				if (skinRootView.NeedReloadRole)
				{
					if (skinRootView.ViewModel.GetModelState() == EModelStateInSkinView.ShowRole || skinRootView.ViewModel.GetModelState() == EModelStateInSkinView.ShowWeapon)
					{
						UiSceneManager.Instance.ShowRoleSystemRoleActor();
					}
					else
					{
						UiSceneManager.Instance.HideRoleSystemRoleActor();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleActor_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleActor_003E5__2 = null;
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

	protected TabComponentWithCaptionItem<SkinTabItem>? TabComponent;

	protected UiDynamicTab[]? TabDataList;

	private ISkinViewData? ViewData;

	private SkinRootViewModel? ViewModel;

	private SkinFadeAnimController? FadeAnimController;

	private double LastClickTime;

	private bool NeedReloadRole;

	private int FloorEffect;

	public SkinRootView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIDraggableComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ViewData = OpenParam as ISkinViewData;
		ViewModel = new SkinRootViewModel();
		ViewModel.Init(ViewData);
		ViewModel.SetGetDragItemFunc(GetDragItem);
		ViewModel.Bind(OnViewModelUpdate);
		FadeAnimController = new SkinFadeAnimController();
		CommonTabComponentData<SkinTabItem> data = new CommonTabComponentData<SkinTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<SkinTabItem>(GetItem(0), data, CloseView);
		TabComponent.SetHelpButtonCallBack(OnClickHelpBtn);
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(1));
		AudioSystem.Instance.SetState("mute_nature_voice", (string)ERoleMuteAudioState.Mute, true);
	}

	private void CloseView()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool needLoadRole = ViewModel.NeedLoadRole;
		if (needLoadRole)
		{
			BlackScreenController.Instance.AddBlackScreenAsync("Start", "CloseRoleSkinView");
		}
		CloseMe((bool _) =>
		{
			if (needLoadRole)
			{
				BlackScreenController.Instance.RemoveBlackScreen("Close", "CloseRoleSkinView");
			}
		});
	}

	private void OnViewModelUpdate(ESkinRootViewData data)
	{
		switch (data)
		{
		case ESkinRootViewData.RootUiVisible:
			if (ViewModel.GetRootUiVisible())
			{
				ShowView();
			}
			else
			{
				HideView();
			}
			break;
		case ESkinRootViewData.MoveGamepadKeyTipActive:
			if (ViewModel.GetMoveGamepadKeyTipActive())
			{
				SetMoveGamepadKeyTipActive(isActive: true);
			}
			else
			{
				SetMoveGamepadKeyTipActive(isActive: false);
			}
			break;
		case ESkinRootViewData.GamePadKeyTipRefresh:
			RefreshGamePadKeyTip();
			break;
		case ESkinRootViewData.ModelState:
			FadeAnimController?.ChangeModelState(ViewModel.GetModelState());
			if (ViewModel.GetModelState() == EModelStateInSkinView.ShowRole || ViewModel.GetModelState() == EModelStateInSkinView.ShowWeapon)
			{
				ViewModel.TryShowRoleSystemRoleActor();
			}
			break;
		case ESkinRootViewData.SelectTabViewName:
			SelectTabView(ViewModel.GetSelectTabViewName().Value);
			break;
		}
	}

	protected override void OnHandleLoadScene()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UiSceneManager.Instance.ShowRoleSystemRoleActor();
		if (ViewModel.NeedLoadRole || NeedReloadRole)
		{
			AActor actorByTag = UiSceneManager.Instance.GetActorByTag("RoleFloorCase");
			if (actorByTag != null)
			{
				FloorEffect = EffectUtil.SpawnUiEffect("RoleSystemFloorEffect", "[RoleRootView.LoadFloorEffect]", actorByTag.D_GetTransform(), new EffectContext(null, (UObject?)(object)actorByTag)).Value;
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__16))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryLoadRoleActor_003Ed__17))]
	private UniTask TryLoadRoleActor()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLoadRoleActor_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLoadRoleActor_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.HideRoleSystemRoleActor();
		if (EffectSystem.Instance.IsValid(FloorEffect))
		{
			EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleRootView.HandleReleaseScene]", immediately: false);
		}
		NeedReloadRole = true;
		ReleaseRoleActor();
	}

	protected override void OnBeforeShow()
	{
		UpdateDynamicTabComponent();
		RefreshGamePadKeyTip();
	}

	protected void UpdateDynamicTabComponent()
	{
		TabDataList = RoleSkinModel.Instance.GetSkinTabList(ViewModel.IsMainRole, ViewModel.RoleId).ToArray();
		int num = TabDataList.Length;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(num);
		for (int i = 0; i < num; i++)
		{
			EUiTabViewName tabViewName = (EUiTabViewName)TabDataList[i].ChildViewName;
			ERedDotName? tabRedDotName = ViewModel.GetTabRedDotName(tabViewName);
			int? tabRedDotUid = ViewModel.GetTabRedDotUid(tabViewName);
			list[i].RedDotName = tabRedDotName;
			list[i].RedDotUid = tabRedDotUid;
		}
		TabComponent.RefreshTabItem(list, () =>
		{
			SelectTabView(ViewModel.GetCurSelectTabViewName());
		});
	}

	private void SelectTabView(EUiTabViewName tabName)
	{
		int index = 0;
		for (int i = 0; i < TabDataList.Length; i++)
		{
			if ((EUiTabViewName)TabDataList[i].ChildViewName == tabName)
			{
				index = i;
				break;
			}
		}
		TabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	protected override void OnBeforeHide()
	{
		TabViewComponent.HideCurrentTabView();
		if (LastHide)
		{
			EventSystem.Instance.Emit(EEventName.OnSkinRootViewDestroy);
			ViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
		AudioSystem.Instance.SetState("mute_nature_voice", (string)ERoleMuteAudioState.None, true);
		if (ViewModel.NeedLoadRole)
		{
			ReleaseRoleActor();
		}
	}

	private void ReleaseRoleActor()
	{
		if (ViewModel.TsUiSceneRoleActor != null)
		{
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(ViewModel.TsUiSceneRoleActor);
			ViewModel.TsUiSceneRoleActor = null;
			FadeAnimController.TsUiSceneRoleActor = null;
		}
	}

	public void HideView()
	{
		TabComponent.SetUiActive(visibility: false);
	}

	public void ShowView()
	{
		TabComponent.SetUiActive(visibility: true);
	}

	public void RefreshGamePadKeyTip()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		EUiTabViewName curSelectTabViewName = ViewModel.GetCurSelectTabViewName();
		if (curSelectTabViewName == EUiTabViewName.RoleSkinTabView || curSelectTabViewName == EUiTabViewName.RoleOrnamentTabView)
		{
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
		}
		else if (curSelectTabViewName == EUiTabViewName.FlySkinTabView)
		{
			bool uIActive = !TabComponent.IsUiActiveInHierarchy();
			UUIItem? item4 = GetItem(4);
			if (item4 != null)
			{
				item4.SetUIActive(uIActive);
			}
		}
	}

	public void SetMoveGamepadKeyTipActive(bool isActive)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
	}

	private SkinTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new SkinTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = TimeUtil.Instance.GetServerTimeStamp();
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		SkinTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		ViewModel.SetCurSelectTabViewName(eUiTabViewName);
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, ViewModel);
		TabComponent.SetHelpButtonShowState(ViewModel.IsShowHelpBtn(eUiTabViewName));
		RefreshGamePadKeyTip();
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
		if (!intConfig.HasValue)
		{
			return true;
		}
		if (LastClickTime == 0.0 || TimeUtil.Instance.GetServerTimeStamp() - LastClickTime >= (double)intConfig.Value)
		{
			return true;
		}
		return false;
	}

	private void OnClickHelpBtn()
	{
		EUiTabViewName? currentTabViewName = TabViewComponent.GetCurrentTabViewName();
		if (currentTabViewName.HasValue)
		{
			int? helpId = ViewModel.GetHelpId(currentTabViewName.Value);
			if (helpId.HasValue)
			{
				HelpController.Instance.OpenHelpById(helpId.Value);
			}
		}
	}

	private UUIDraggableComponent GetDragItem()
	{
		return GetDraggable(2);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		int param = int.Parse(configParams[0]);
		int num = Array.FindIndex(TabDataList, (UiDynamicTab data) => data.Id == param);
		if (num < 0)
		{
			return null;
		}
		UUIItem val = TabComponent?.GetTabItemByIndex(num)?.GetRootItem();
		if (val != null)
		{
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
