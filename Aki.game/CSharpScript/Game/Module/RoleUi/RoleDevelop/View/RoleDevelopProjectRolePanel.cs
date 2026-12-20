using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectRolePanel : RoleDevelopProjectBasePanel
{
	private enum EComponentType
	{
		SmallRoleItem,
		TxtRoleName,
		TxtGoalLevel,
		PanelItemRight,
		NormalButtonItem,
		HighLightButtonItem,
		BtnCallJump,
		PanelItemNotObtained,
		PanelItemDetailLayout,
		PanelItemList,
		TxtNotObtained
	}

	private readonly Dictionary<EItemMaterialType, ERoleDevelopLogSubPage> RoleDevelopMaterialTypeToLogSubPageMap = new Dictionary<EItemMaterialType, ERoleDevelopLogSubPage>
	{
		{
			EItemMaterialType.RoleExp,
			ERoleDevelopLogSubPage.RoleDevelopExpMaterial
		},
		{
			EItemMaterialType.RoleBreak,
			ERoleDevelopLogSubPage.RoleDevelopBreakMaterial
		},
		{
			EItemMaterialType.WeaponSkill,
			ERoleDevelopLogSubPage.RoleDevelopWeaponAndSkillMaterial
		},
		{
			EItemMaterialType.Map,
			ERoleDevelopLogSubPage.RoleDevelopMapMaterial
		},
		{
			EItemMaterialType.Drop,
			ERoleDevelopLogSubPage.RoleDevelopWeaponAndSkillMaterial
		}
	};

	private SmallItemGrid RoleItemGrid;

	private ButtonItem NormalButtonItem;

	private ButtonItem HighLightButtonItem;

	private GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData> ItemLayout;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickCallJumpButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitRoleItemGrid();
		InitButtonItem();
		InitLayout();
	}

	private void InitRoleItemGrid()
	{
		RoleItemGrid = new SmallItemGrid();
		RoleItemGrid.Initialize(((UActorComponent)GetItem(0)).GetOwner());
		RoleItemGrid.BindOnCanExecuteChange(CanRoleItemGridExecuteChange);
		RoleItemGrid.SetExtendToggleEnable(bEnable: false);
		RoleItemGrid.SetToggleInteractive(state: false);
	}

	private void InitButtonItem()
	{
		NormalButtonItem = new ButtonItem(GetItem(4));
		NormalButtonItem.SetLocalTextNew("RoleProject_Button01");
		NormalButtonItem.SetFunction(OnClickJumpButton);
		HighLightButtonItem = new ButtonItem(GetItem(5));
		HighLightButtonItem.SetLocalTextNew("RoleProject_Button01");
		HighLightButtonItem.SetFunction(OnClickJumpButton);
	}

	private void InitLayout()
	{
		ItemLayout = new GenericLayout<RoleDevelopProjectMaterialItem, RoleDevelopProjectMaterialItemData>((UUILayoutBase)(object)GetVerticalLayout(8), CreateItem);
	}

	public override void OnCommonItemCountAnyChange(int configId)
	{
		if (IsButtonItemVisible())
		{
			RefreshButtonItem();
		}
		ItemLayout.RefreshWithoutDataSync();
	}

	private bool IsButtonItemVisible()
	{
		int id = Data.GetId();
		if (RoleDevelopUtil.IsProspectRole(id) || !RoleModel.Instance.IsRoleOwned(id))
		{
			return false;
		}
		bool flag = Data.GetProjectData().IsRoleReachTargetLevel();
		bool flag2 = Data.GetDevelopRoleData().IsRoleMaxLevel();
		return !(flag & flag2);
	}

	protected override void OnRefreshView(bool forceRefresh)
	{
		if (RoleDevelopUtil.IsProspectRole(Data.GetId()))
		{
			RefreshProspectProjectView();
		}
		else
		{
			RefreshProjectView();
		}
	}

	private void RefreshProspectProjectView()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		int id = Data.GetId();
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		RoleDevelopProjectBaseData projectData = Data.GetProjectData();
		ForecastCharacterSmallItemGrid parameters = new ForecastCharacterSmallItemGrid
		{
			Data = Data,
			RoleId = id
		};
		RoleItemGrid.Apply(parameters);
		GetText(1).SetText(developRoleData.GetName(), true);
		GetItem(3).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(true);
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(id, checkValid: true);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(hotRoleGachaIds.Count > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "RoleProject_TargetLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(projectData.GetRoleTargetLevel()));
		List<RoleDevelopProjectMaterialItemData> roleDevelopProjectViewItems = projectData.GetRoleDevelopProjectViewItems();
		ItemLayout.RefreshByData(roleDevelopProjectViewItems);
	}

	private void RefreshProjectView()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		int id = Data.GetId();
		RoleDevelopProjectBaseData projectData = Data.GetProjectData();
		int roleTargetLevel = projectData.GetRoleTargetLevel();
		bool flag = RoleModel.Instance.IsRoleOwned(id);
		UUIText text = GetText(2);
		UUIText text2 = GetText(10);
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		UUIItem item3 = GetItem(7);
		GetText(1).SetText(Data.GetDevelopRoleData().GetName(), true);
		GetItem(3).SetUIActive(true);
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(id, checkValid: true);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(hotRoleGachaIds.Count > 0);
		List<RoleDevelopProjectMaterialItemData> roleDevelopProjectViewItems = projectData.GetRoleDevelopProjectViewItems();
		foreach (RoleDevelopProjectMaterialItemData item4 in roleDevelopProjectViewItems)
		{
			if (RoleDevelopMaterialTypeToLogSubPageMap.TryGetValue(item4.GroupItem.Type, out var value))
			{
				item4.LogSubPage = value;
				item4.LogRoleId = id;
				item4.LogMainPage = ERoleDevelopCategoryType.Role;
			}
		}
		ItemLayout.RefreshByData(roleDevelopProjectViewItems);
		if (!flag)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_TargetLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(roleTargetLevel));
			item.SetUIActive(false);
			item2.SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(text2, "RoleProject_Tips07");
			bool flag2 = RoleDevelopUtil.IsCurrentVersionProspectRoleInProspect(id);
			item3.SetUIActive(!flag2);
			if (flag2)
			{
				ForecastCharacterSmallItemGrid parameters = new ForecastCharacterSmallItemGrid
				{
					Data = Data,
					RoleId = id
				};
				RoleItemGrid.Apply(parameters);
				return;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				ItemConfigId = id,
				Data = Data
			};
			RoleInfo value2 = roleConfig.Value;
			characterSmallItemGrid.ElementId = value2.ElementId;
			value2 = roleConfig.Value;
			characterSmallItemGrid.SkinId = value2.SkinId;
			CharacterSmallItemGrid parameters2 = characterSmallItemGrid;
			RoleItemGrid.Apply(parameters2);
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
		RoleLevelData levelData = roleDataById.GetLevelData();
		int level = levelData.GetLevel();
		CharacterSmallItemGrid characterSmallItemGrid2 = new CharacterSmallItemGrid();
		characterSmallItemGrid2.ItemConfigId = roleDataById.GetDataId();
		characterSmallItemGrid2.SkinId = roleDataById.GetRoleSkinId();
		characterSmallItemGrid2.BottomTextId = "Text_LevelShow_Text";
		characterSmallItemGrid2.BottomTextParameter = new object[1] { level };
		characterSmallItemGrid2.Data = Data;
		ElementInfo value3 = roleDataById.GetElementInfo().Value;
		characterSmallItemGrid2.ElementId = value3.Id;
		CharacterSmallItemGrid parameters3 = characterSmallItemGrid2;
		RoleItemGrid.Apply(parameters3);
		bool flag3 = level >= roleTargetLevel;
		bool roleIsMaxLevel = levelData.GetRoleIsMaxLevel();
		if (flag3 & roleIsMaxLevel)
		{
			((UUIItem)text).SetUIActive(false);
			item.SetUIActive(false);
			item2.SetUIActive(false);
			item3.SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text2, "RoleProject_Tips06");
			return;
		}
		((UUIItem)text).SetUIActive(true);
		item3.SetUIActive(false);
		if (flag3)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_Tips04");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_TargetLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(roleTargetLevel));
		}
		RefreshButtonItem();
	}

	private void RefreshButtonItem()
	{
		int id = Data.GetId();
		RoleDevelopRoleBaseData developRoleData = Data.GetDevelopRoleData();
		RoleDevelopProjectBaseData projectData = Data.GetProjectData();
		if (developRoleData.IsRoleNeedBreakUp() && RoleModel.Instance.GetRoleBreachState(id) == ERoleBreachState.NoEnoughCondition)
		{
			SetButtonState(isHighLight: false, "RoleProject_Button02");
			return;
		}
		bool isHighLight = RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(projectData.GetRoleDevelopNeedItems());
		SetButtonState(isHighLight, "RoleProject_Button01");
	}

	private void SetButtonState(bool isHighLight, string textKey)
	{
		NormalButtonItem.SetUiActive(!isHighLight);
		HighLightButtonItem.SetUiActive(isHighLight);
		(isHighLight ? HighLightButtonItem : NormalButtonItem).SetLocalTextNew(textKey);
	}

	private void OnClickCallJumpButton()
	{
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(Data.GetId(), checkValid: true);
		UiManager.Instance.OpenView(EUiViewName.GachaMainView, hotRoleGachaIds[0]);
	}

	private void OnClickJumpButton(int value)
	{
		int id = Data.GetId();
		if (RoleModel.Instance.IsRoleOwned(id))
		{
			bool flag = Data.GetDevelopRoleData().IsRoleNeedBreakUp();
			RoleViewViewModel viewModel = new RoleViewViewModel(id, !UiSceneManager.Instance.HasRoleSystemRoleActor())
			{
				FadeInCurveId = ERoleFadeCurveDefine.RoleFadeInCurve,
				FadeOutCurveId = ERoleFadeCurveDefine.RoleFadeOutCurve,
				NeedShowOnViewPlayingStartSequence = true,
				NeedHideOnViewPlayingCloseSequence = true,
				RoleStatePlayContextOnShow = null,
				RoleStatePlayContextOnHide = null
			};
			if (flag)
			{
				RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleBreachView, viewModel);
			}
			else
			{
				RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.RoleLevelUpView, viewModel);
			}
			RoleController.Instance.LogRoleDevelopClick(id, ERoleDevelopCategoryType.Role, ERoleDevelopLogSubPage.RoleDevelopJump, ERoleDevelopLogItemState.Normal);
		}
	}

	private bool CanRoleItemGridExecuteChange(object parameters, bool _, EToggleState state)
	{
		return false;
	}

	private RoleDevelopProjectMaterialItem CreateItem()
	{
		return new RoleDevelopProjectMaterialItem();
	}
}
