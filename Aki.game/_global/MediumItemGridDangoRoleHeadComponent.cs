using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridDangoRoleHeadComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int HeadTexture = 0;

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
		return "UiItem_ItemRole";
	}

	protected override void OnRefresh(object? data)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is DangoRoleHeadInfo { DangoConfigId: var dangoConfigId }))
		{
			return;
		}
		if (!dangoConfigId.HasValue || dangoConfigId <= 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		Nullable dangoRoleById = DangoAbyssConfig.Instance.GetDangoRoleById(dangoConfigId.Value);
		if (!dangoRoleById.HasValue)
		{
			SetUiActive(visibility: false);
			return;
		}
		UUITexture texture = GetTexture(0);
		AbyssLittleRole value = dangoRoleById.Value;
		SetTextureByPath(value.Icon, texture);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		SetUiActive(visibility: true);
	}
}
