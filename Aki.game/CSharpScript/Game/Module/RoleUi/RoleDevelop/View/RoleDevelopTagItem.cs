using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopTagItem : UiPanelBase
{
	private enum EComponentType
	{
		BgTex,
		TagStateTxt
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void RefreshByData(ERoleDevelopHotRoleTag tagType)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (tagType == ERoleDevelopHotRoleTag.None)
		{
			SetUiActive(visibility: false);
			return;
		}
		string text = "";
		switch (tagType)
		{
		case ERoleDevelopHotRoleTag.Summon:
			text = "RoleProject_Popular";
			break;
		case ERoleDevelopHotRoleTag.Forecast:
			text = "RoleProject_Prospect";
			break;
		case ERoleDevelopHotRoleTag.Rerun:
			text = "RoleProject_Review";
			break;
		default:
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), text);
		((UUIItem)GetTexture(0)).SetColor(FColor.FromHex(RoleDevelopDefine.roleDevelopHotRoleTagColor[tagType]));
	}
}
