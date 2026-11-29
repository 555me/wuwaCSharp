using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleWeaponTabView : UiTabViewBase
{
	private enum ERoleWeaponTabViewDefine
	{
		WeaponDetailTipsItem,
		EquipRootItem,
		SkinBtn,
		SkinRedDot,
		ItemWarning
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitEquipItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleWeaponTabView roleWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleWeaponTabView.EquipItem = new CommonEquippedItem();
					UniTask val = roleWeaponTabView.EquipItem.CreateThenShowByActorAsync(((UActorComponent)roleWeaponTabView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitEquipItem_003Ed__7>(ref val2, ref this);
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
	private struct _003CInitWarningItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleWeaponTabView roleWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleWeaponTabView.WarningItem = new CommonWarningItem();
					UniTask val = roleWeaponTabView.WarningItem.CreateByActorAsync(((UActorComponent)roleWeaponTabView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWarningItem_003Ed__8>(ref val2, ref this);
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
	private struct _003CInitWeaponDetailTips_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleWeaponTabView roleWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = roleWeaponTabView.GetItem(0);
					roleWeaponTabView.WeaponDetailTipsComponent = new WeaponDetailTipsComponent();
					UniTask val = roleWeaponTabView.WeaponDetailTipsComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWeaponDetailTips_003Ed__6>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleWeaponTabView roleWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				roleWeaponTabView.RoleViewAgent = roleWeaponTabView.ExtraParams as RoleViewAgent;
				if (roleWeaponTabView.RoleViewAgent != null)
				{
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						roleWeaponTabView.InitWeaponDetailTips(),
						roleWeaponTabView.InitEquipItem(),
						roleWeaponTabView.InitWarningItem()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00dd;
				}
				Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleWeaponTabView")));
				goto end_IL_000e;
				IL_00dd:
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

	private RoleViewAgent? RoleViewAgent;

	private WeaponDetailTipsComponent? WeaponDetailTipsComponent;

	private CommonEquippedItem? EquipItem;

	private CommonWarningItem? WarningItem;

	private bool HasUpdateRole;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnSkinClick)) };
	}

	[AsyncStateMachine(typeof(_003CInitWeaponDetailTips_003Ed__6))]
	private UniTask InitWeaponDetailTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWeaponDetailTips_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWeaponDetailTips_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitEquipItem_003Ed__7))]
	private UniTask InitEquipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitEquipItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitEquipItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWarningItem_003Ed__8))]
	private UniTask InitWarningItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWarningItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWarningItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnStart()
	{
		WeaponDetailTipsComponent.SetCanShowEquip();
		WeaponDetailTipsComponent.SetReplaceFunction(ReplaceClick);
		WeaponDetailTipsComponent.SetCultureFunction(CultureClick);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.OnItemLock, ItemLockEvent);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, UpdateWeaponEvent);
		EventSystem.Instance.Add(EEventName.ResetRoleFlag, (Action)ResetRoleFlag);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnItemLock, (Delegate)new Action<int, bool>(ItemLockEvent));
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(UpdateWeaponEvent));
		EventSystem.Instance.Remove(EEventName.ResetRoleFlag, (Action)ResetRoleFlag);
	}

	private void ResetRoleFlag()
	{
		HasUpdateRole = false;
	}

	protected override void OnBeforeShow()
	{
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
		if (HasUpdateRole)
		{
			PlayMontageStart(reLoop: true);
			HasUpdateRole = false;
		}
		else
		{
			PlayMontageStart();
		}
		RefreshWeaponDetailTipsComponent();
	}

	protected override void OnBeforeDestroy()
	{
		if (WeaponDetailTipsComponent != null)
		{
			WeaponDetailTipsComponent.Destroy();
			WeaponDetailTipsComponent = null;
		}
	}

	private void ReplaceClick(int incId)
	{
		RoleViewViewModel roleViewViewModel = new RoleViewViewModel(RoleViewAgent.GetCurSelectRoleId(), isNeedLoadRole: false, RoleViewAgent.Source);
		roleViewViewModel.WeaponIncId = incId;
		RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.WeaponReplaceView, roleViewViewModel);
	}

	private void CultureClick(int incId)
	{
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId != null)
		{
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
	}

	private void ItemLockEvent(int uniqueId, bool bLock)
	{
		WeaponDetailTipsComponent.UpdateWeaponLock(bLock);
	}

	private void UpdateWeaponEvent(int i)
	{
		HasUpdateRole = true;
		PlayMontageStart(reLoop: true);
		RefreshWeaponDetailTipsComponent();
	}

	protected void PlayMontageStart(bool reLoop = false)
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Weapon, reLoop);
	}

	private void RefreshWeaponDetailTipsComponent()
	{
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData != null)
		{
			WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(curSelectRoleData.GetDataId());
			if (weaponDataByRoleDataId == null)
			{
				Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleWeaponTabView获取不到武器数据", new ReadOnlySpan<(string, object)>(("roleId", (object)curSelectRoleData.GetDataId())));
				return;
			}
			WeaponDetailTipsComponent.UpdateComponent(weaponDataByRoleDataId);
			bool flag = WeaponModel.Instance.RedDotWeaponBreachCondition(curSelectRoleData.GetDataId());
			bool flag2 = WeaponModel.Instance.RedDotWeaponResonanceConditionByRole(curSelectRoleData.GetDataId());
			WeaponDetailTipsComponent.UpdateWeaponBreachRedDot(flag | flag2);
			RefreshEquipItem();
			RefreshSkinBtn();
			RefreshRedDot();
			RefreshWarningItem();
		}
	}

	private void RefreshEquipItem()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleViewAgent.GetRoleSystemUiParams().SwitchSkin)
		{
			EquipItem?.SetIconRootItemState(state: false);
			return;
		}
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData != null)
		{
			int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(curSelectRoleData.GetDataId());
			if (skinIdByRoleId == -1)
			{
				EquipItem?.SetIconRootItemState(state: false);
				return;
			}
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinIdByRoleId);
			EquipItem?.SetEquipIcon(weaponSkinConfig.IconSmall);
			EquipItem.SetEquipText("WeaponTipsRoleText", new TableTextArgNew(weaponSkinConfig.Name));
			EquipItem?.SetIconRootItemState(state: true);
		}
	}

	private void RefreshSkinBtn()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleViewAgent.GetRoleSystemUiParams().SwitchSkin)
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
		if (curSelectRoleData == null || curSelectRoleData.IsTrialRole())
		{
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			UUIButtonComponent? button3 = GetButton(2);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void RefreshRedDot()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (RoleViewAgent.GetRoleSystemUiParams().SwitchSkin)
		{
			RoleDataBase curSelectRoleData = RoleViewAgent.GetCurSelectRoleData();
			if (curSelectRoleData == null)
			{
				return;
			}
			WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(curSelectRoleData.GetDataId());
			if (weaponDataByRoleDataId != null)
			{
				WeaponConf value = weaponDataByRoleDataId.GetWeaponConfig().Value;
				int weaponType = value.WeaponType;
				bool uIActive = WeaponSkinModel.Instance.HasWeaponSkinRedDot(weaponType);
				UUIItem? item = GetItem(3);
				if (item != null)
				{
					item.SetUIActive(uIActive);
				}
			}
		}
		else
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private void RefreshWarningItem()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (RoleViewAgent.Source == ERoleViewSource.WheelTower)
		{
			int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
			IConflictInfo conflictInfo = WheelTowerModel.Instance.CheckConflict(curSelectRoleId);
			if (conflictInfo != null && conflictInfo.WeaponConflict)
			{
				WarningItem?.SetUiActive(visibility: true);
				int conflictWeaponRoleId = WheelTowerModel.Instance.GetConflictWeaponRoleId(curSelectRoleId);
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(conflictWeaponRoleId);
				CommonWarningItem? warningItem = WarningItem;
				RoleInfo value;
				if (warningItem != null)
				{
					value = roleConfig.Value;
					warningItem.SetWarningIcon(value.Card);
				}
				TextConfig instance = TextConfig.Instance;
				value = roleConfig.Value;
				string multiTextByKey = instance.GetMultiTextByKey(value.Name);
				WarningItem?.SetLocalTextNew("WheelTower_Conflict_Warning_Tip", multiTextByKey);
				return;
			}
		}
		WarningItem?.SetUiActive(visibility: false);
	}

	private void OnSkinClick()
	{
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		SkinController.Instance.SkipToSkinView(curSelectRoleId, EUiTabViewName.WeaponSkinTabView, needLoadRole: false);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return WeaponDetailTipsComponent.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
