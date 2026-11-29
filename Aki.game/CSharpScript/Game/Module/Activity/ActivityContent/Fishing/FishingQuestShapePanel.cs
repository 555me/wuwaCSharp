using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingQuestShapePanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int GirdListItem = 0;

		public const int GirdItem = 1;

		public const int FishingIconTexture = 2;

		public const int LockItem = 3;

		public const int ColorItem = 4;
	}

	private float GirdWidth;

	private float GirdHeight;

	private float InitialGirdOffsetX;

	private float InitialGirdOffsetY;

	private readonly List<FishingQuestShapePanelItem> GirdList = new List<FishingQuestShapePanelItem>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(1);
		GirdWidth = item.Width;
		GirdHeight = item.Height;
		InitialGirdOffsetX = item.GetAnchorOffsetX();
		InitialGirdOffsetY = item.GetAnchorOffsetY();
		item.SetUIActive(false);
	}

	public void RefreshPanel(int itemId, bool isUnlock = true)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
		FishingConfig instance = FishingConfig.Instance;
		FishingItem value = fishingItemConfig.Value;
		FishingGridItemShape fishingShapeConfig = instance.GetFishingShapeConfig(value.Shap);
		IntArray[] array = fishingShapeConfig.FillState();
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		for (int i = 0; i < array.Length; i++)
		{
			IntArray val = array[i];
			for (int j = 0; j < val.ArrayIntLength; j++)
			{
				if (val.ArrayInt(j) == 1)
				{
					num = ((num == -1) ? i : Math.Min(num, i));
					num2 = ((num2 == -1) ? i : Math.Max(num2, i));
					num3 = ((num3 == -1) ? j : Math.Min(num3, j));
					num4 = ((num4 == -1) ? j : Math.Max(num4, j));
				}
			}
		}
		List<FishingQuestShapePanelItem> girdList = GirdList;
		foreach (FishingQuestShapePanelItem item2 in girdList)
		{
			item2.SetUiActive(visibility: false);
		}
		RefreshAllGird(array, num, num3);
		float width = (float)(num4 - num3 + 1) * GirdWidth;
		float height = (float)(num2 - num + 1) * GirdHeight;
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetWidth(width);
		((UUIItem)texture).SetHeight(height);
		UUIItem? item = GetItem(0);
		item.SetWidth(width);
		item.SetHeight(height);
		value = fishingItemConfig.Value;
		string sprite = value.Sprite;
		foreach (FishingQuestShapePanelItem item3 in girdList)
		{
			value = fishingItemConfig.Value;
			item3.SetGirdSprite(value.Category, sprite);
		}
		value = fishingItemConfig.Value;
		SetTextureByPath(value.Pic, texture);
		SetTextureMaterialActive(isUnlock);
		GetItem(3).SetUIActive(!isUnlock);
		GetItem(4).useChangeColor = isUnlock;
	}

	private void SetTextureMaterialActive(bool value)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (value)
		{
			((UUIBatchGeometryRenderable)GetTexture(2)).SetCustomMaterialScalarParameter(FishingDefine.materialProgressName, 1f);
		}
		else
		{
			((UUIBatchGeometryRenderable)GetTexture(2)).SetCustomMaterialScalarParameter(FishingDefine.materialProgressName, 0f);
		}
	}

	private void RefreshAllGird(IReadOnlyList<IntArray> targetList, int minValidRow, int minValidCol)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = 0; i < targetList.Count; i++)
		{
			IntArray val = targetList[i];
			for (int j = 0; j < val.ArrayIntLength; j++)
			{
				if (val.ArrayInt(j) == 1)
				{
					SetShapePanelItem(num++, i - minValidRow, j - minValidCol);
				}
			}
		}
	}

	private void SetShapePanelItem(int index, int rowIndex, int columnIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		FishingQuestShapePanelItem fishingQuestShapePanelItem = null;
		float anchorOffsetX = InitialGirdOffsetX + (float)columnIndex * GirdWidth;
		float anchorOffsetY = InitialGirdOffsetY - (float)rowIndex * GirdHeight;
		if (GirdList.Count > index)
		{
			fishingQuestShapePanelItem = GirdList[index];
			fishingQuestShapePanelItem.SetUiActive(visibility: true);
		}
		else
		{
			UUIItem val = LguiUtil.Instance.CopyItem(GetItem(1), (USceneComponent?)(object)GetItem(0));
			fishingQuestShapePanelItem = new FishingQuestShapePanelItem();
			fishingQuestShapePanelItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
			GirdList.Add(fishingQuestShapePanelItem);
		}
		fishingQuestShapePanelItem.GetRootItem().SetAnchorOffsetX(anchorOffsetX);
		fishingQuestShapePanelItem.GetRootItem().SetAnchorOffsetY(anchorOffsetY);
	}
}
