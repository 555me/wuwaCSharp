using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlViewCost : UiPanelBase
{
	private enum EComponents
	{
		SprWeight,
		TextWeight,
		SprRedWeight
	}

	private int ConfigId = -1;

	private EDangoBrawlItemType ItemType = EDangoBrawlItemType.Bag;

	private UUIText? TextWeight => GetText(1);

	private UUISprite? SprWeight => GetSprite(0);

	private UUISprite? SprWeightRed => GetSprite(2);

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void BindData(int configId)
	{
		ConfigId = configId;
		ItemType = DangoBrawlConfig.Instance.GetItemConfigTypeById(ConfigId);
		RefreshView();
	}

	public void RefreshView()
	{
		if (ConfigId <= 0 || ItemType != EDangoBrawlItemType.Weapon)
		{
			SetUiActive(visibility: false);
			return;
		}
		RefreshWeightText();
		SetUiActive(visibility: true);
	}

	public void RefreshOverLimitView(bool isOverLimit)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UUIText? textWeight = TextWeight;
		if (textWeight != null)
		{
			textWeight.SetFontOutlineColor(FColor.FromHex(isOverLimit ? "#822631" : "#155F8E"));
		}
		UUISprite? sprWeight = SprWeight;
		if (sprWeight != null)
		{
			((UUIItem)sprWeight).SetUIActive(!isOverLimit);
		}
		UUISprite? sprWeightRed = SprWeightRed;
		if (sprWeightRed != null)
		{
			((UUIItem)sprWeightRed).SetUIActive(isOverLimit);
		}
	}

	private void RefreshWeightText()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(ConfigId);
		if (dangoBrawlItemById.HasValue)
		{
			UUIText? textWeight = TextWeight;
			if (textWeight != null)
			{
				DangoBrawlItem value = dangoBrawlItemById.Value;
				textWeight.SetText(value.Cost.ToString(), true);
			}
		}
	}
}
