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

public class RoleDevelopProjectWeaponDevItem : UiPanelBase
{
	private enum EComponentType
	{
		PanelSwitch,
		BtnSwitch,
		PanelWeaponType,
		IconWeaponType,
		WeaponItem,
		TxtWeaponName,
		TxtGoalLevel,
		BtnJump,
		BtnPerfectJump,
		PanelDetailLayout,
		PanelDetailItem,
		BtnCall,
		RightItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitButtonItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopProjectWeaponDevItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopProjectWeaponDevItem roleDevelopProjectWeaponDevItem = _003C_003E4__this;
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
						goto IL_0108;
					}
					roleDevelopProjectWeaponDevItem.NormalButtonItem = new ButtonItem();
					val2 = roleDevelopProjectWeaponDevItem.NormalButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponDevItem.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__11>(ref val, ref this);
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
				roleDevelopProjectWeaponDevItem.HighLightButtonItem = new ButtonItem();
				val2 = roleDevelopProjectWeaponDevItem.HighLightButtonItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopProjectWeaponDevItem.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtonItem_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
				val.GetResult();
				roleDevelopProjectWeaponDevItem.NormalButtonItem.SetFunction(roleDevelopProjectWeaponDevItem.OnClickWeaponJump);
				roleDevelopProjectWeaponDevItem.HighLightButtonItem.SetFunction(roleDevelopProjectWeaponDevItem.OnClickWeaponJump);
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

		public RoleDevelopProjectWeaponDevItem _003C_003E4__this;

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
			RoleDevelopProjectWeaponDevItem roleDevelopProjectWeaponDevItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopProjectWeaponDevItem.InitWeaponItemGrid();
					roleDevelopProjectWeaponDevItem.InitLayout();
					UniTask val = roleDevelopProjectWeaponDevItem.InitButtonItem();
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

	private readonly Dictionary<EItemMaterialType, ERoleDevelopLogSubPage> WeaponDevelopMaterialTypeToLogSubPageMap = new Dictionary<EItemMaterialType, ERoleDevelopLogSubPage>
	{
		{
			EItemMaterialType.WeaponExp,
			ERoleDevelopLogSubPage.WeaponDevelopExpMaterial
		},
		{
			EItemMaterialType.WeaponSkill,
			ERoleDevelopLogSubPage.WeaponDevelopWeaponAndSkillMaterial1
		},
		{
			EItemMaterialType.Drop,
			ERoleDevelopLogSubPage.WeaponDevelopWeaponAndSkillMaterial2
		}
	};

	private RoleDevelopData? Data;

	private Action? OnClickSwitchCallback;

	private SmallItemGrid WeaponItemGrid;

	private GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData> ItemLayout;

	private ButtonItem NormalButtonItem;

	private ButtonItem HighLightButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickSwitch));
		num++;
		span2[num] = (11, new Action(OnClickCall));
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
		WeaponItemGrid.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		WeaponItemGrid.BindOnExtendToggleClicked(OnClickWeaponItemGrid);
		WeaponItemGrid.BindOnCanExecuteChange(OnCanExecuteWeaponItemGridChange);
	}

	[AsyncStateMachine(typeof(_003CInitButtonItem_003Ed__11))]
	private UniTask InitButtonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtonItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtonItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLayout()
	{
		ItemLayout = new GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData>((UUILayoutBase)(object)GetVerticalLayout(9), CreateItem);
	}

	public void RefreshByData(RoleDevelopData data)
	{
		Data = data;
		RefreshWeaponView();
		RefreshLayout();
	}

	public void RefreshWeaponView()
	{
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		RoleDevelopProjectBaseData projectData = Data.GetProjectData();
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		SmallItemGrid weaponItemGrid = WeaponItemGrid;
		int weaponLevel = developRoleData.GetWeaponLevel();
		UUIText text = GetText(6);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), developRoleData.GetWeaponName());
		weaponItemGrid.SetToggleInteractive(weaponInstance != null);
		GetItem(12).SetUIActive(weaponInstance != null);
		if (weaponInstance != null)
		{
			WeaponSmallItemGrid parameters = new WeaponSmallItemGrid
			{
				ItemConfigId = weaponInstance.GetItemId(),
				Level = weaponLevel,
				ResonanceLevel = weaponInstance.GetResonanceLevel(),
				Data = Data
			};
			weaponItemGrid.Apply(parameters);
			bool uIActive = WeaponModel.Instance.IsWeaponHighQuality(weaponInstance);
			GetItem(0).SetUIActive(uIActive);
			List<int> hotWeaponGachaIds = RoleDevelopUtil.GetHotWeaponGachaIds(weaponInstance.GetItemId(), checkValid: true);
			((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(hotWeaponGachaIds.Count > 0);
			bool flag = weaponLevel >= developRoleData.GetWeaponTargetLevel();
			bool flag2 = weaponLevel >= weaponInstance.GetMaxLevel();
			string textId = ((flag | flag2) ? "RoleProject_Button02" : "RoleProject_Button01");
			NormalButtonItem.SetLocalTextNew(textId);
			HighLightButtonItem.SetLocalTextNew(textId);
			if (flag | flag2)
			{
				NormalButtonItem.SetUiActive(visibility: true);
				HighLightButtonItem.SetUiActive(visibility: false);
			}
			else
			{
				List<RoleDevelopNeedItem> weaponUpgradeNeedItems = projectData.GetWeaponUpgradeNeedItems();
				List<RoleDevelopNeedItem> weaponBreachNeedItems = projectData.GetWeaponBreachNeedItems();
				bool flag3 = RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(weaponUpgradeNeedItems) && RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(weaponBreachNeedItems);
				NormalButtonItem.SetUiActive(!flag3);
				HighLightButtonItem.SetUiActive(flag3);
			}
			if (flag && !flag2)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_Tips04");
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_TargetLevel", new int[1] { developRoleData.GetWeaponTargetLevel() });
			}
			((UUIItem)text).SetUIActive(!flag2);
		}
		else
		{
			int weaponType = Data.GetProjectData().GetWeaponType();
			Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(weaponType);
			RoleDevWeaponItem value = roleDevWeaponItemConfig.Value;
			weaponItemGrid.SetIconByPath(value.WeaponTypeIcon);
			weaponItemGrid.SetBottomTextVisible(bVisible: false);
			weaponItemGrid.SetWeaponResonanceLevel(null);
			weaponItemGrid.SetQuality();
			((UUIItem)text).SetUIActive(false);
			bool flag4 = RoleDevelopUtil.IsAnyProspectRole(Data.GetId());
			GetItem(0).SetUIActive(!flag4);
		}
	}

	public void RefreshLayout()
	{
		if (Data == null)
		{
			return;
		}
		int id = Data.GetId();
		List<RoleDevelopProjectMaterialItemData> weaponDevelopProjectViewItems = Data.GetProjectData().GetWeaponDevelopProjectViewItems();
		foreach (RoleDevelopProjectMaterialItemData item in weaponDevelopProjectViewItems)
		{
			if (WeaponDevelopMaterialTypeToLogSubPageMap.TryGetValue(item.GroupItem.Type, out var value))
			{
				item.LogSubPage = value;
				item.LogRoleId = id;
				item.LogMainPage = ERoleDevelopCategoryType.Weapon;
			}
		}
		ItemLayout.RefreshByData(weaponDevelopProjectViewItems);
	}

	public void OnCommonItemCountAnyChange(int configId)
	{
		RefreshWeaponView();
		ItemLayout.RefreshWithoutDataSync();
	}

	public void SetClickSwitchCallback(Action callback)
	{
		OnClickSwitchCallback = callback;
	}

	private void OnClickSwitch()
	{
		OnClickSwitchCallback?.Invoke();
		if (Data != null)
		{
			RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Weapon, ERoleDevelopLogSubPage.WeaponDevelopViewRecommendedWeapons);
		}
	}

	private void OnClickCall()
	{
		if (Data == null)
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

	private RoleDevelopProjectMaterialItem CreateItem()
	{
		return new RoleDevelopProjectMaterialItem();
	}

	private bool OnCanExecuteWeaponItemGridChange(object? data, bool isForceSelected, EToggleState state)
	{
		return false;
	}

	private void OnClickWeaponItemGrid(MediumItemGridExtendCallback callbackParameter)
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
				int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(weaponInstance.GetRoleId());
				WeaponRootViewParam param = new WeaponRootViewParam
				{
					WeaponIncId = weaponInstance.GetIncId().GetValueOrDefault(),
					WeaponSkinId = skinIdByRoleId,
					IsFromRoleRootView = false
				};
				UiManager.Instance.OpenView(EUiViewName.WeaponRootView, param);
				RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
				ERoleDevelopLogSubPage subPage = ((developRoleData.IsWeaponMaxLevel() && !developRoleData.IsWeaponNeedBreakUp()) ? ERoleDevelopLogSubPage.WeaponDevelopPerfectJump : ERoleDevelopLogSubPage.WeaponDevelopJump);
				RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Weapon, subPage);
			}
		}
	}
}
