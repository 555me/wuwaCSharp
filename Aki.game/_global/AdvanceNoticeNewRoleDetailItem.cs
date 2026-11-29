using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdvanceNoticeNewRoleDetailItem : UiPanelBase
{
	private class EComponent
	{
		public const int NameText = 0;

		public const int UpItem = 1;

		public const int StarLayout = 2;

		public const int IconTexture = 3;

		public const int IconBgSprite = 4;

		public const int IconSprite = 5;

		public const int BtnLook = 6;

		public const int JumpBtnRoot = 7;
	}

	private SimpleGenericLayout? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUISprite)),
			(2, typeof(UUIHorizontalLayout)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(2));
		GetItem(1).SetUIActive(false);
	}

	public void Refresh(int subTabId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AdvertisingTabCharacter advertisingTabCharacterById = AdvanceNoticeConfig.Instance.GetAdvertisingTabCharacterById(subTabId);
		if (advertisingTabCharacterById.Type == 1)
		{
			RefreshRoleItem(advertisingTabCharacterById);
		}
		else
		{
			RefreshWeaponItem(advertisingTabCharacterById);
		}
	}

	private void RefreshRoleItem(AdvertisingTabCharacter config)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		GetText(0).ShowTextNew(config.NameText);
		UUITexture texture2 = GetTexture(3);
		UUISprite sprite2 = GetSprite(4);
		SetTextureByPath(config.ElementIconPath, texture2);
		SetSpriteByPath(config.ElementBgIconPath, sprite2, setSize: false);
		UpdateQuality(config.QualityId);
	}

	private void RefreshWeaponItem(AdvertisingTabCharacter config)
	{
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		GetText(0).ShowTextNew(config.NameText);
		int qualityId = config.QualityId;
		string resourceId = AdvanceNoticeDefine.starToWeaponGachaBgResourceId[qualityId];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
		SetSpriteByPath(config.WeaponTypeIconPath, GetSprite(5), setSize: false);
		UpdateQuality(qualityId);
	}

	private void UpdateQuality(int quality)
	{
		StarLayout.RebuildLayout(quality);
	}
}
