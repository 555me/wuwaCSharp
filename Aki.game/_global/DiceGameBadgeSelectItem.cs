using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

internal sealed class DiceGameBadgeSelectItem : AutoAttachItem<DiceGameBadgeSelectItemData>
{
	private class EComponents
	{
		public const int TogCoreBadge = 0;

		public const int TexIcon = 1;

		public const int TexIconPoint = 2;

		public const int NewTag = 3;
	}

	private const float MinScale = 1f;

	private const float MaxScale = 1.5f;

	private const float MinAlpha = 0.65f;

	private const float MaxAlpha = 1f;

	private int ConfigId;

	private int Generation;

	internal UCurveFloat? MoveCurve;

	internal Action<DiceGameBadgeSelectItem>? OnClick;

	internal Action<int, int>? OnSelected;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnRefreshItem(DiceGameBadgeSelectItemData data)
	{
		ConfigId = data.ConfigId;
		Generation = data.Generation;
		string effectiveCoreBadgeIcon = DiceGameModel.Instance.GetEffectiveCoreBadgeIcon(data.ConfigId, data.ActivityId);
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!string.IsNullOrEmpty(effectiveCoreBadgeIcon));
		}
		if (!string.IsNullOrEmpty(effectiveCoreBadgeIcon) && texture != null)
		{
			SetTextureByPath(effectiveCoreBadgeIcon, texture);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.ActivityId > 0 && DiceGameModel.Instance.IsCoreBadgeNew(data.ActivityId, data.ConfigId));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(data.ConfigId > 0);
		}
	}

	protected override void OnSelectToggleClick()
	{
		if (ConfigId > 0)
		{
			OnClick?.Invoke(this);
		}
	}

	public override void OnSelect()
	{
		if (ConfigId > 0)
		{
			OnSelected?.Invoke(ConfigId, Generation);
		}
	}

	protected override void OnUnSelect()
	{
	}

	protected override void OnMoveItem()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null && MoveCurve != null && ((UnrealObject)MoveCurve).IsValid())
		{
			float num = Math.Clamp(GetCurrentMovePercentage(), 0f, 1f);
			float num2 = Math.Clamp(MoveCurve.GetFloatValue(num), 0f, 1f);
			float num3 = 1f + 0.5f * num2;
			float uIItemAlpha = 0.65f + 0.35000002f * num2;
			RootItem.SetUIItemScale(new FVector(num3, num3, 1f));
			RootItem.SetUIItemAlpha(uIItemAlpha);
		}
	}

	protected override void OnBeforeDestroy()
	{
		MoveCurve = null;
	}

	public DiceGameBadgeSelectItem()
		: base((AActor?)null)
	{
	}
}
