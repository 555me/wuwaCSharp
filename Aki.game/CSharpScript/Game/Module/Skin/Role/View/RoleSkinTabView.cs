using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin.Role.Item;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Role.View;

public class RoleSkinTabView : UiTabViewBase
{
	private enum EComponent
	{
		DragRoot,
		DragItem,
		HideViewToggle,
		SkinDetailButton,
		LeftArrowButton,
		RightArrowButton,
		SkinName,
		SkinSubName,
		SkinDesc,
		WearWeaponTipItem,
		WearWeaponToggle,
		WearWeaponTipButton,
		GetWayLayout,
		GetWayItem,
		WearButton,
		TopAndRightItem,
		WeaponSkinGuideNiagara,
		OrnamentRoot,
		OrnamentButton,
		OrnamentItemLayout,
		OrnamentItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCurveResource_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Ani_RoleSkin_Offset"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise2 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Ani_RoleSkin_Scale"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise3 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Ani_RoleSkin_Alpha"), (EResourceLoadPriority)100);
					UniTask val = UniTaskExtension.Then<(UCurveFloat, UCurveFloat, UCurveFloat)>(UniTask.WhenAll<UCurveFloat, UCurveFloat, UCurveFloat>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise, loadAsyncPromise3.Promise), (Action<(UCurveFloat, UCurveFloat, UCurveFloat)>)(((UCurveFloat, UCurveFloat, UCurveFloat) result) =>
					{
						(RoleSkinItem.OffsetCurve, RoleSkinItem.ScaleCurve, RoleSkinItem.AlphaCurve) = result;
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadCurveResource_003Ed__14>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkinTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkinTabView roleSkinTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleSkinTabView.RootViewModel = (SkinRootViewModel)roleSkinTabView.ExtraParams;
					roleSkinTabView.RootViewModel.Bind(roleSkinTabView.OnRootViewModelUpdate);
					roleSkinTabView.ViewModel = new RoleSkinViewModel();
					roleSkinTabView.ViewModel.Init(roleSkinTabView.RootViewModel.ViewData);
					roleSkinTabView.ViewModel.Bind(roleSkinTabView.OnViewModelUpdate);
					bool isWearWeaponSkin = RoleSkinModel.Instance.GetRoleSkinData(roleSkinTabView.ViewModel.GetSelectRoleSkinId()).IsWearWeaponSkin();
					roleSkinTabView.ViewModel.SetIsWearWeaponSkin(isWearWeaponSkin, notNotify: true);
					roleSkinTabView.ChangeSkinInternal = ConfigCommonParamById.GetIntConfig("SkinDetailButtonGap").Value;
					UniTask val = roleSkinTabView.LoadCurveResource();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				roleSkinTabView.SkinLayout = new NoCircleAttachView<RoleSkinData, RoleSkinItem>(((UActorComponent)roleSkinTabView.GetItem(0)).GetOwner());
				roleSkinTabView.GetItem(1).SetUIActive(false);
				roleSkinTabView.SkinLayout.CreateItems(((UActorComponent)roleSkinTabView.GetItem(1)).GetOwner(), -50f, roleSkinTabView.InitSkinItem);
				UUIVerticalLayout? verticalLayout = roleSkinTabView.GetVerticalLayout(12);
				Func<RoleSkinObtainItem> gridProxyCreateFunction = roleSkinTabView.InitObtainItem;
				AActor owner = ((UActorComponent)roleSkinTabView.GetItem(13)).GetOwner();
				roleSkinTabView.ObtainLayout = new GenericLayout<RoleSkinObtainItem, IGetWayItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				roleSkinTabView.GetExtendToggle(2).SetToggleState((EToggleState)1, false, false, false);
				roleSkinTabView.GetExtendToggle(10).CanExecuteChange.Bind((Func<bool>)roleSkinTabView.OnCanExecuteChange);
				roleSkinTabView.InitSkinLayout();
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

	private NoCircleAttachView<RoleSkinData, RoleSkinItem> SkinLayout;

	protected GenericLayout<RoleSkinObtainItem, IGetWayItemData> ObtainLayout;

	private SkinRootViewModel RootViewModel;

	private RoleSkinViewModel ViewModel;

	private List<RoleSkinData> RoleSkinList;

	private GenericLayout<CommonItemSmallItemGrid, TItem> OrnamentLayout;

	private int CurSelectSkinIndex;

	private int ChangeSkinInternal;

	private double LastChangeSkinTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIExtendToggle)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIVerticalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUINiagara)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIGridLayout)),
			(20, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action<EToggleState>(OnClickHideViewToggle)),
			(3, new Action(OnClickSkinDetailButton)),
			(4, new Action(OnClickLeftArrowButton)),
			(5, new Action(OnClickRightArrowButton)),
			(10, new Action<EToggleState>(OnClickWearWeaponToggle)),
			(11, new Action(OnClickWearWeaponTipButton)),
			(14, new Action(OnClickWearButton)),
			(18, new Action(OnClickOrnamentButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRootViewModelUpdate(ESkinRootViewData data)
	{
		if (data == ESkinRootViewData.CurSelectTabViewName && IsShowOrShowing)
		{
			RevertRoleSkin();
		}
	}

	private void OnViewModelUpdate(ERoleSkinTabViewData data)
	{
		switch (data)
		{
		case ERoleSkinTabViewData.SelectRoleSkinId:
		{
			RoleSkinData roleSkinData2 = RoleSkinList[CurSelectSkinIndex];
			RefreshUi(roleSkinData2);
			RefreshSkinOrnament(roleSkinData2);
			break;
		}
		case ERoleSkinTabViewData.IsWearWeaponSkin:
		{
			RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
			RefreshUi(roleSkinData);
			break;
		}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurveResource_003Ed__14))]
	private UniTask LoadCurveResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveResource_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveResource_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RoleSkinItem InitSkinItem(AActor actor, int _1, int _2)
	{
		RoleSkinItem roleSkinItem = new RoleSkinItem();
		roleSkinItem.CreateThenShowByActor(actor);
		roleSkinItem.ButtonFunction = OnMoveSkinItem;
		return roleSkinItem;
	}

	private void InitSkinLayout()
	{
		RoleSkinList = RoleSkinModel.Instance.GetRoleSkinDataList(RootViewModel.RoleId);
		SkinLayout.ReloadView(RoleSkinList.Count, RoleSkinList.ToArray());
	}

	private void SwitchSelectRoleSkin(RoleSkinData roleSkinData)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		bool isWearWeaponSkin = roleSkinData.IsWearWeaponSkin();
		ViewModel.SetIsWearWeaponSkin(isWearWeaponSkin);
		ViewModel.SetSelectRoleSkinId(roleSkinData.GetItemId());
		bool uIActive = (int)GetExtendToggle(2).GetToggleState() == 1 && CanShowSkinDetailButton(roleSkinData);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private bool CanShowSkinDetailButton(RoleSkinData roleSkinData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return SkinPreviewUtil.TryGetSpinePreviewResources(roleSkinData.GetRoleSkinConfig()).Success;
	}

	private void RefreshUi(RoleSkinData roleSkinData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		bool isWearWeaponSkin = ViewModel.GetIsWearWeaponSkin();
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(6), roleSkinConfig.TitleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), roleSkinConfig.SubDecName);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), roleSkinConfig.BgDescription);
		ObtainLayout.SetActive(roleSkinData.IsLocked() && roleSkinConfig.ItemAccess().Length != 0);
		RefreshWearButton(roleSkinData, isWearWeaponSkin);
		RefreshObtainLayout(roleSkinConfig.Id);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(CurSelectSkinIndex > 0);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(CurSelectSkinIndex < RoleSkinList.Count - 1);
		GetItem(9).SetUIActive(roleSkinConfig.SuitWeaponSkinId > 0);
		bool flag = RoleSkinModel.Instance.CheckSuitWeaponFirstWear(roleSkinConfig.SuitWeaponSkinId);
		if (flag & isWearWeaponSkin)
		{
			flag = false;
			RoleSkinModel.Instance?.RecordSuitWeaponFirstWear(roleSkinConfig.SuitWeaponSkinId, isFirstWear: false);
		}
		((UUIItem)GetUiNiagara(16)).SetUIActive(flag);
		RoleController.Instance.RefreshUiSceneRoleActor(RootViewModel.TsUiSceneRoleActor, RootViewModel.RoleId, roleSkinData.ItemId);
		bool flag2 = isWearWeaponSkin && roleSkinConfig.SuitWeaponSkinId > 0;
		if (flag2)
		{
			RefreshWeaponSkin(roleSkinData);
		}
		RefreshWearWeaponButton(roleSkinData, isWearWeaponSkin);
		RefreshRoleMontage(flag2);
		RefreshRoleSkinRedDot(roleSkinData);
	}

	private void RefreshWearWeaponButton(RoleSkinData roleSkinData, bool isWearWeaponSkin)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isWearWeaponSkin ? 1 : 0);
		GetExtendToggle(10).SetToggleStateForce(val, false, false, false);
		UiCameraHandleData lastHandleData = UiCameraModel.Instance.GetLastHandleData();
		if (lastHandleData != null)
		{
			UiCameraModel.Instance.PushCameraHandleByHandleName(lastHandleData.GetHandleName(), blend: true, playSequence: true, "1001");
		}
		ActiveRoleTabCameraInput();
	}

	private void RefreshWearButton(RoleSkinData roleSkinData, bool isWearWeaponSkin)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(14);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!roleSkinData.IsLocked());
		((UUISelectableComponent)button).SetSelfInteractive(CanWearSkin(roleSkinData, isWearWeaponSkin));
	}

	private void RefreshRoleSkinRedDot(RoleSkinData skinData)
	{
		if (!skinData.IsLocked())
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, skinData.GetItemId());
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoleSkinRedDot);
			EventSystem.Instance.Emit(EEventName.RoleSkinRedDotRefresh, skinData.GetRoleId());
			EventSystem.Instance.Emit(EEventName.MainViewRoleButtonRefreshByRoleSkin);
		}
	}

	public bool CanWearSkin(RoleSkinData roleSkinData, bool isWearWeaponSkin)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (roleSkinData.IsLocked())
		{
			return false;
		}
		if (!roleSkinData.IsWear())
		{
			return true;
		}
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		int suitWeaponSkinId = roleSkinConfig.SuitWeaponSkinId;
		if (suitWeaponSkinId <= 0)
		{
			return false;
		}
		bool flag = WeaponSkinModel.Instance.GetSkinIdByRoleId(roleSkinData.GetRoleId()) == suitWeaponSkinId;
		if ((flag & isWearWeaponSkin) || (!flag && !isWearWeaponSkin))
		{
			return false;
		}
		return true;
	}

	private void RefreshWeaponSkin(RoleSkinData roleSkinData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		if (roleSkinConfig.SuitWeaponSkinId > 0)
		{
			SkinConfig instance = SkinConfig.Instance;
			roleSkinConfig = roleSkinData.GetRoleSkinConfig();
			WeaponSkin weaponSkinConfig = instance.GetWeaponSkinConfig(roleSkinConfig.SuitWeaponSkinId);
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(weaponSkinConfig.Models());
		}
		else
		{
			RefreshRoleWeaponSkin();
		}
	}

	private void RefreshRoleWeaponSkin()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(RootViewModel.RoleId);
		TsUiSceneRoleActor tsUiSceneRoleActor = RootViewModel.TsUiSceneRoleActor;
		if (skinIdByRoleId == -1)
		{
			WeaponConf value = WeaponModel.Instance.GetWeaponDataByIncId(RootViewModel.WeaponIncId).GetWeaponConfig().Value;
			tsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(value.Models());
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinIdByRoleId);
			tsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(weaponSkinConfig.Models());
		}
	}

	private void RefreshRoleMontage(bool showWeapon)
	{
		if (showWeapon)
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Weapon);
		}
		else
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
		}
	}

	protected override void OnBeforeShow()
	{
		SkinTabViewParam tabViewParam = RootViewModel.GetTabViewParam();
		if (tabViewParam != null && tabViewParam.SkinId.HasValue)
		{
			ViewModel.SetSelectRoleSkinId(tabViewParam.SkinId.Value, notNotify: true);
		}
		int num = RoleSkinList.FindIndex((RoleSkinData data) => data.ItemId == ViewModel.GetSelectRoleSkinId());
		SkinLayout.AttachToIndex(num, force: true);
		CurSelectSkinIndex = num;
		RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
		SkinLayout.RefreshItems();
		SwitchSelectRoleSkin(roleSkinData);
		RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		EventSystem.Instance.Emit(EEventName.OnRoleSkinSubViewShow, CurSelectSkinIndex == 0 && RoleSkinList.Count > 1);
	}

	private void RefreshObtainLayout(int itemId)
	{
		List<IGetWayItemData> getWayDataList = InventoryModel.Instance.GetGetWayDataList(itemId);
		ObtainLayout.RefreshByData(getWayDataList);
	}

	private RoleSkinObtainItem InitObtainItem()
	{
		return new RoleSkinObtainItem();
	}

	protected override void OnBeforeHide()
	{
		RevertWeaponSkin();
		RootViewModel.UnbindCameraInput();
	}

	protected override void OnBeforeDestroy()
	{
		RootViewModel.UnBind(OnRootViewModelUpdate);
		ViewModel.UnBind(OnViewModelUpdate);
	}

	private void OnSkinRootViewDestroy()
	{
		RevertWeaponSkin();
		RevertRoleSkin();
		RootViewModel.UnbindCameraInput();
	}

	private void RevertWeaponSkin()
	{
		RefreshRoleWeaponSkin();
	}

	private void RevertRoleSkin()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RootViewModel.RoleId);
		if (roleInstanceById != null && RootViewModel.TsUiSceneRoleActor != null)
		{
			RoleController.Instance.RefreshUiSceneRoleActor(RootViewModel.TsUiSceneRoleActor, RootViewModel.RoleId, roleInstanceById.GetRoleSkinId());
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (IsShowOrShowing && !(handleData.GetViewName() != EUiTabViewName.RoleSkinTabView))
		{
			ActiveRoleTabCameraInput();
		}
	}

	private bool CanChangeSkin()
	{
		if (LastChangeSkinTime != 0.0 && Time.Instance.Now - LastChangeSkinTime <= (double)ChangeSkinInternal)
		{
			return false;
		}
		LastChangeSkinTime = Time.Instance.Now;
		return true;
	}

	private void OnMoveSkinItem(int showIndex)
	{
		if (CurSelectSkinIndex != showIndex)
		{
			CurSelectSkinIndex = showIndex;
			if (SkinLayout.GetCurrentSelectIndex() != showIndex)
			{
				SkinLayout.AttachToIndex(showIndex);
			}
			RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
			SwitchSelectRoleSkin(roleSkinData);
			GuideController.Instance.TryFinishRunningGuides();
		}
	}

	private void OnClickHideViewToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			UiViewSequence?.PlaySequence("UiIn");
			RootViewModel.SetCaptionItemActive(state: true);
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(ViewModel.GetSelectRoleSkinId());
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(CanShowSkinDetailButton(roleSkinData));
		}
		else
		{
			UiViewSequence?.PlaySequence("UiOut");
			RootViewModel.SetCaptionItemActive(state: false);
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
		}
		GuideController.Instance.TryFinishRunningGuides();
	}

	private void OnClickSkinDetailButton()
	{
		RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
		SkinController.Instance.OpenSkinShowView(roleSkinData.GetItemId());
	}

	private void OnClickLeftArrowButton()
	{
		if (CanChangeSkin())
		{
			CurSelectSkinIndex--;
			SwitchSelectRoleSkin(RoleSkinList[CurSelectSkinIndex]);
			SkinLayout.AttachToIndex(CurSelectSkinIndex);
		}
	}

	private void OnClickRightArrowButton()
	{
		if (CanChangeSkin())
		{
			CurSelectSkinIndex++;
			SwitchSelectRoleSkin(RoleSkinList[CurSelectSkinIndex]);
			SkinLayout.AttachToIndex(CurSelectSkinIndex);
		}
	}

	private void OnClickWearWeaponToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)state == 1;
		ViewModel.SetIsWearWeaponSkin(flag);
		RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		int suitWeaponSkinId = roleSkinConfig.SuitWeaponSkinId;
		if (RoleSkinModel.Instance.CheckSuitWeaponFirstWear(suitWeaponSkinId))
		{
			((UUIItem)GetUiNiagara(16)).SetUIActive(false);
			RoleSkinModel.Instance.RecordSuitWeaponFirstWear(suitWeaponSkinId, isFirstWear: false);
		}
		if (flag)
		{
			SkinConfig instance = SkinConfig.Instance;
			roleSkinConfig = roleSkinData.GetRoleSkinConfig();
			WeaponSkin weaponSkinConfig = instance.GetWeaponSkinConfig(roleSkinConfig.SuitWeaponSkinId);
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(weaponSkinConfig.Models());
		}
		RefreshWearWeaponButton(roleSkinData, flag);
		RefreshWearButton(roleSkinData, flag);
		RefreshRoleMontage(flag);
	}

	private bool OnCanExecuteChange()
	{
		return CanChangeSkin();
	}

	private void OnClickWearWeaponTipButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleSkinTip);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickWearButton()
	{
		if (SkinController.Instance.CheckCanWearSkinAndShowTip())
		{
			RoleSkinData roleSkinData = RoleSkinList[CurSelectSkinIndex];
			RoleController.Instance.RoleSkinChangeRequest(RootViewModel.RoleId, roleSkinData.ItemId, ViewModel.GetIsWearWeaponSkin(), OnRoleSkinChange);
		}
	}

	private void OnRoleSkinChange(int skinId, bool isWearWeaponSkin)
	{
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(skinId);
		RefreshWearButton(roleSkinData, isWearWeaponSkin);
		SkinLayout.RefreshItems();
	}

	private void ActiveRoleTabCameraInput()
	{
		UiCameraInputBindingData roleTabCameraInputData = ViewModel.GetRoleTabCameraInputData(RootViewModel.GetDragItem(), RootViewModel.TsUiSceneRoleActor);
		RootViewModel.ConfigureCameraInput(roleTabCameraInputData);
		RootViewModel.BindCameraInput();
	}

	private void OnClickOrnamentButton()
	{
		RootViewModel.SetTabViewParam(new SkinTabViewParam
		{
			SkinId = ViewModel.GetSelectRoleSkinId()
		});
		RootViewModel.SetSelectTabViewName(EUiTabViewName.RoleOrnamentTabView);
	}

	private void RefreshSkinOrnament(RoleSkinData roleSkinData)
	{
		List<int> skinAllOrnaments = RoleOrnamentModel.Instance.GetSkinAllOrnaments(roleSkinData.GetItemId(), true);
		UUIItem item = GetItem(17);
		if (skinAllOrnaments.Count == 0)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		if (OrnamentLayout == null)
		{
			UUIGridLayout? gridLayout = GetGridLayout(19);
			Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateOrnamentItem;
			AActor owner = ((UActorComponent)GetItem(20)).GetOwner();
			OrnamentLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
		List<TItem> dataList = new List<TItem>();
		foreach (int item2 in skinAllOrnaments)
		{
			dataList.Add(new TItem
			{
				ItemData = new InventoryDefine.GetItemData(item2, 0),
				Count = 0
			});
		}
		OrnamentLayout.RefreshByData(dataList, () =>
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				CommonItemSmallItemGrid layoutItemByIndex = OrnamentLayout.GetLayoutItemByIndex(i);
				if (layoutItemByIndex != null)
				{
					int itemId = dataList[i].ItemData.ItemId;
					bool selectVisible = RoleOrnamentModel.Instance.IsSkinWearingOrnament(itemId, roleSkinData.GetItemId());
					layoutItemByIndex.SetSelectVisible(selectVisible);
					layoutItemByIndex.SetLockBlackVisible(!RoleOrnamentModel.Instance.IsOwnOrnament(itemId));
				}
			}
		});
	}

	private CommonItemSmallItemGrid CreateOrnamentItem()
	{
		return new CommonItemSmallItemGrid();
	}
}
