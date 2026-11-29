using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleAttributeNameItem : UiPanelBase
{
	private GenericLayout<RougeBattleAttributeStarItem, bool>? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<RougeBattleAttributeStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateElement);
	}

	private RougeBattleAttributeStarItem CreateElement()
	{
		return new RougeBattleAttributeStarItem();
	}

	protected override void OnBeforeDestroy()
	{
		StarLayout = null;
	}

	public void Refresh(int roleId)
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoleInfo val;
		ElementInfo value;
		if (roleDataById == null)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			if (!roleConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)221, (ELogAuthor)78, "没有角色数据", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
				return;
			}
			UUIText? text = GetText(0);
			RoleConfig instance = RoleConfig.Instance;
			val = roleConfig.Value;
			text.SetText(instance.GetRoleName(val.Name), true);
			ElementInfoConfig instance2 = ElementInfoConfig.Instance;
			val = roleConfig.Value;
			Nullable elementInfo = instance2.GetElementInfo(val.ElementId);
			ElementInfoConfig instance3 = ElementInfoConfig.Instance;
			value = elementInfo.Value;
			string elementInfoLocalName = instance3.GetElementInfoLocalName(value.Name);
			GetText(3).SetText(elementInfoLocalName, true);
			value = elementInfo.Value;
			string icon = value.Icon;
			UUITexture? texture = GetTexture(2);
			val = roleConfig.Value;
			SetElementIcon(icon, texture, val.ElementId);
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(4);
			if (horizontalLayout != null)
			{
				((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		GetText(0).SetText(roleDataById.GetName(), true);
		Nullable elementInfo2 = roleDataById.GetElementInfo();
		ElementInfoConfig instance4 = ElementInfoConfig.Instance;
		value = elementInfo2.Value;
		string elementInfoLocalName2 = instance4.GetElementInfoLocalName(value.Name);
		GetText(3).SetText(elementInfoLocalName2, true);
		value = elementInfo2.Value;
		string icon2 = value.Icon;
		UUITexture? texture2 = GetTexture(2);
		val = roleDataById.GetRoleConfig();
		SetElementIcon(icon2, texture2, val.ElementId);
		bool flag = RogueBattleModel.Instance.IsRoleGot(roleId);
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(flag);
		}
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(4);
		if (horizontalLayout2 != null)
		{
			((ULGUIBehaviour)horizontalLayout2).RootUIComp.Get().SetUIActive(flag);
		}
		if (flag)
		{
			int incIdByRoleId = RogueBattleModel.Instance.GetIncIdByRoleId(roleId);
			RogueResRole? roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(incIdByRoleId);
			int rogueRoleLevel = MapRogueModel.Instance.GetRogueRoleLevel();
			GetText(1).SetText($"Lv.{rogueRoleLevel}", true);
			int rogueRoleMaxStar = MapRogueModel.Instance.GetRogueRoleMaxStar();
			int level = roleInfoById.Level;
			List<bool> list = new List<bool>(rogueRoleMaxStar);
			for (int i = 0; i < rogueRoleMaxStar; i++)
			{
				list.Add(i < level);
			}
			StarLayout?.RefreshByData(list);
		}
	}
}
