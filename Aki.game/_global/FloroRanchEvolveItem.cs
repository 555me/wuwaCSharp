using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchEvolveItem : UiPanelBase
{
	private class EComponent
	{
		public const int ProgressSprite = 0;

		public const int LevelText = 1;

		public const int LineItem = 2;

		public const int LineRoot = 3;
	}

	private const int LINE_ROTATOR_YAW_OFFSET = 180;

	private UUIItem TemplateItem;

	private readonly List<UUIItem> LineItemList = new List<UUIItem>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TemplateItem = GetItem(2);
		TemplateItem.SetUIActive(false);
	}

	public void Refresh(FloroRanchEvolveData? evolveData)
	{
		if (evolveData == null)
		{
			GetRootItem().SetUIActive(false);
			return;
		}
		GetRootItem().SetUIActive(true);
		GetText(1).SetText(evolveData.CurLevel.ToString(), true);
		GetSprite(0).SetFillAmount((float)evolveData.CurExp * 1f / (float)evolveData.ExpPerLevel);
		RefreshLineItem(evolveData);
	}

	private void RefreshLineItem(FloroRanchEvolveData evolveData)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (LineItemList.Count < evolveData.ExpPerLevel)
		{
			for (int i = LineItemList.Count; i < evolveData.ExpPerLevel; i++)
			{
				UUIItem item = CreateItem();
				LineItemList.Add(item);
			}
		}
		float num = 360f / (float)evolveData.ExpPerLevel;
		for (int j = 0; j < LineItemList.Count; j++)
		{
			UUIItem val = LineItemList[j];
			if (j >= evolveData.ExpPerLevel)
			{
				val.SetUIActive(false);
				continue;
			}
			val.SetUIActive(true);
			FRotator val2 = new FRotator(0f, 180f - num * (float)j, 0f);
			val.SetUIRelativeRotation(ref val2);
		}
	}

	private UUIItem CreateItem()
	{
		return LguiUtil.Instance.CopyItem(TemplateItem, (USceneComponent?)(object)GetItem(3));
	}
}
