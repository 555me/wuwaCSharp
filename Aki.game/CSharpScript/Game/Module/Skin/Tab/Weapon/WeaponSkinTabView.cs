using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Skin.Skip;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Tab.Weapon;

public class WeaponSkinTabView : UiTabViewBase
{
	private enum EComponentDefine
	{
		TopAndRightItem,
		GridLayout,
		GridItem,
		HideUiToggle,
		SwitchShowToggle,
		ConfirmBtn,
		ObtainLayout,
		ObtainItem,
		WeaponName,
		WeaponDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitGrid_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponSkinTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponSkinTabView weaponSkinTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = weaponSkinTabView.GetLayoutBase(1);
					Func<WeaponSkinGridItem> gridProxyCreateFunction = weaponSkinTabView.InitGridItem;
					AActor owner = ((UActorComponent)weaponSkinTabView.GetItem(2)).GetOwner();
					weaponSkinTabView.GridLayout = new GenericLayout<WeaponSkinGridItem, WeaponSkinData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = weaponSkinTabView.GridLayout.RefreshByDataAsync(weaponSkinTabView.ViewModel.GetSkinDataList());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGrid_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponSkinTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponSkinTabView weaponSkinTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weaponSkinTabView.IsFirstRefresh = true;
					UniTask val = weaponSkinTabView.InitGrid();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private SkinRootViewModel RootViewModel;

	private WeaponSkinViewModel ViewModel;

	protected GenericLayout<WeaponSkinGridItem, WeaponSkinData> GridLayout;

	protected GenericLayout<SkinObtainItem, ISkinSkipData> ObtainLayout;

	private SkeletalObserverHandle? WeaponObserver;

	private SkeletalObserverHandle? WeaponScabbardObserver;

	private bool IsFirstRefresh = true;

	protected override void OnRegisterComponent()
	{
		RootViewModel = (SkinRootViewModel)ExtraParams;
		ViewModel = new WeaponSkinViewModel();
		ViewModel.Init(RootViewModel.ViewData);
		ViewModel.Bind(OnViewModelUpdate);
		InitWeaponModel(RootViewModel.WeaponIncId, ViewModel.GetSelectedSkinId());
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILayoutBase)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUILayoutBase)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action<EToggleState>(WeaponHideUiClick)),
			(4, new Action<EToggleState>(WeaponSwitchShowClick)),
			(5, new Action(WeaponConfirmClick))
		};
	}

	[AsyncStateMachine(typeof(_003CInitGrid_003Ed__9))]
	private UniTask InitGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGrid_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGrid_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		UUILayoutBase? layoutBase = GetLayoutBase(6);
		Func<SkinObtainItem> gridProxyCreateFunction = InitObtainItem;
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		ObtainLayout = new GenericLayout<SkinObtainItem, ISkinSkipData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		EToggleState val = (EToggleState)(ViewModel.GetIsInShowWeapon() ? 1 : 0);
		UUIExtendToggle? extendToggle2 = GetExtendToggle(4);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState(val, false, false, false);
		}
	}

	protected override void AddEventListener()
	{
		ViewModel?.AddEventListener();
	}

	protected override void RemoveEventListener()
	{
		ViewModel?.RemoveEventListener();
	}

	protected override void OnBeforeShow()
	{
		ViewModel.RefreshEquipSkinId();
		if (IsFirstRefresh)
		{
			IsFirstRefresh = false;
		}
		else
		{
			GridLayout.RefreshByData(ViewModel.GetSkinDataList());
		}
		UpdateGridSelected();
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Weapon);
		SwitchWeaponSkinModel(RootViewModel.WeaponIncId, ViewModel.GetSelectedSkinId(), ViewModel.GetIsInShowWeapon());
		if (ViewModel.GetIsInShowWeapon())
		{
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
			RootViewModel.SetModelState(EModelStateInSkinView.ShowWeapon);
		}
		else
		{
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
			RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		}
	}

	protected override void OnBeforeHide()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel.GetIsInShowWeapon())
		{
			ViewModel.SetIsInShowWeapon(showWeapon: false, notNotify: true);
			EToggleState val = (EToggleState)(ViewModel.GetIsInShowWeapon() ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(4);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
			RecoverySceneRoleActor();
			HideWeaponObserver();
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
		UiLayer.Instance.SetShowMaskLayer("WeaponSkinCamera", show: false);
		ReleaseWeaponObserver();
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(RootViewModel.RoleId);
		if (weaponInstanceByRoleId != null)
		{
			RecoverySceneRoleActorBySkin(weaponInstanceByRoleId.GetIncId().Value, ViewModel.GetEquipSkinId());
		}
	}

	private void UpdateGridSelected()
	{
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		int dataIndexBySkinId = ViewModel.GetDataIndexBySkinId(selectedSkinId);
		WeaponSkinData weaponSkinData = ViewModel.GetSkinDataList()[dataIndexBySkinId];
		RefreshBottom(weaponSkinData, ViewModel.GetEquipSkinId() == selectedSkinId);
		RefreshText(weaponSkinData.Name, weaponSkinData.Description);
		SelectedGrid(dataIndexBySkinId);
	}

	private void WeaponHideUiClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ViewModel.SetWeaponUiVisible(visible: true);
			RootViewModel.SetRootUiVisible(visible: true);
		}
		else
		{
			ViewModel.SetWeaponUiVisible(visible: false);
			RootViewModel.SetRootUiVisible(visible: false);
		}
	}

	private void WeaponSwitchShowClick(EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		ViewModel.SetIsInShowWeapon((int)state == 1);
	}

	public void WeaponConfirmClick()
	{
		TrySendPbEquipTakeOnRequest(RootViewModel.RoleId, ViewModel.GetSelectedSkinId());
	}

	private void OnViewModelUpdate(EWeaponSkinTabViewData data)
	{
		switch (data)
		{
		case EWeaponSkinTabViewData.WeaponUiVisible:
			if (ViewModel.GetWeaponUiVisible())
			{
				ShowView();
			}
			else
			{
				HideView();
			}
			break;
		case EWeaponSkinTabViewData.IsInShowWeapon:
		{
			bool isInShowWeapon = ViewModel.GetIsInShowWeapon();
			int selectedSkinId2 = ViewModel.GetSelectedSkinId();
			if (isInShowWeapon)
			{
				SwitchWeaponShow(RootViewModel.WeaponIncId, selectedSkinId2);
			}
			else
			{
				SwitchRoleWeaponShow(selectedSkinId2);
			}
			break;
		}
		case EWeaponSkinTabViewData.EquipSkinId:
		{
			int dataIndexBySkinId = ViewModel.GetDataIndexBySkinId(ViewModel.PrevEquipSkinId);
			int dataIndexBySkinId2 = ViewModel.GetDataIndexBySkinId(ViewModel.GetEquipSkinId());
			RefreshGridSelect(dataIndexBySkinId, dataIndexBySkinId2);
			RefreshConfirmBox(isSame: true);
			ShowEquipTips();
			break;
		}
		case EWeaponSkinTabViewData.SelectedSkinId:
		{
			int selectedSkinId = ViewModel.GetSelectedSkinId();
			UpdateGridSelected();
			SwitchWeaponSkinModel(RootViewModel.WeaponIncId, selectedSkinId, ViewModel.GetIsInShowWeapon());
			break;
		}
		case EWeaponSkinTabViewData.SkinDataList:
			break;
		}
	}

	private WeaponSkinGridItem InitGridItem()
	{
		WeaponSkinGridItem weaponSkinGridItem = new WeaponSkinGridItem();
		weaponSkinGridItem.BindOnExtendToggleStateChanged(GridItemClick);
		weaponSkinGridItem.BindOnCanExecuteChange((object? state, bool toggleState, EToggleState result) => ViewModel.GridItemCanExecuteChange(state));
		return weaponSkinGridItem;
	}

	private void GridItemClick(MediumItemGridExtendCallback parameters)
	{
		int skinId = ((WeaponSkinData)parameters.Data).SkinId;
		ViewModel.SetSelectedSkinId(skinId);
	}

	private void HideWeaponObserver()
	{
		if (WeaponObserver != null)
		{
			UiSceneManager.Instance.HideObserver(WeaponObserver, "ShowHideWeaponEffect");
		}
		if (WeaponScabbardObserver != null)
		{
			UiSceneManager.Instance.HideObserver(WeaponScabbardObserver, "ShowHideWeaponEffect");
		}
	}

	private void ShowWeaponObserver(int weaponIncId, int skinId)
	{
		WeaponController.Instance.SelectedWeaponSkinChange(weaponIncId, skinId, WeaponObserver, WeaponScabbardObserver);
	}

	private SkinObtainItem InitObtainItem()
	{
		return new SkinObtainItem();
	}

	public void ReleaseWeaponObserver()
	{
		if (WeaponObserver != null)
		{
			UiSceneManager.Instance.HideObserverWithCallback(WeaponObserver, "ShowHideWeaponEffect", (SkeletalObserverHandle observer) =>
			{
				UiSceneManager.Instance.DestroyWeaponObserver(observer);
			});
		}
		if (WeaponScabbardObserver != null)
		{
			UiSceneManager.Instance.HideObserverWithCallback(WeaponScabbardObserver, "ShowHideWeaponEffect", (SkeletalObserverHandle observer) =>
			{
				UiSceneManager.Instance.DestroyWeaponScabbardObserver(observer);
			});
		}
	}

	public void RecoverySceneRoleActor()
	{
		if (ViewModel.GetIsInShowWeapon())
		{
			RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		}
		RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.Refresh();
	}

	public void RecoverySceneRoleActorBySkin(int weaponIncId, int skinId)
	{
		if (ViewModel.GetIsInShowWeapon())
		{
			RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		}
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(weaponIncId);
		RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.SetWeaponByWeaponData(weaponDataByIncId, skinId);
	}

	public void SelectedGrid(int index)
	{
		GridLayout.DeselectCurrentGridProxy();
		GridLayout.SelectGridProxy(index, fireEvent: true);
	}

	public void RefreshText(string name, string bgDescription)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(8), name);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), bgDescription);
	}

	public void RefreshConfirmBox(bool isSame)
	{
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!isSame);
		}
	}

	public void RefreshGridSelect(int lastIndex, int nowIndex)
	{
		GridLayout.GetLayoutItemByIndex(lastIndex)?.RefreshVisible();
		GridLayout.GetLayoutItemByIndex(nowIndex)?.RefreshVisible();
	}

	public void RefreshBottom(WeaponSkinData data, bool isSame)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		bool isLock = data.GetIsLock();
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isLock);
		}
		ObtainLayout.SetActive(isLock);
		if (isLock)
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(data.SkinId);
			List<ISkinSkipData> skinSkipDataList = RootViewModel.GetSkinSkipDataList(data.SkinId, weaponSkinConfig.ItemAccess());
			ObtainLayout.SetActive(skinSkipDataList.Count != 0);
			if (skinSkipDataList.Count > 0)
			{
				ObtainLayout.RefreshByData(skinSkipDataList);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(5);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(!isSame);
			}
		}
	}

	public void HideView()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
	}

	public void ShowView()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
	}

	public void SwitchRoleWeaponShow(int skinId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.Refresh();
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(weaponSkinConfig.Models());
		}
		RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		HideWeaponObserver();
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleDataByView(EUiTabViewName.WeaponSkinTabView);
		UiLayer.Instance.SetShowMaskLayer("WeaponSkinCamera", show: true);
		UiCameraModel.Instance.PushCameraHandle(handleData, blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
		{
			UiLayer.Instance.SetShowMaskLayer("WeaponSkinCamera", show: false);
		});
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
	}

	public void SwitchWeaponShow(int weaponIncId, int skinId)
	{
		RootViewModel.SetModelState(EModelStateInSkinView.ShowWeapon);
		UiLayer.Instance.SetShowMaskLayer("WeaponSkinCamera", show: true);
		UiCameraModel.Instance.PushCameraHandleByHandleName("1072", blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
		{
			UiLayer.Instance.SetShowMaskLayer("WeaponSkinCamera", show: false);
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponLevelUpView);
			ShowWeaponObserver(weaponIncId, skinId);
		});
	}

	private void InitWeaponObserver(int weaponIncId)
	{
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(weaponIncId);
		WeaponObserver = UiSceneManager.Instance.InitWeaponObserver();
		UiModelBase? model = WeaponObserver.Model;
		model.CheckGetComponent<UiWeaponDataComponent>()?.SetWeaponData(weaponDataByIncId);
		model.CheckGetComponent<UiModelDataComponent>()?.SetLoadingIconFollowState(state: false);
	}

	private void InitWeaponScabbardObserver(int weaponIncId)
	{
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(weaponIncId);
		WeaponScabbardObserver = UiSceneManager.Instance.InitWeaponScabbardObserver();
		WeaponScabbardObserver.Model.CheckGetComponent<UiWeaponDataComponent>().SetWeaponData(weaponDataByIncId);
	}

	public void InitWeaponModel(int weaponIncId, int skinId)
	{
		InitWeaponObserver(weaponIncId);
		InitWeaponScabbardObserver(weaponIncId);
	}

	public void SwitchWeaponSkinModel(int weaponIncId, int skinId, bool isInShowWeapon)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (isInShowWeapon)
		{
			WeaponController.Instance.SelectedWeaponSkinChange(weaponIncId, skinId, WeaponObserver, WeaponScabbardObserver);
		}
		else if (skinId == -1)
		{
			WeaponConf value = WeaponModel.Instance.GetWeaponDataByIncId(weaponIncId).GetWeaponConfig().Value;
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(value.Models());
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
			RootViewModel.TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.ReplaceWeaponModel(weaponSkinConfig.Models());
		}
	}

	public void ShowEquipTips()
	{
		ScrollingTipsController.Instance.ShowTipsById("WeaponSkinReplaceTip");
	}

	public void TrySendPbEquipTakeOnRequest(int roleId, int skinId)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int? roleIdBySkinId = WeaponSkinModel.Instance.GetRoleIdBySkinId(skinId);
		Action action = () =>
		{
			WeaponSkinController.Instance.SendEquipSkinRequest(roleId, skinId);
		};
		if (roleIdBySkinId.HasValue)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeaponSkinReplace);
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(weaponSkinConfig.Name, (string)null);
			string name = RoleModel.Instance.GetRoleDataById(roleIdBySkinId.Value).GetName();
			confirmBoxDataNew.SetTextArgs(localTextNew, name);
			confirmBoxDataNew.FunctionMap.Add(2, action);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			action();
		}
	}
}
