using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkinShareView : UiPanelBase
{
	private enum EComponent
	{
		RoleTexture,
		TitleText,
		SubTitleText
	}

	private RoleSkinData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CurrentData = OpenParam as RoleSkinData;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshRoleTexture(CurrentData);
		RefreshTitleText(CurrentData);
		RefreshSubTitleText(CurrentData);
	}

	private void RefreshRoleTexture(RoleSkinData? data)
	{
		if (data != null)
		{
			string shareTexturePath = data.GetShareTexturePath();
			SetTextureByPath(shareTexturePath, GetTexture(0));
		}
	}

	private void RefreshTitleText(RoleSkinData? data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.GetTitleName());
	}

	private void RefreshSubTitleText(RoleSkinData? data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.GetSubTitle());
	}
}
