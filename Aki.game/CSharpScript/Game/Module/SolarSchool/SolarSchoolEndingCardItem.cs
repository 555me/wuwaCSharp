using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEndingCardItem : AutoAttachItem<SolarSchoolEnding>
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int PnlLock = 2;

		public const int TexQuality = 3;

		public const int StarLayout = 4;

		public const int StarItem = 5;

		public const int TxtName = 6;

		public const int PnlSelect = 7;

		public const int PnlOffset = 8;
	}

	private const float CARD_ANGLE_DEGREES = 15f;

	private const float MIN_SCALE = 0.55f;

	private GenericLayout<SolarSchoolStarItem, bool>? StarLayout;

	private Nullable Data;

	public Action<int>? SelectCallback { get; set; }

	public Action<int>? AttachCallback { get; set; }

	public Func<bool>? CanClickCallback { get; set; }

	public UCurveFloat? MoveCurve { get; set; }

	public float ItemSpacing { get; set; }

	public float SelectedItemSpacing { get; set; }

	public int MaxHierarchyIndex { get; set; }

	public SolarSchoolEndingCardItem(AActor? actor = null)
		: base(actor)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanClick);
		}
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(4);
		UUIItem? item = GetItem(5);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			StarLayout = new GenericLayout<SolarSchoolStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolStarItem(), val);
		}
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnRefreshItem(SolarSchoolEnding data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		string text = ((SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? data.IconMale : data.IconFemale);
		bool flag = !string.IsNullOrEmpty(text);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(text, GetTexture(1));
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetTextureByPath(GetQualityTexturePath(), GetTexture(3));
		LguiUtil.Instance.SetLocalTextNew(GetText(6), data.Desc ?? string.Empty);
		bool[] array = new bool[Math.Max(0, data.Star)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = true;
		}
		StarLayout?.RefreshByData(array);
	}

	public override void OnSelect()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (Data.HasValue)
		{
			Action<int>? selectCallback = SelectCallback;
			if (selectCallback != null)
			{
				SolarSchoolEnding value = Data.Value;
				selectCallback(value.Id);
			}
		}
	}

	protected override void OnUnSelect()
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnMoveItem()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null)
		{
			float currentPosition = GetCurrentPosition();
			float num = Math.Max(ItemSpacing, 1f);
			float num2 = Math.Abs(currentPosition);
			UCurveFloat? moveCurve = MoveCurve;
			float num3 = Math.Clamp((moveCurve != null) ? moveCurve.GetFloatValue(GetCurrentMovePercentage()) : (1f - Math.Clamp(num2 / num, 0f, 1f)), 0f, 1f);
			float num4 = 0.55f + 0.45f * num3;
			int num5 = (int)MathF.Round(num2 / num);
			int hierarchyIndex = Math.Max(0, MaxHierarchyIndex - num5);
			float num6 = -15f * num3;
			float num7 = Math.Max(SelectedItemSpacing - num, 0f);
			float anchorOffsetX = Math.Clamp(currentPosition / num, -1f, 1f) * num7 / num4;
			RootItem.SetAnchorOffsetY(0f);
			RootItem.SetUIItemScale(new FVector(num4, num4, 1f));
			UUIItem? rootItem = RootItem;
			FRotator val = new FRotator(0f, num6, 0f);
			rootItem.SetUIRelativeRotation(ref val);
			RootItem.SetHierarchyIndex(hierarchyIndex);
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetAnchorOffsetX(anchorOffsetX);
			}
		}
	}

	protected override void OnSelectToggleClick()
	{
		AttachCallback?.Invoke(GetCurrentShowItemIndex());
	}

	private bool CanClick()
	{
		return CanClickCallback?.Invoke() ?? false;
	}

	private static string GetQualityTexturePath()
	{
		return "";
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
	}
}
