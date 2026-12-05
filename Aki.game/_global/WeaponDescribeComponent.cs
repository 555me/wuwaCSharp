using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponDescribeComponent : UiPanelBase
{
	private enum EComponent
	{
		NameText,
		UpItem,
		StarLayout,
		WeaponIconTexture,
		WeaponBgSprite,
		WeaponIconSprite
	}

	private int GachaTextureInfoId;

	private SimpleGenericLayout? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(2));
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
	}

	public void Update(int gachaTextureInfoId, bool isUp = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		GachaTextureInfoId = gachaTextureInfoId;
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(GachaTextureInfoId);
		if (gachaTextureInfo.HasValue)
		{
			GachaTextureInfo value = gachaTextureInfo.Value;
			int num;
			if (value.IdArrayLength > 0)
			{
				value = gachaTextureInfo.Value;
				num = value.GetIdArrayArray()[0];
			}
			else
			{
				num = GachaTextureInfoId;
			}
			int itemId = num;
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId);
			if (weaponConfigByItemId.HasValue)
			{
				UUIText? text = GetText(0);
				WeaponConf value2 = weaponConfigByItemId.Value;
				text.ShowTextNew(value2.WeaponName);
				GetItem(1).SetUIActive(isUp);
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GachaWeaponBg");
				SetSpriteByPath(resourcePath, GetSprite(4), setSize: false);
				value2 = weaponConfigByItemId.Value;
				UpdateWeaponIcon(value2.WeaponType);
				value2 = weaponConfigByItemId.Value;
				UpdateQuality(value2.QualityId);
			}
		}
	}

	private void UpdateQuality(int quality)
	{
		StarLayout.RebuildLayout(quality);
	}

	private void UpdateWeaponIcon(int weaponType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (Mapping weaponConf in MappingConfig.Instance.GetWeaponConfList())
		{
			Mapping current = weaponConf;
			if (weaponType == current.Value)
			{
				SetSpriteByPath(current.Icon, GetSprite(5), setSize: false);
				break;
			}
		}
	}
}
