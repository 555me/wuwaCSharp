using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffIntroduce : UiPanelBase
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int BackgroundTexture = 1;

		public const int LevelText = 2;

		public const int NameText = 3;

		public const int TipsText = 4;

		public const int IconTexture = 5;

		public const int QualityBlueNiagara = 6;

		public const int LockSprite = 7;

		public const int QualitySprite = 8;

		public const int QualityPurpleNiagara = 9;

		public const int QualityGoldNiagara = 10;
	}

	private const float GRAY_ALPHA = 0.3f;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUINiagara));
		num2++;
		span[num2] = (10, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(8);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public void RefreshByCustomData(IMowingBuffIntroduceData data)
	{
		UUIText text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.LevelTextId != null);
		}
		if (!string.IsNullOrEmpty(data.LevelTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.LevelTextId, data.LevelTextArgs);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.NameTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.TipsTextId, data.TipsArgs);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data.BackgroundPath != null);
		}
		if (!string.IsNullOrEmpty(data.BackgroundPath))
		{
			SetTextureByPath(data.BackgroundPath, texture);
		}
		UUITexture texture2 = GetTexture(5);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(data.IconPath != null);
		}
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, texture2);
		}
		RefreshNiagaraByEnum(data.HexColor);
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsUnlock);
		}
		if (text != null)
		{
			bool flag = !data.IsUnlock;
			Nullable val = null;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetIsGray(!data.IsUnlock);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetAlpha(data.IsUnlock ? 1f : 0.3f);
		}
	}

	private void RefreshNiagaraByEnum(string enumValue)
	{
		UUINiagara? uiNiagara = GetUiNiagara(6);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(enumValue == EMowingBuffQualityHexColor.Blue.ToString());
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(9);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(enumValue == EMowingBuffQualityHexColor.Purple.ToString());
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(10);
		if (uiNiagara3 != null)
		{
			((UUIItem)uiNiagara3).SetUIActive(enumValue == EMowingBuffQualityHexColor.Gold.ToString());
		}
	}

	private void OnClickToggle(EToggleState _)
	{
	}
}
