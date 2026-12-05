using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.SmallItemGrid;

public class SmallItemGridRoleDevelopStateTagComponent : SmallItemGridComponent
{
	private class EChildType
	{
		public const int TexIcon = 0;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemBRoleDevelopTag";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Top;
	}

	protected override void OnRefresh(object? data)
	{
		if (!(data is ERoleDevelopStateTagType eRoleDevelopStateTagType))
		{
			SetActive(visibility: false);
			return;
		}
		string text = null;
		switch (eRoleDevelopStateTagType)
		{
		case ERoleDevelopStateTagType.Lack:
			text = "/Game/Aki/UI/UIResources/Common/Image/Com/T_RoleDevelopTag2.T_RoleDevelopTag2";
			break;
		case ERoleDevelopStateTagType.CanBeFilled:
			text = "/Game/Aki/UI/UIResources/Common/Image/Com/T_RoleDevelopTag4.T_RoleDevelopTag4";
			break;
		case ERoleDevelopStateTagType.Completed:
			text = "/Game/Aki/UI/UIResources/Common/Image/Com/T_RoleDevelopTag1.T_RoleDevelopTag1";
			break;
		default:
			SetActive(visibility: false);
			return;
		}
		SetTextureByPath(text, GetTexture(0));
		SetActive(visibility: true);
	}
}
