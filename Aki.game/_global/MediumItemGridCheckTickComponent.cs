using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

public class MediumItemGridCheckTickComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int Sprite = 0;

		public const int SpriteTick = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemSelTick";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is IMediumItemGridCheckTickComponentParams { IsCheckTick: var isCheckTick } mediumItemGridCheckTickComponentParams && isCheckTick.HasValue)
		{
			SetActive(isCheckTick.Value);
			string hexColor = mediumItemGridCheckTickComponentParams.HexColor;
			if (hexColor != null)
			{
				SetSpriteColor(hexColor);
			}
			float? alpha = mediumItemGridCheckTickComponentParams.Alpha;
			if (alpha.HasValue)
			{
				SetSpriteAlpha(alpha.Value);
			}
			string tickHexColor = mediumItemGridCheckTickComponentParams.TickHexColor;
			if (tickHexColor != null)
			{
				SetSpriteTickColor(tickHexColor);
			}
		}
	}

	public void SetSpriteColor(string hexColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(hexColor);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
	}

	public void SetSpriteAlpha(float alpha)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(alpha);
		}
	}

	public void SetSpriteTickColor(string hexColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(hexColor);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
