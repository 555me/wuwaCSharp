using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponReplaceView : UiViewBase
{
	private enum EWeaponReplaceViewDefine
	{
		Scrollbar,
		BackButton,
		WeaponTipsItem,
		CurrentTipsItem,
		ContrastButton,
		SortItem,
		SelectableItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponReplaceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponReplaceView weaponReplaceView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (weaponReplaceView.OpenParam is RoleViewViewModel roleViewViewModel)
					{
						weaponReplaceView.ViewModel = roleViewViewModel;
						weaponReplaceView.SelectedIncId = roleViewViewModel.WeaponIncId;
						weaponReplaceView.RoleDataId = roleViewViewModel.RoleId;
						weaponReplaceView.Source = roleViewViewModel.Source;
						weaponReplaceView.SelectWeaponTipsView = new WeaponDetailTipsComponent();
						val2 = weaponReplaceView.SelectWeaponTipsView.CreateThenShowByActorAsync(((UActorComponent)weaponReplaceView.GetItem(2)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00f4;
					}
					Log.Instance.Error((ELogModule)29, (ELogAuthor)59, "WeaponReplaceView界面输入为空", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0174:
					val.GetResult();
					if (weaponReplaceView.ViewModel != null)
					{
						val2 = weaponReplaceView.ViewModel.InitRoleActor();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00f4:
					val.GetResult();
					weaponReplaceView.CurrentWeaponTipsView = new WeaponDetailTipsComponent();
					val2 = weaponReplaceView.CurrentWeaponTipsView.CreateThenShowByActorAsync(((UActorComponent)weaponReplaceView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0174;
				}
				val.GetResult();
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponReplaceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponReplaceView weaponReplaceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = weaponReplaceView.ViewModel;
					if (viewModel != null && viewModel.NeedHideOnViewPlayingCloseSequence)
					{
						weaponReplaceView.ViewModel.HideActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__25>(ref val, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponReplaceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponReplaceView weaponReplaceView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RoleViewViewModel? viewModel = weaponReplaceView.ViewModel;
					if (viewModel != null && viewModel.NeedShowOnViewPlayingStartSequence)
					{
						weaponReplaceView.ViewModel.ShowActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__24>(ref val, ref this);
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

	protected int SelectedIncId;

	protected int RoleDataId;

	protected ERoleViewSource Source;

	private WeaponDetailTipsComponent? SelectWeaponTipsView;

	private WeaponDetailTipsComponent? CurrentWeaponTipsView;

	private bool InContrast;

	protected SortEntrance<WeaponItemData>? SortComponent;

	protected LoopScrollView<WeaponReplaceMediumItemGrid, SelectablePropData>? LoopScrollView;

	protected List<WeaponItemData>? ItemDataList;

	private RoleViewViewModel? ViewModel;

	public WeaponReplaceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(BackClick));
		num++;
		span2[num] = (4, new Action(ContrastClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		LoopScrollView = new LoopScrollView<WeaponReplaceMediumItemGrid, SelectablePropData>(GetLoopScrollViewComponent(0), gridActor, InitSelectableItem);
		SelectWeaponTipsView.SetReplaceFunction(ReplaceWeapon);
		SelectWeaponTipsView.SetCultureFunction(OpenWeaponRootView);
		SelectWeaponTipsView.SetCanShowEquip(canShowEquip: true);
		CurrentWeaponTipsView.SetCanShowEquip(canShowEquip: true);
		CurrentWeaponTipsView.SetCanShowLock(canShowLock: false);
		SortComponent = new SortEntrance<WeaponItemData>(GetItem(5), UpdateList);
	}

	private SelectablePropData UpdateSelectableItemData(int gridIndex)
	{
		return SelectablePropDataUtil.GetSelectablePropData(ItemDataList[gridIndex]);
	}

	private WeaponReplaceMediumItemGrid InitSelectableItem()
	{
		WeaponReplaceMediumItemGrid weaponReplaceMediumItemGrid = new WeaponReplaceMediumItemGrid();
		weaponReplaceMediumItemGrid.Source = Source;
		weaponReplaceMediumItemGrid.RoleId = RoleDataId;
		weaponReplaceMediumItemGrid.BindOnExtendToggleStateChanged(ToggleFunction);
		weaponReplaceMediumItemGrid.BindOnCanExecuteChange(CanExecuteChange);
		return weaponReplaceMediumItemGrid;
	}

	private void ToggleFunction(MediumItemGridExtendCallback parameters)
	{
		int incId = (parameters.Data as SelectablePropData).IncId;
		SelectedWeaponHandle(incId);
	}

	private bool CanExecuteChange(object data, bool isForceSelected, EToggleState _)
	{
		SelectablePropData selectablePropData = data as SelectablePropData;
		return SelectedIncId != selectablePropData.IncId;
	}

	protected void UpdateList(List<WeaponItemData> list, bool _1, EFilterSortType _2)
	{
		LoopScrollView.DeselectCurrentGridProxy(fireEvent: true);
		LoopScrollView.ReloadProxyData(UpdateSelectableItemData, list.Count, cacheData: false);
		if (list.Count > 0 && !IsShow)
		{
			LoopScrollView.ScrollToGridIndex(0);
			LoopScrollView.SelectGridProxy(0, fireEvent: true);
			WeaponItemData weaponItemData = list[0];
			SelectedWeaponHandle(weaponItemData.GetUniqueId());
		}
	}

	private void OpenWeaponRootView(int incId)
	{
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(weaponDataByIncId.GetRoleId());
		WeaponRootViewParam param = new WeaponRootViewParam
		{
			WeaponIncId = incId,
			WeaponSkinId = skinIdByRoleId,
			IsFromRoleRootView = true
		};
		WeaponController.Instance.RoleFadeIn(UiSceneManager.Instance.GetRoleSystemRoleActor());
		UiManager.Instance.OpenView(EUiViewName.WeaponRootView, param);
	}

	private void ReplaceWeapon(int incId)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(RoleDataId);
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		int roleId = weaponDataByRoleDataId.GetRoleId();
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (SceneTeamModel.Instance.GetCurrentTeamItem?.GetConfigId == roleId && baseTagComponent != null && ((EntityComponent)baseTagComponent).Valid && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.系统状态标识.tag禁止数值武器切换"]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TagCantSwitchWeapon");
		}
		else if (weaponDataByIncId.HasRole())
		{
			WeaponConfig instance = WeaponConfig.Instance;
			WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
			string weaponName = instance.GetWeaponName(value.WeaponName);
			string name = RoleModel.Instance.GetRoleDataById(weaponDataByIncId.GetRoleId()).GetName();
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeaponEquipmentTip);
			Action value2 = () =>
			{
				WeaponController.Instance.SendPbEquipTakeOnRequest(roleId, (EquipPos)0, incId);
			};
			confirmBoxDataNew.SetTextArgs(weaponName, name);
			confirmBoxDataNew.FunctionMap.Add(2, value2);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			WeaponController.Instance.SendPbEquipTakeOnRequest(roleId, (EquipPos)0, incId);
		}
	}

	protected void SetContrast()
	{
		InContrast = !InContrast;
		if (CurrentWeaponTipsView != null)
		{
			bool inContrast = InContrast;
			SetWeaponTipsRootItemState(inContrast);
			if (inContrast)
			{
				UpdateCurrentTips();
			}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.WeaponReplaceView);
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(SelectedIncId);
		if (weaponDataByIncId != null)
		{
			Nullable weaponConfig = weaponDataByIncId.GetWeaponConfig();
			WeaponModel instance = WeaponModel.Instance;
			WeaponConf value = weaponConfig.Value;
			ItemDataList = instance.GetWeaponListFromReplace(value.WeaponType);
			SortComponent.UpdateData(EFilterSortGroupId.UseWayWeaponResonanceAndReplace, ItemDataList);
			SelectedIncId = 0;
			SelectedWeaponHandle(weaponDataByIncId.GetIncId().Value, bFireEvent: true);
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__24))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__25))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		RestoreOriginalWeapon();
		SelectWeaponTipsView.Destroy();
		CurrentWeaponTipsView.Destroy();
		SortComponent.Destroy();
	}

	protected override void OnHandleLoadScene()
	{
		ViewModel.HandleLoadScene(() =>
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Weapon, reLoop: true);
		});
	}

	protected override void OnHandleReleaseScene()
	{
		ViewModel.HandleReleaseScene();
	}

	private void RestoreOriginalWeapon()
	{
		try
		{
			int roleId = RoleModel.Instance.GetRoleDataById(RoleDataId).GetRoleId();
			WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId);
			int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(roleId);
			(ViewModel?.TsUiSceneRoleActor?.Model)?.CheckGetComponent<UiRoleWeaponComponent>()?.SetWeaponByWeaponData(weaponDataByRoleDataId, skinIdByRoleId);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)29, (ELogAuthor)89, "还原角色武器失败", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	protected override void OnAfterHide()
	{
		if (InContrast)
		{
			SetContrast();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.EquipWeapon, (Action)EquipWeaponEvent);
		EventSystem.Instance.Add(EEventName.OnItemLock, (Delegate)new Action<int, bool>(WeaponTipsLockEvent));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EquipWeapon, (Action)EquipWeaponEvent);
		EventSystem.Instance.Remove(EEventName.OnItemLock, (Delegate)new Action<int, bool>(WeaponTipsLockEvent));
	}

	private void EquipWeaponEvent()
	{
		UpdateCurrentTips();
		UpdateSelectedTips(SelectedIncId);
		RefreshPropItem();
	}

	private void WeaponTipsLockEvent(int incId, bool isLock)
	{
		if (CurrentWeaponTipsView.GetWeaponIncId() == incId)
		{
			CurrentWeaponTipsView.UpdateWeaponLock(isLock);
		}
		if (SelectWeaponTipsView.GetWeaponIncId() == incId)
		{
			SelectWeaponTipsView.UpdateWeaponLock(isLock);
		}
		RefreshPropItem();
	}

	protected void RefreshPropItem()
	{
		LoopScrollView.RefreshAllGridProxies();
	}

	protected void SetWeaponTipsRootItemState(bool state)
	{
		UiViewSequence.StopSequenceByKey("TipStart");
		UiViewSequence.StopSequenceByKey("TipClose");
		string sequenceName = (state ? "TipStart" : "TipClose");
		UiViewSequence.PlaySequence(sequenceName);
	}

	protected void SelectedWeaponHandle(int incId, bool bFireEvent = false)
	{
		if (SelectedIncId == incId)
		{
			return;
		}
		if (InventoryModel.Instance.GetWeaponItemData(incId) == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "选中武器失败，背包不存在该武器", new ReadOnlySpan<(string, object)>(("incId", (object)incId)));
			return;
		}
		UpdateSelectedTips(incId);
		int weaponItemIndex = GetWeaponItemIndex(incId);
		if (weaponItemIndex >= 0)
		{
			LoopScrollView.SelectGridProxy(weaponItemIndex, bFireEvent);
			SelectedIncId = incId;
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
			int weaponSkinId = -1;
			if (weaponDataByIncId.GetRoleId() == RoleDataId)
			{
				weaponSkinId = WeaponSkinModel.Instance.GetSkinIdByRoleId(RoleDataId);
			}
			ViewModel.TsUiSceneRoleActor.Model?.CheckGetComponent<UiRoleWeaponComponent>()?.SetWeaponByWeaponData(weaponDataByIncId, weaponSkinId);
		}
	}

	protected void UpdateSelectedTips(int incId)
	{
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		SelectWeaponTipsView.UpdateComponent(weaponDataByIncId);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleDataId);
		SelectWeaponTipsView.UpdateEquip(roleDataById.GetRoleId());
	}

	protected void UpdateCurrentTips()
	{
		WeaponInstance weaponData = WeaponModel.Instance.GetWeaponDataByRoleDataId(RoleDataId) as WeaponInstance;
		CurrentWeaponTipsView.UpdateComponent(weaponData);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleDataId);
		CurrentWeaponTipsView.UpdateEquip(roleDataById.GetRoleId());
	}

	protected int GetWeaponItemIndex(int incId)
	{
		for (int i = 0; i < ItemDataList.Count; i++)
		{
			if (ItemDataList[i].GetUniqueId() == incId)
			{
				return i;
			}
		}
		return -1;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1 || !int.TryParse(configParams[0], out var result))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "武器替换界面聚焦引导ExtraParam参数配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		int? num = null;
		for (int i = 0; i < ItemDataList.Count; i++)
		{
			SelectablePropData selectablePropData = SelectablePropDataUtil.GetSelectablePropData(ItemDataList[i]);
			if (selectablePropData.ItemId == result)
			{
				num = i;
				if (selectablePropData.RoleId != RoleDataId)
				{
					break;
				}
			}
		}
		if (LoopScrollView.StartGridIndex != -1)
		{
			LoopScrollView.ScrollToGridIndex(num.Value);
		}
		UUIItem grid = LoopScrollView.GetGrid(num.Value);
		if (grid == null || !num.HasValue)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "武器替换界面聚焦引导ExtraParam参数配置错误, 找不到道具", new ReadOnlySpan<(string, object)>(("itemId", (object)result)));
			return null;
		}
		return new UUIItem[2] { grid, grid };
	}

	private void BackClick()
	{
		CloseMe();
	}

	private void ContrastClick()
	{
		SetContrast();
	}
}
