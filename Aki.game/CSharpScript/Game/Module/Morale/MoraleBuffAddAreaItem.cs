using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffAddAreaItem : GridProxyAbstract<MoraleAreaData>
{
	private class EChildType
	{
		public const int ItemRoot = 0;

		public const int TxtName = 1;

		public const int SpriteActive = 2;

		public const int ItemRedDot = 3;
	}

	public MoraleAreaData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(MoraleAreaData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(MoraleAreaData data)
	{
		ItemData = data;
		if (ItemData.IsAreaBuffActive())
		{
			SetActiveState();
		}
		else
		{
			SetLockState();
		}
	}

	public void SetActiveState()
	{
		SetSpriteActive(isActive: true);
		SetRedDotActive(isActive: false);
		SetTextName(ItemData.Config.BuffActiveDesc);
		SetAlpha(1f);
	}

	public void SetLockState()
	{
		SetSpriteActive(isActive: false);
		SetRedDotActive(isActive: false);
		SetTextName(ItemData.Config.BuffLockDesc);
		SetAlpha(0.3f);
	}

	private void SetSpriteActive(bool isActive)
	{
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isActive);
		}
	}

	private void SetTextName(string nameKey)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(nameKey);
		}
	}

	private void SetAlpha(float alpha)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
	}

	private void SetRedDotActive(bool isActive)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
	}
}
