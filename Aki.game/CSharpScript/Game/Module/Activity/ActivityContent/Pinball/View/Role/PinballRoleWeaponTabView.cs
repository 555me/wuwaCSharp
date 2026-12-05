using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleWeaponTabView : UiTabViewBase, IPinballRoleTabViewRoleChange, IPinballRoleTabViewRefresh
{
	private enum EComponent
	{
		ActiveRootItem,
		TypeIconTexture,
		WeaponNameText,
		WeaponTypeText,
		WeaponButton,
		WeaponIconTexture,
		WeaponAttrRootItem,
		ConfirmButton,
		LockItem,
		LockConditionItem,
		LockText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleWeaponTabView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.AttrView = new PinballWeaponAttrView();
					CS_0024_003C_003E8__locals9.ConfirmButtonItem = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals9.AttrView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(6)).GetOwner()),
						CS_0024_003C_003E8__locals9.ConfirmButtonItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetButton(7)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals9.ConfirmButtonItem.SetLocalTextNew("Pinball_Weapon_SelectInfo05");
				CS_0024_003C_003E8__locals9.ConfirmButtonItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals9.OnClickConfirmButton();
				});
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

	protected IPinballRoleWeaponTabViewProxy? ViewProxy;

	protected PinballWeaponAttrView? AttrView;

	protected ButtonItem? ConfirmButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickWeaponButton));
		num++;
		span2[num] = (7, new Action(OnClickConfirmButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ViewProxy = (IPinballRoleWeaponTabViewProxy)ExtraParams;
		RefreshView();
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	public void RefreshView()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleDataBase pinballRoleDataBase = ViewProxy?.GetRoleData();
		if (pinballRoleDataBase == null)
		{
			return;
		}
		PinballWeaponData weaponData = pinballRoleDataBase.GetWeaponData();
		bool flag = weaponData != null;
		GetItem(0).SetUIActive(flag);
		GetItem(8).SetUIActive(!flag);
		GetItem(9).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			Nullable pinballWeaponConfigById = PinballConfig.Instance.GetPinballWeaponConfigById(weaponData.Id);
			PinballConfig instance = PinballConfig.Instance;
			PinballWeaponConfig value = pinballWeaponConfigById.Value;
			Nullable pinballWeaponTypeConfigById = instance.GetPinballWeaponTypeConfigById(value.Type);
			PinballWeaponType value2 = pinballWeaponTypeConfigById.Value;
			SetTextureByPath(value2.Icon2, GetTexture(1));
			value = pinballWeaponConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(5));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = pinballWeaponConfigById.Value;
			instance2.SetLocalTextNew(text, value.Name);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(3);
			value2 = pinballWeaponTypeConfigById.Value;
			instance3.SetLocalTextNew(text2, value2.Name);
			AttrView?.Refresh(weaponData);
		}
		else
		{
			Nullable pinballLevelConfigByRoleId = PinballConfig.Instance.GetPinballLevelConfigByRoleId(pinballRoleDataBase.GetId());
			if (!pinballLevelConfigByRoleId.HasValue)
			{
				return;
			}
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text3 = GetText(10);
			PinballLevelConfig value3 = pinballLevelConfigByRoleId.Value;
			instance4.SetLocalTextNew(text3, "Pinball_Character_lockedinfo", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value3.Name, (string)null)));
		}
		ConfirmButtonItem?.SetRedDotVisible(PinballModel.Instance.GetWeaponRedDot(ViewProxy.GetActivityData().Id, ViewProxy.GetRoleData().GetId()));
	}

	public void RefreshByRoleChange()
	{
		RefreshView();
	}

	private void OnClickWeaponButton()
	{
		OpenWeaponEquipView();
	}

	private void OnClickConfirmButton()
	{
		OpenWeaponEquipView();
	}

	public void OpenWeaponEquipView()
	{
		PinballRoleDataBase pinballRoleDataBase = ViewProxy?.GetRoleData();
		PinballActivityData pinballActivityData = ViewProxy?.GetActivityData();
		if (pinballRoleDataBase != null && pinballActivityData != null)
		{
			PinballWeaponEquipViewData param = new PinballWeaponEquipViewData
			{
				ActivityData = pinballActivityData,
				RoleData = pinballRoleDataBase
			};
			UiManager.Instance.OpenView(EUiViewName.PinballWeaponEquipView, param);
		}
	}
}
