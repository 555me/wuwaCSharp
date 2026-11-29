using System;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public static class EComboBgTexturePathExtensions
{
	public static string ToEnumString(this EComboBgTexturePath value)
	{
		return value switch
		{
			EComboBgTexturePath.Good => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGoodBg.T_FloatGoodBg", 
			EComboBgTexturePath.Great => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreatBg.T_FloatGreatBg", 
			EComboBgTexturePath.Excellent => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellentBg.T_FloatExcellentBg", 
			EComboBgTexturePath.Unbelievable => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievableBg.T_FloatUnbelievableBg", 
			EComboBgTexturePath.Combo => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatComboBg.T_FloatComboBg", 
			EComboBgTexturePath.Default => "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatDefaultBg.T_FloatDefaultBg", 
			_ => value.ToString(), 
		};
	}

	public static EComboBgTexturePath FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EComboBgTexturePath 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EComboBgTexturePath value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EComboBgTexturePath.Good;
			return false;
		}
		switch (name)
		{
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGoodBg.T_FloatGoodBg":
			value = EComboBgTexturePath.Good;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreatBg.T_FloatGreatBg":
			value = EComboBgTexturePath.Great;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellentBg.T_FloatExcellentBg":
			value = EComboBgTexturePath.Excellent;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievableBg.T_FloatUnbelievableBg":
			value = EComboBgTexturePath.Unbelievable;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatComboBg.T_FloatComboBg":
			value = EComboBgTexturePath.Combo;
			return true;
		case "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatDefaultBg.T_FloatDefaultBg":
			value = EComboBgTexturePath.Default;
			return true;
		default:
			value = EComboBgTexturePath.Good;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGoodBg.T_FloatGoodBg", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatGreatBg.T_FloatGreatBg", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatExcellentBg.T_FloatExcellentBg", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatUnbelievableBg.T_FloatUnbelievableBg", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatComboBg.T_FloatComboBg", "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/Cube/Main/T_FloatDefaultBg.T_FloatDefaultBg" };
	}

	public static EComboBgTexturePath[] GetValues()
	{
		return new EComboBgTexturePath[6]
		{
			EComboBgTexturePath.Good,
			EComboBgTexturePath.Great,
			EComboBgTexturePath.Excellent,
			EComboBgTexturePath.Unbelievable,
			EComboBgTexturePath.Combo,
			EComboBgTexturePath.Default
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Good", "Great", "Excellent", "Unbelievable", "Combo", "Default" };
	}
}
