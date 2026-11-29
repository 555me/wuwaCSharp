using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using UnrealEngine;

public class MediumItemGridRoleDevTagComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int TexBg = 0;

		public const int TxtTagState = 1;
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

	protected override string GetResourceId()
	{
		return "UiItem_RoleDevelopTag";
	}

	protected override void OnRefresh(object? data)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is ERoleDevelopHotRoleTag eRoleDevelopHotRoleTag))
		{
			return;
		}
		bool flag = true;
		SetActive(flag);
		if (flag)
		{
			string text = "";
			switch (eRoleDevelopHotRoleTag)
			{
			case ERoleDevelopHotRoleTag.Forecast:
				text = "RoleProject_Prospect";
				break;
			case ERoleDevelopHotRoleTag.Rerun:
				text = "RoleProject_Review";
				break;
			case ERoleDevelopHotRoleTag.Summon:
				text = "RoleProject_Popular";
				break;
			default:
				SetActive(visibility: false);
				return;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), text);
			((UUIItem)GetTexture(0)).SetColor(FColor.FromHex(RoleDevelopDefine.roleDevelopHotRoleTagColor[eRoleDevelopHotRoleTag]));
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
