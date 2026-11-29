using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectSkillSlotItem : UiPanelBase
{
	private enum EComponentType
	{
		SpriteSkill,
		SpriteLock,
		TxtSkillNum,
		BtnSkillSlot,
		ItemTag,
		TextureTag
	}

	private RoleDevelopSkillData? Data;

	private bool ClickEnabled = true;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnSkillSlotClick));
		BtnBindInfo = list2;
	}

	public void Refresh(RoleDevelopSkillData data, bool clickEnabled = true)
	{
		Data = data;
		ClickEnabled = clickEnabled;
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopSkillData data = Data;
		bool flag = RoleDevelopUtil.IsAnyProspectRole(data.RoleId);
		UUIText text = GetText(2);
		((UUIItem)GetSprite(1)).SetUIActive(flag);
		((ULGUIBehaviour)GetUiSpriteTransition(0)).RootUIComp.Get().SetUIActive(!flag);
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		int currentLevel = data.CurrentLevel;
		if (flag)
		{
			LguiUtil.Instance.SetLocalText(text, "LevelRichText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentLevel, data.TargetLevel }));
			GetItem(4).SetUIActive(false);
		}
		else
		{
			int targetLevel = data.TargetLevel;
			string item = $"Lv.{currentLevel}/{targetLevel}";
			if (currentLevel >= targetLevel)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel01", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, "RoleProject_SkillLevel02", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			}
			Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(data.SkillNodeId);
			string text2 = "";
			SkillTree value = skillTreeNode.Value;
			if (value.SkillId > 0)
			{
				RoleSkillConfig instance = RoleSkillConfig.Instance;
				value = skillTreeNode.Value;
				Skill value2 = instance.GetSkillConfigById(value.SkillId).Value;
				text2 = value2.Icon;
			}
			else
			{
				value = skillTreeNode.Value;
				text2 = value.PropertyNodeIcon;
			}
			SetSpriteTransitionByPath(text2, GetUiSpriteTransition(0), (EUISelectableSelectionState)5);
			value = skillTreeNode.Value;
			RefreshShowTag(value.SkillId);
		}
		bool flag3 = RoleModel.Instance.IsRoleOwned(data.RoleId);
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(ClickEnabled & flag3);
	}

	private void RefreshShowTag(int skillId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		UUITexture texture = GetTexture(5);
		Skill value = RoleSkillConfig.Instance.GetSkillConfigById(skillId).Value;
		int skillShowTagType = value.SkillShowTagType;
		item.SetUIActive(skillShowTagType != 0);
		switch (skillShowTagType)
		{
		case 1:
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendA");
			SetTextureByPath(resourcePath2, texture);
			break;
		}
		case 2:
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RoleDevelopRecommendB");
			SetTextureByPath(resourcePath, texture);
			break;
		}
		}
	}

	private void OnSkillSlotClick()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && ClickEnabled)
		{
			Nullable skillTreeNode = RoleSkillConfig.Instance.GetSkillTreeNode(Data.SkillNodeId);
			RoleDevSkillMergeViewParams roleDevSkillMergeViewParams = new RoleDevSkillMergeViewParams
			{
				RoleId = Data.RoleId
			};
			int skillNodeIndex;
			if (!skillTreeNode.HasValue)
			{
				skillNodeIndex = RoleDevConfig.Instance.GetDefaultSkillNodeIndex();
			}
			else
			{
				SkillTree valueOrDefault = skillTreeNode.GetValueOrDefault();
				skillNodeIndex = valueOrDefault.NodeIndex;
			}
			roleDevSkillMergeViewParams.SkillNodeIndex = skillNodeIndex;
			RoleDevSkillMergeViewParams param = roleDevSkillMergeViewParams;
			UiManager.Instance.OpenView(EUiViewName.RoleSkillMergeView, param);
		}
	}
}
