using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CharacterValueItem : GridProxyAbstract<CharacterData>
{
	private static class EComponentDefine
	{
		public const int CurrentValue = 0;

		public const int Progress = 1;

		public const int ProgressAdd = 2;

		public const int LightProgress = 3;
	}

	protected float OriginalProgressWidth;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		OriginalProgressWidth = ((UUIItem)GetSprite(1)).Width;
		GetSprite(2).SetFillAmount(0f);
	}

	public override void Refresh(CharacterData data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(data.CurrentValue.ToString(), true);
		RefreshProgress(data.CurrentValue, data.MaxValue);
		RefreshSprite(data.Id);
	}

	public void RefreshCurrentValue(int value)
	{
		GetText(0).SetText(value.ToString(), true);
	}

	public void RefreshProgress(int value, int maxValue)
	{
		float num = ((value < maxValue) ? ((float)value / (float)maxValue) : 1f);
		float width = OriginalProgressWidth * num;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(width);
		}
	}

	public void RefreshSprite(int characterId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Character characterConfig = BusinessConfig.Instance.GetCharacterConfig(characterId);
		SetSpriteByPath(characterConfig.BarSprite, GetSprite(1), setSize: false);
	}

	public void RefreshProgressAdd(int value, int maxValue)
	{
		float fillAmount = (float)value / (float)maxValue;
		GetSprite(2).SetFillAmount(fillAmount);
	}

	public void SetLightProgressWidth()
	{
		float width = ((UUIItem)GetSprite(1)).GetWidth();
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(width);
		}
	}
}
