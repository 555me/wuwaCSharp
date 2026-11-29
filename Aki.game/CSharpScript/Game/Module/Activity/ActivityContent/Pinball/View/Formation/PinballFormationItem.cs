using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class PinballFormationItem : UiPanelBase
{
	private enum EComponent
	{
		RoleBtn,
		RoleItem,
		ShadowSpine,
		RoleSpine,
		TrailRoleItem,
		RoleInfoItem,
		RoleNameText,
		BdIconItem,
		RoleLevelText,
		WeaponBtn,
		WeaponTexture,
		EmptyItem,
		ClassTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballFormationItem _003C_003E4__this;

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
			PinballFormationItem pinballFormationItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballFormationItem.PinballRoleBdIconItem = new PinballRoleBdIconItem();
					UniTask val = pinballFormationItem.PinballRoleBdIconItem.CreateThenShowByActorAsync(((UActorComponent)pinballFormationItem.GetItem(7)).GetOwner());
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

	private int RoleId;

	private bool IsTrail;

	private PinballRoleBdIconItem? PinballRoleBdIconItem;

	public Action<int>? OnClickRoleBtnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRoleBtn));
		num++;
		span2[num] = (9, new Action(OnClickWeaponBtn));
		BtnBindInfo = list2;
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

	public void RefreshItem(int roleId)
	{
		RoleId = roleId;
		GetItem(11).SetUIActive(RoleId <= 0);
		RefreshRoleSpine();
		RefreshRoleInfo();
		RefreshWeaponItem();
	}

	private void RefreshRoleSpine()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (RoleId <= 0)
		{
			GetItem(1).SetUIActive(false);
			return;
		}
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(RoleId);
		if (pinballRoleConfigById.HasValue)
		{
			List<UniTask> list = new List<UniTask>();
			PinballRoleConfig value = pinballRoleConfigById.Value;
			string spineAtlasPath = value.SpineAtlasPath;
			value = pinballRoleConfigById.Value;
			list.Add(SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, GetSpine(3)));
			value = pinballRoleConfigById.Value;
			string spineAtlasPath2 = value.SpineAtlasPath;
			value = pinballRoleConfigById.Value;
			list.Add(SetSpineAssetByPath(spineAtlasPath2, value.SpineSkeletonDataPath, GetSpine(2)));
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UniTask.WhenAll(list.ToArray()), (Action)(() =>
			{
				GetItem(1).SetUIActive(true);
				GetSpine(2).SetAnimation(0, "Idle_Fight", true);
				GetSpine(3).SetAnimation(0, "Idle_Fight", true);
			})));
		}
	}

	private void RefreshRoleInfo()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		if (RoleId <= 0)
		{
			GetItem(4).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			((UUIItem)GetTexture(12)).SetUIActive(false);
			return;
		}
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(RoleId);
		if (!pinballRoleConfigById.HasValue)
		{
			return;
		}
		PinballRoleConfig value = pinballRoleConfigById.Value;
		IsTrail = value.IsTrail;
		GetItem(4).SetUIActive(IsTrail);
		GetItem(5).SetUIActive(true);
		((UUIItem)GetTexture(12)).SetUIActive(true);
		RoleConfig instance = RoleConfig.Instance;
		Nullable val;
		if (instance == null)
		{
			val = null;
		}
		else
		{
			value = pinballRoleConfigById.Value;
			val = instance.GetRoleConfig(value.RoleId);
		}
		Nullable val2 = val;
		if (val2.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(6);
			RoleInfo value2 = val2.Value;
			instance2.SetLocalTextNew(text, value2.Name);
			PinballRoleBdIconItem? pinballRoleBdIconItem = PinballRoleBdIconItem;
			if (pinballRoleBdIconItem != null)
			{
				value = pinballRoleConfigById.Value;
				pinballRoleBdIconItem.RefreshItem(value.Bd);
			}
			if (!IsTrail)
			{
				GetText(8).SetText("Lv." + PinballModel.Instance.GetRoleLevel(RoleId), true);
			}
			else
			{
				UUIText? text2 = GetText(8);
				value = pinballRoleConfigById.Value;
				text2.SetText("Lv." + value.InitLevelId, true);
			}
			PinballConfig instance3 = PinballConfig.Instance;
			value = pinballRoleConfigById.Value;
			Nullable pinballClassConfigById = instance3.GetPinballClassConfigById(value.PinballClass(0));
			ResourceSystem instance4 = ResourceSystem.Instance;
			PinballClassConfig value3 = pinballClassConfigById.Value;
			UTexture val3 = instance4.Load<UTexture>(value3.HoverBigIcon, "js_undefined");
			UActorComponent componentByClass = ((UActorComponent)GetTexture(12)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
			UActorComponent obj = ((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
			((UUITextureTransitionComponent)obj).SetStateTexture((EUISelectableSelectionState)1, val3);
			((UUITextureTransitionComponent)obj).SetStateTexture((EUISelectableSelectionState)2, val3);
			ResourceSystem instance5 = ResourceSystem.Instance;
			value3 = pinballClassConfigById.Value;
			UTexture val4 = instance5.Load<UTexture>(value3.BigIcon, "js_undefined");
			((UUITextureTransitionComponent)obj).SetStateTexture((EUISelectableSelectionState)0, val4);
		}
	}

	private void RefreshWeaponItem()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (RoleId <= 0)
		{
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
		}
		else if (IsTrail)
		{
			Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(RoleId);
			PinballConfig instance = PinballConfig.Instance;
			PinballRoleConfig value = pinballRoleConfigById.Value;
			Nullable pinballWeaponConfigById = instance.GetPinballWeaponConfigById(value.InitWeapon);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(true);
			PinballWeaponConfig value2 = pinballWeaponConfigById.Value;
			SetTextureByPath(value2.Icon, GetTexture(10));
		}
		else
		{
			PinballWeaponData roleWeapon = PinballModel.Instance.GetRoleWeapon(RoleId);
			if (roleWeapon == null || roleWeapon.Id <= 0)
			{
				((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
				return;
			}
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(true);
			SetTextureByPath(roleWeapon.Icon, GetTexture(10));
		}
	}

	private void OnClickRoleBtn()
	{
		OnClickRoleBtnCallBack?.Invoke(RoleId);
	}

	private void OnClickWeaponBtn()
	{
		PinballActivityData activityData = PinballModel.Instance.ActivityData;
		if (activityData != null)
		{
			if (IsTrail)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PinballFilterTrailClickTips");
				return;
			}
			PinballWeaponEquipViewData param = new PinballWeaponEquipViewData
			{
				ActivityData = activityData,
				RoleData = activityData.GetRoleData(RoleId)
			};
			UiManager.Instance.OpenView(EUiViewName.PinballWeaponEquipView, param);
		}
	}
}
