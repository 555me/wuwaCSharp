using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewRoleInfoPanel : RoleDevelopProjectOverviewBaseInfoPanel
{
	private enum EComponentType
	{
		LevelItem,
		LevelText,
		ResonantItem,
		ResonantText,
		MainPropertyItem,
		MainPropertyCompleteItem,
		MainPropertyText,
		CallButton,
		JumpButton
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickCallButton));
		num++;
		span2[num] = (8, new Action(OnClickCallButton));
		BtnBindInfo = list2;
	}

	protected override void OnRefreshPanel(bool forceRefresh)
	{
		RefreshLevel();
		RefreshResonant();
		RefreshMainProperty();
		RefreshCallButton();
	}

	private void RefreshLevel()
	{
		int roleLevel = Data.GetDevelopRoleData().GetRoleLevel();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_OverSeaServerLv_text", new _003C_003Ez__ReadOnlySingleElementList<object>(roleLevel));
	}

	private void RefreshResonant()
	{
		int num = RoleModel.Instance.GetRoleInstanceById(Data.GetId())?.GetResonanceData().GetResonantChainGroupIndex() ?? 0;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RoleProject_Overview_Resonant", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}

	private void RefreshMainProperty()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(5);
		int id = Data.GetId();
		int keyProperty = Data.GetDevelopRoleData().GetKeyProperty();
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(id);
		if (keyProperty == 0 || !roleDevProjectConfig.HasValue)
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		Nullable propertyIndexConfigByIndex = RoleDevConfig.Instance.GetPropertyIndexConfigByIndex(keyProperty);
		if (!propertyIndexConfigByIndex.HasValue)
		{
			item.SetUIActive(false);
			item2.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		RoleDevProject value = roleDevProjectConfig.Value;
		bool flag = value.PropertyValue(0) == 1;
		value = roleDevProjectConfig.Value;
		int num = value.PropertyValue(1);
		string text = (flag ? num.ToString() : $"{(double)num / 100.0:F1}%");
		PropertyIndex value2 = propertyIndexConfigByIndex.Value;
		string text2 = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) + " " + text;
		GetText(6).SetText(StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RoleProject_TargetProperty", (string)null), new string[1] { text2 }), true);
		int num2 = RoleModel.Instance.GetRoleInstanceById(id)?.GetAttributeData().GetAttrValueById(keyProperty) ?? 0;
		item2.SetUIActive(num2 >= num);
	}

	private void RefreshCallButton()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(Data.GetId(), checkValid: true);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(hotRoleGachaIds.Count > 0);
	}

	private void OnClickCallButton()
	{
		List<int> hotRoleGachaIds = RoleDevelopUtil.GetHotRoleGachaIds(Data.GetId(), checkValid: true);
		if (hotRoleGachaIds.Count > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.GachaMainView, hotRoleGachaIds[0]);
			RoleController.Instance.LogRoleDevelopClick(Data.GetId(), ERoleDevelopCategoryType.Overview, ERoleDevelopLogSubPage.OverviewCallJump);
		}
	}
}
