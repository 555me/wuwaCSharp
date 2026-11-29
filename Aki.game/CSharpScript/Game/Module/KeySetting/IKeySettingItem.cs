using UnrealEngine;

namespace CSharpScript.Game.Module.KeySetting;

public interface IKeySettingItem
{
	UUIText GetTitleUiText();

	UUIExtendToggle GetKeySetToggle();

	UUIText GetKeyNameUiText();

	UUIItem GetCursorItem();

	UUIItem? GetDetailUiItem()
	{
		return null;
	}

	UUIText? GetDetailUiText()
	{
		return null;
	}

	UUISprite? GetDetailSprite()
	{
		return null;
	}

	UUISprite? GetLockSprite()
	{
		return null;
	}

	UUISprite? GetSelectSprite()
	{
		return null;
	}

	UUIButtonComponent? GetCancelButton()
	{
		return null;
	}
}
