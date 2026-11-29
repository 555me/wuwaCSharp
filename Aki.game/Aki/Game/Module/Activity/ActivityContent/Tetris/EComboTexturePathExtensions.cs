using System;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public static class EComboTexturePathExtensions
{
	public static string ToEnumString(this EComboTexturePath value)
	{
		return value switch
		{
			EComboTexturePath.Good => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGood.T_FloatGood", 
			EComboTexturePath.Great => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreat.T_FloatGreat", 
			EComboTexturePath.Excellent => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellent.T_FloatExcellent", 
			EComboTexturePath.Unbelievable => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievable.T_FloatUnbelievable", 
			EComboTexturePath.Combo => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatCombo.T_FloatCombo", 
			_ => value.ToString(), 
		};
	}

	public static EComboTexturePath FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EComboTexturePath 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EComboTexturePath value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EComboTexturePath.Good;
			return false;
		}
		switch (name)
		{
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGood.T_FloatGood":
			value = EComboTexturePath.Good;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreat.T_FloatGreat":
			value = EComboTexturePath.Great;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellent.T_FloatExcellent":
			value = EComboTexturePath.Excellent;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievable.T_FloatUnbelievable":
			value = EComboTexturePath.Unbelievable;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatCombo.T_FloatCombo":
			value = EComboTexturePath.Combo;
			return true;
		default:
			value = EComboTexturePath.Good;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGood.T_FloatGood", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreat.T_FloatGreat", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellent.T_FloatExcellent", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievable.T_FloatUnbelievable", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatCombo.T_FloatCombo" };
	}

	public static EComboTexturePath[] GetValues()
	{
		return new EComboTexturePath[5]
		{
			EComboTexturePath.Good,
			EComboTexturePath.Great,
			EComboTexturePath.Excellent,
			EComboTexturePath.Unbelievable,
			EComboTexturePath.Combo
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Good", "Great", "Excellent", "Unbelievable", "Combo" };
	}
}
