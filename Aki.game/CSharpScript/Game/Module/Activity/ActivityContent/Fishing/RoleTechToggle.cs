using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class RoleTechToggle : UiPanelBase
{
	private class ERoleTechToggle
	{
		public const int Toggle = 0;

		public const int Sprite = 1;
	}

	public Action<UUIExtendToggle>? OnClickToggleBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickToggleBack?.Invoke(GetExtendToggle(0));
	}

	public void RefreshItem(int roleType)
	{
		string text = "";
		text = roleType switch
		{
			4 => (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "SP_RoleFemale" : "SP_RoleMale", 
			5 => "SP_RoleFeibi", 
			_ => "SP_RoleFeibi", 
		};
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}
}
