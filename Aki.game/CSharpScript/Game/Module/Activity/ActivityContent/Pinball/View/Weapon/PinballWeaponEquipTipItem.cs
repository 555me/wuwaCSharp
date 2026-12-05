using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponEquipTipItem : UiPanelBase
{
	private enum EComponent
	{
		WeaponTopItem,
		WeaponAttrRootItem,
		CurEquipItem,
		EquipButtonItem,
		RoleItem,
		RoleTexture,
		RoleNameText,
		DebugIdText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponEquipTipItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponEquipTipItem CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.WeaponTopItem = new PinballWeaponTipsTopView();
					CS_0024_003C_003E8__locals13.WeaponAttrItem = new PinballWeaponAttrView();
					CS_0024_003C_003E8__locals13.EquipButtonItem = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals13.WeaponTopItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals13.WeaponAttrItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals13.EquipButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals13.GetItem(3)).GetOwner())
					});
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
				CS_0024_003C_003E8__locals13.EquipButtonItem?.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals13.OnClickEquipButton();
				});
				CS_0024_003C_003E8__locals13.EquipButtonItem.SetRedDotVisible(bVisible: false);
				((UUIItem)CS_0024_003C_003E8__locals13.GetText(7)).SetUIActive(false);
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

	private IPinballWeaponEquipTipItemData Data;

	private PinballWeaponTipsTopView WeaponTopItem;

	private PinballWeaponAttrView WeaponAttrItem;

	private ButtonItem EquipButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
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

	public void SetLockToggleShowState(bool bShow)
	{
		WeaponTopItem?.SetLockToggleShowState(bShow);
	}

	public void Refresh(IPinballWeaponEquipTipItemData data)
	{
		Data = data;
		RefreshUi();
	}

	public void RefreshUi()
	{
		if (Data != null)
		{
			PinballWeaponData weaponData = Data.WeaponData;
			WeaponTopItem?.Refresh(weaponData);
			WeaponAttrItem?.Refresh(weaponData);
			RefreshRoleItem();
			RefreshStateItem();
		}
	}

	public void RefreshLockToggleShowState()
	{
		WeaponTopItem?.RefreshLockToggleShowState();
	}

	public void RefreshRoleItem()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		int roleId = Data.WeaponData.RoleId;
		if (roleId <= 0)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (!pinballRoleConfigById.HasValue)
		{
			GetItem(4).SetUIActive(false);
			return;
		}
		GetItem(4).SetUIActive(true);
		PinballRoleConfig value = pinballRoleConfigById.Value;
		TrySetTextureByPath(value.SmallIcon, GetTexture(5));
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(PinballModel.Instance.GetRoleNameByPinballRoleConfig(pinballRoleConfigById.Value), (string)null);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "Pinball_Weapon_ArmedInfo2", new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
	}

	public void RefreshStateItem()
	{
		if (Data != null)
		{
			EPinballWeaponEquipState state = Data.State;
			EquipButtonItem?.SetUiActive(Data.ShowButton);
			if (Data.ShowButton)
			{
				string text = "";
				EquipButtonItem?.SetLocalTextNew(state switch
				{
					EPinballWeaponEquipState.CanEquip => "Pinball_Weapon_SelectInfo05", 
					EPinballWeaponEquipState.IsEquipped => "Pinball_Weapon_ArmedInfo1", 
					EPinballWeaponEquipState.CanNotEquip => "Pinball_Weapon_SelectInfo06", 
					_ => "", 
				});
				EquipButtonItem?.SetEnableClick(state == EPinballWeaponEquipState.CanEquip);
			}
		}
	}

	private void OnClickEquipButton()
	{
		if (Data != null)
		{
			Data.ConfirmDelegate?.Invoke();
		}
	}
}
