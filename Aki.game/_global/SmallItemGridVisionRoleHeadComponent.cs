using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class SmallItemGridVisionRoleHeadComponent : SmallItemGridComponent
{
	private class EChildType
	{
		public const int RoleHeadTexture = 0;

		public const int LightSprite = 1;

		public const int SpriteBg = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleS";
	}

	protected override void OnRefresh(object? roleHeadInfo)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (roleHeadInfo == null)
		{
			SetActive(visibility: false);
			return;
		}
		int num = (int)roleHeadInfo;
		if (num == 0)
		{
			SetActive(visibility: false);
			return;
		}
		UUITexture roleHeadTexture = GetTexture(0);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			SetActive(visibility: false);
			return;
		}
		((UUIItem)roleHeadTexture).SetUIActive(false);
		SetRoleIcon(text, roleHeadTexture, num, null, (bool _) =>
		{
			((UUIItem)roleHeadTexture).SetUIActive(true);
		});
		RefreshSpriteBg(num);
		RefreshLightBg(num);
		SetActive(visibility: true);
	}

	private void RefreshSpriteBg(int roleHeadInfo)
	{
		((UUIItem)GetSprite(2)).SetUIActive(false);
	}

	private void RefreshLightBg(int roleHeadInfo)
	{
		((UUIItem)GetSprite(1)).SetUIActive(true);
	}
}
