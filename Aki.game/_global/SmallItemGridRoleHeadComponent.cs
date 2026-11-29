using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

public class SmallItemGridRoleHeadComponent : SmallItemGridComponent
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

	protected override void OnStart()
	{
		RefreshSpriteBg();
		RefreshLightBg();
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemRoleS";
	}

	protected override void OnRefresh(object? roleSkinId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (roleSkinId == null)
		{
			SetActive(visibility: false);
			return;
		}
		int num = (int)roleSkinId;
		UUITexture roleHeadTexture = GetTexture(0);
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(num);
		object obj;
		if (!roleSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			SetActive(visibility: false);
			return;
		}
		((UUIItem)roleHeadTexture).SetUIActive(false);
		SetRoleSkinIcon(text, roleHeadTexture, num, null, (bool _) =>
		{
			((UUIItem)roleHeadTexture).SetUIActive(true);
		});
		SetActive(visibility: true);
	}

	private void RefreshSpriteBg()
	{
		UUISprite sprite = GetSprite(2);
		((UUIItem)sprite).SetUIActive(true);
		string visionHeadSprBgA = PhantomBattleConfig.Instance.GetVisionHeadSprBgA();
		SetSpriteByPath(visionHeadSprBgA, sprite, setSize: false);
	}

	private void RefreshLightBg()
	{
		UUISprite sprite = GetSprite(1);
		((UUIItem)sprite).SetUIActive(true);
		string visionHeadLightBgA = PhantomBattleConfig.Instance.GetVisionHeadLightBgA();
		SetSpriteByPath(visionHeadLightBgA, sprite, setSize: false);
	}
}
