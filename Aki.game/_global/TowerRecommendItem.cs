using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerRecommendItem : GridProxyAbstract<TowerRecommendFormation>
{
	private enum EChildType
	{
		UseBtn,
		UseBtnInteractionGroup,
		IndexText,
		PercentText,
		RoleScrollView
	}

	private const double PERCENT = 0.01;

	private GenericLayoutNew<MediumItemGrid>? RoleLayout;

	private List<int>? RoleIdArray;

	private Dictionary<int, int>? RoleSkillBranchMap;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickUseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RoleIdArray = new List<int>();
		RoleSkillBranchMap = new Dictionary<int, int>();
	}

	public override void Refresh(TowerRecommendFormation formationInfo, bool isSelected, int gridIndex)
	{
		RoleSkillBranchMap.Clear();
		GetText(2).SetText((gridIndex + 1).ToString(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Text_ExplorationDegree_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(MathUtils.Instance.GetFloatPointFloorString((double)formationInfo.Usage * 0.01, 2)));
		RoleLayout = new GenericLayoutNew<MediumItemGrid>((UUILayoutBase)(object)GetHorizontalLayout(4), InitRoleItem);
		List<TowerRecommendRole> list = new List<TowerRecommendRole>();
		foreach (TowerRecommendRole item in formationInfo.Formation)
		{
			list.Add(item);
			RoleSkillBranchMap[item.RoleId] = item.SkillBranchId;
		}
		list.Sort((TowerRecommendRole a, TowerRecommendRole b) =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (a.Level == b.Level)
			{
				RoleInfo value = RoleConfig.Instance.GetRoleConfig(a.RoleId).Value;
				int qualityId = value.QualityId;
				value = RoleConfig.Instance.GetRoleConfig(b.RoleId).Value;
				int qualityId2 = value.QualityId;
				if (qualityId == qualityId2)
				{
					return b.RoleId - a.RoleId;
				}
				return qualityId2 - qualityId;
			}
			return b.Level - a.Level;
		});
		RoleLayout.RebuildLayoutByDataNew(list);
	}

	private ILayoutItem<MediumItemGrid> InitRoleItem(object data, UUIItem uiItem, int index)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		MediumItemGrid mediumItemGrid = new MediumItemGrid();
		mediumItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		TowerRecommendRole val = (TowerRecommendRole)data;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(val.RoleId);
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(val.RoleId, val.SkillBranchId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = val.RoleId;
		RoleInfo value = roleConfig.Value;
		characterMediumItemGrid.SkinId = value.SkinId;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { val.Level };
		value = roleConfig.Value;
		characterMediumItemGrid.ElementId = value.ElementId;
		characterMediumItemGrid.IsDisable = !IsRoleAllowUse(val);
		characterMediumItemGrid.SkillBranchIndex = ((roleBranchIndexById >= 0) ? new int?(roleBranchIndexById) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		mediumItemGrid.Apply(parameters);
		return new LayoutItem<MediumItemGrid>
		{
			Key = index,
			Value = mediumItemGrid
		};
	}

	private bool IsRoleAllowUse(TowerRecommendRole roleInfo)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		int roleId = roleInfo.RoleId;
		if (!RoleModel.Instance.IsMainRole(roleId))
		{
			if (RoleModel.Instance.GetRoleDataById(roleId) == null)
			{
				GetInteractionGroup(1).SetInteractable(false);
				return false;
			}
			RoleIdArray.Add(roleId);
		}
		else
		{
			int playerRoleId = PlayerInfoModel.Instance.GetPlayerRoleId();
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			int? num;
			if (!roleConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				num = valueOrDefault.ElementId;
			}
			int? num2 = num;
			RoleDataBase? roleDataById = RoleModel.Instance.GetRoleDataById(playerRoleId);
			int? num3;
			if (roleDataById == null)
			{
				num3 = null;
			}
			else
			{
				Nullable elementInfo = roleDataById.GetElementInfo();
				if (!elementInfo.HasValue)
				{
					num3 = null;
				}
				else
				{
					ElementInfo valueOrDefault2 = elementInfo.GetValueOrDefault();
					num3 = valueOrDefault2.Id;
				}
			}
			if (num2 != num3)
			{
				GetInteractionGroup(1).SetInteractable(false);
				return false;
			}
			RoleIdArray.Add(playerRoleId);
		}
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		RoleIdArray.Clear();
		RoleSkillBranchMap.Clear();
		RoleSkillBranchMap = null;
		RoleLayout = null;
	}

	private void OnClickUseBtn()
	{
		foreach (int item in RoleIdArray)
		{
			if (RoleSkillBranchMap.TryGetValue(item, out var value) && value != 0)
			{
				RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(item, value, needTips: false);
			}
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.TowerChallengeFormationView) is TowerChallengeFormationView towerChallengeFormationView)
		{
			towerChallengeFormationView.ApplyRecommendFormation(RoleIdArray);
		}
		else
		{
			FormationController.Instance.SetBattleTeam(RoleIdArray.ToArray());
		}
		UiManager.Instance.CloseView(EUiViewName.TowerRecommendView);
	}
}
