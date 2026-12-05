using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonKeySettingRowKeyItem : UiPanelBase, IKeySettingItem
{
	private static class EChildType
	{
		public const int TitleText = 0;

		public const int KeySetToggle = 1;

		public const int KeyNameText = 2;

		public const int DetailItem = 3;

		public const int DetailText = 4;

		public const int DetailArrowSprite = 5;

		public const int LockSprite = 6;

		public const int SelectedSprite = 7;

		public const int CursorItem = 8;

		public const int DisableButton = 9;
	}

	private readonly KeySettingItemProxy Proxy;

	public CommonKeySettingRowKeyItem()
	{
		Proxy = new KeySettingItemProxy(this);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent))
		};
	}

	protected override void OnStart()
	{
		Proxy.OnStart();
	}

	protected override void OnBeforeDestroy()
	{
		Proxy.OnBeforeDestroy();
	}

	public void Refresh(KeySettingRowData data, EInputControllerType inputControllerType)
	{
		Proxy.Refresh(data, inputControllerType);
	}

	public void SetDetailItemVisible(bool visible)
	{
		Proxy.SetDetailItemVisible(visible);
	}

	public UUIText GetTitleUiText()
	{
		return GetText(0);
	}

	public UUIExtendToggle GetKeySetToggle()
	{
		return GetExtendToggle(1);
	}

	public UUIText GetKeyNameUiText()
	{
		return GetText(2);
	}

	public UUIItem GetCursorItem()
	{
		return GetItem(8);
	}

	public UUIItem GetDetailUiItem()
	{
		return GetItem(3);
	}

	public UUIText GetDetailUiText()
	{
		return GetText(4);
	}

	public UUISprite GetDetailSprite()
	{
		return GetSprite(5);
	}

	public UUISprite GetLockSprite()
	{
		return GetSprite(6);
	}

	public UUISprite GetSelectSprite()
	{
		return GetSprite(7);
	}

	public UUIButtonComponent GetCancelButton()
	{
		return GetButton(9);
	}
}
