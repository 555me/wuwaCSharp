using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectWeaponRecommendItem : UiPanelBase
{
	private enum EComponentType
	{
		BtnSwitch,
		PanelWeaponType,
		IconWeaponType,
		WeaponItem,
		TxtWeaponName,
		TxtGoalLevel,
		PanelRight,
		BtnJump,
		BtnPerfectJump,
		PanelSubLayout,
		PanelSubItem,
		PanelRecommendSwitch,
		BtnCall
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitButtonItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectWeaponRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectWeaponRecommendItem roleDevelopProjectWeaponRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0134;
					}
					roleDevelopProjectWeaponRecommendItem.BtnJumpItem = new ButtonItem();
					val2 = roleDevelopProjectWeaponRecommendItem.BtnJumpItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponRecommendItem.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__12>(ref val, ref this);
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
				roleDevelopProjectWeaponRecommendItem.BtnJumpItem.SetLocalTextNew("RoleProject_Button04");
				roleDevelopProjectWeaponRecommendItem.BtnJumpItem.SetFunction(roleDevelopProjectWeaponRecommendItem.OnClickWeaponJump);
				roleDevelopProjectWeaponRecommendItem.BtnPerfectJumpItem = new ButtonItem();
				val2 = roleDevelopProjectWeaponRecommendItem.BtnPerfectJumpItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponRecommendItem.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0134;
				IL_0134:
				val.GetResult();
				roleDevelopProjectWeaponRecommendItem.BtnPerfectJumpItem.SetLocalTextNew("RoleProject_Button04");
				roleDevelopProjectWeaponRecommendItem.BtnPerfectJumpItem.SetFunction(roleDevelopProjectWeaponRecommendItem.OnClickWeaponJump);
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

		public RoleDevelopProjectWeaponRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectWeaponRecommendItem roleDevelopProjectWeaponRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectWeaponRecommendItem.InitWeaponItemGrid();
					roleDevelopProjectWeaponRecommendItem.InitLayout();
					UniTask val = roleDevelopProjectWeaponRecommendItem.InitButtonItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private readonly List<ERoleDevelopLogSubPage> WeaponRecommendLogSubPageList;

	private RoleDevelopData? Data;

	private SmallItemGrid WeaponItemGrid;

	private ButtonItem BtnJumpItem;

	private ButtonItem BtnPerfectJumpItem;

	private GenericLayout<RoleDevelopProjectWeaponRecommendListItem, RoleDevelopProjectWeaponRecommendListItemData> ItemLayout;

	private Action? OnClickSwitchCallback;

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSwitch));
		num++;
		span2[num] = (12, new Action(OnClickCall));
		BtnBindInfo = list2;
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

	private void InitWeaponItemGrid()
	{
		WeaponItemGrid = new SmallItemGrid();
		WeaponItemGrid.Initialize(((UActorComponent)GetItem(3)).GetOwner());
		WeaponItemGrid.BindOnExtendToggleClicked(OnClickWeaponItemGrid);
		WeaponItemGrid.BindOnCanExecuteChange(OnCanExecuteWeaponItemGridChange);
	}

	private void InitLayout()
	{
		ItemLayout = new GenericLayout<RoleDevelopProjectWeaponRecommendListItem, RoleDevelopProjectWeaponRecommendListItemData>((UUILayoutBase)(object)GetVerticalLayout(9), CreateItem);
	}

	[AsyncStateMachine(typeof(_003CInitButtonItem_003Ed__12))]
	private UniTask InitButtonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshByData(RoleDevelopData data)
	{
		Data = data;
		RefreshSwitchButton();
		RefreshWeaponView();
		RefreshLayout();
	}

	private void RefreshSwitchButton()
	{
		if (Data == null)
		{
			return;
		}
		bool uIActive = false;
		int id = Data.GetId();
		if (!RoleModel.Instance.IsRoleOwned(id))
		{
			if (!RoleDevelopUtil.IsAnyProspectRole(id))
			{
				uIActive = true;
			}
		}
		else
		{
			WeaponInstance weaponInstance = Data.GetDevelopRoleData().GetWeaponInstance();
			uIActive = weaponInstance != null && WeaponModel.Instance.IsWeaponHighQuality(weaponInstance);
		}
		GetItem(11).SetUIActive(uIActive);
	}

	private void RefreshWeaponView()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), developRoleData.GetWeaponName());
		if (!RoleModel.Instance.IsRoleOwned(Data.GetId()))
		{
			int weaponType = Data.GetProjectData().GetWeaponType();
			Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(weaponType);
			SmallItemGrid weaponItemGrid = WeaponItemGrid;
			RoleDevWeaponItem value = roleDevWeaponItemConfig.Value;
			weaponItemGrid.SetIconByPath(value.WeaponTypeIcon);
			WeaponItemGrid.SetBottomTextVisible(bVisible: false);
			WeaponItemGrid.SetWeaponResonanceLevel(null);
			WeaponItemGrid.SetQuality();
			((UUIItem)GetText(5)).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
			int itemId = weaponInstance.GetItemId();
			if (WeaponModel.Instance.IsWeaponHighQuality(weaponInstance))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Tips01");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_Tips08");
			}
			WeaponSmallItemGrid parameters = new WeaponSmallItemGrid
			{
				ItemConfigId = itemId,
				Level = weaponInstance.GetLevel(),
				ResonanceLevel = weaponInstance.GetResonanceLevel(),
				Data = Data
			};
			WeaponItemGrid.Apply(parameters);
			GetItem(6).SetUIActive(true);
			List<int> hotWeaponGachaIds = RoleDevelopUtil.GetHotWeaponGachaIds(itemId, checkValid: true);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(hotWeaponGachaIds.Count > 0);
		}
		BtnJumpItem.SetUiActive(visibility: true);
		BtnPerfectJumpItem.SetUiActive(visibility: false);
	}

	private void RefreshLayout()
	{
		if (Data == null)
		{
			ItemLayout.RefreshByData(new List<RoleDevelopProjectWeaponRecommendListItemData>());
			return;
		}
		int id = Data.GetId();
		int[] weaponRecommendListConfig = RoleDevConfig.Instance.GetWeaponRecommendListConfig(id);
		if (weaponRecommendListConfig == null)
		{
			ItemLayout.RefreshByData(new List<RoleDevelopProjectWeaponRecommendListItemData>());
			return;
		}
		List<RoleDevelopProjectWeaponRecommendListItemData> list = new List<RoleDevelopProjectWeaponRecommendListItemData>();
		for (int i = 0; i < weaponRecommendListConfig.Length; i++)
		{
			int recommendWeaponId = weaponRecommendListConfig[i];
			RoleDevelopProjectWeaponRecommendListItemData roleDevelopProjectWeaponRecommendListItemData = new RoleDevelopProjectWeaponRecommendListItemData
			{
				DevelopRoleId = id,
				RecommendWeaponId = recommendWeaponId
			};
			if (i < WeaponRecommendLogSubPageList.Count)
			{
				ERoleDevelopLogSubPage value = WeaponRecommendLogSubPageList[i];
				roleDevelopProjectWeaponRecommendListItemData.LogRoleId = id;
				roleDevelopProjectWeaponRecommendListItemData.LogMainPage = ERoleDevelopCategoryType.Weapon;
				roleDevelopProjectWeaponRecommendListItemData.LogSubPage = value;
			}
			list.Add(roleDevelopProjectWeaponRecommendListItemData);
		}
		ItemLayout.RefreshByData(list);
	}

	public void SetClickSwitchCallback(Action callback)
	{
		OnClickSwitchCallback = callback;
	}

	private void OnClickSwitch()
	{
		OnClickSwitchCallback?.Invoke();
	}

	private void OnClickCall()
	{
		if (Data == null || !RoleModel.Instance.IsRoleOwned(Data.GetId()))
		{
			return;
		}
		WeaponInstance weaponInstance = Data.GetDevelopRoleData().GetWeaponInstance();
		if (weaponInstance != null)
		{
			List<int> hotWeaponGachaIds = RoleDevelopUtil.GetHotWeaponGachaIds(weaponInstance.GetItemId(), checkValid: true);
			if (hotWeaponGachaIds.Count > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.GachaMainView, hotWeaponGachaIds[0]);
			}
		}
	}

	private bool OnCanExecuteWeaponItemGridChange(object? data, bool isForceSelected, EToggleState state)
	{
		return false;
	}

	private void OnClickWeaponItemGrid(MediumItemGridExtendCallback callback)
	{
		if (Data == null)
		{
			return;
		}
		WeaponInstance weaponInstance = Data.GetDevelopRoleData().GetWeaponInstance();
		if (weaponInstance != null)
		{
			int valueOrDefault = weaponInstance.GetIncId().GetValueOrDefault();
			int itemId = weaponInstance.GetItemId();
			if (valueOrDefault > 0)
			{
				ItemController.Instance.OpenItemTipsByItemUid(valueOrDefault, itemId);
			}
			else
			{
				ItemController.Instance.OpenItemTipsByItemId(itemId);
			}
		}
	}

	private void OnClickWeaponJump(int value)
	{
		if (Data != null)
		{
			WeaponInstance weaponInstance = Data.GetDevelopRoleData().GetWeaponInstance();
			if (weaponInstance != null)
			{
				int? incId = weaponInstance.GetIncId();
				RoleDevelopUtil.OpenWeaponReplaceView(Data.GetId(), incId.GetValueOrDefault());
				RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Weapon, ERoleDevelopLogSubPage.WeaponDevelopReplace);
			}
		}
	}

	private RoleDevelopProjectWeaponRecommendListItem CreateItem()
	{
		return new RoleDevelopProjectWeaponRecommendListItem();
	}

	public RoleDevelopProjectWeaponRecommendItem()
	{
		int num = 3;
		List<ERoleDevelopLogSubPage> list = new List<ERoleDevelopLogSubPage>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ERoleDevelopLogSubPage> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = ERoleDevelopLogSubPage.WeaponDevelopEquip1;
		num2++;
		span[num2] = ERoleDevelopLogSubPage.WeaponDevelopEquip2;
		span[num2 + 1] = ERoleDevelopLogSubPage.WeaponDevelopEquip3;
		WeaponRecommendLogSubPageList = list;
		base._002Ector();
	}
}
