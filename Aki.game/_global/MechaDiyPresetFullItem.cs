using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaDiyPresetFullItem : SyncGridProxyAbstract<MechaDiyPresetPartItemData>
{
	private enum EComponents
	{
		PartsIconSprite,
		PartsNameTxt,
		MechaPartsItem,
		DyeColorGridLayout,
		DyeColorItemTemplate,
		ChromaItem,
		PresetEmptyPnl
	}

	private MechaDiyPresetChromaDisplayItem? ChromaDisplayItem;

	private MechaDiyPresetPartItem? PartItem;

	private GenericLayout<MechaDiyPresetDyeColorDisplayItem, MechaDiyPresetDyeColorDisplayData>? DyeColorLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ChromaDisplayItem = new MechaDiyPresetChromaDisplayItem
		{
			SkipDestroyActor = true
		};
		ChromaDisplayItem.CreateByActor(((UActorComponent)GetItem(5)).GetOwner());
		AddChild(ChromaDisplayItem);
		UUIGridLayout? gridLayout = GetGridLayout(3);
		Func<MechaDiyPresetDyeColorDisplayItem> gridProxyCreateFunction = CreateDyeColorItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		DyeColorLayout = new GenericLayout<MechaDiyPresetDyeColorDisplayItem, MechaDiyPresetDyeColorDisplayData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		PartItem = new MechaDiyPresetPartItem
		{
			SkipDestroyActor = true
		};
		PartItem.CreateByActor(((UActorComponent)GetItem(2)).GetOwner());
		AddChild(PartItem);
	}

	protected override void OnBeforeDestroy()
	{
		DyeColorLayout?.ClearChildren();
		DyeColorLayout = null;
		ChromaDisplayItem = null;
		PartItem = null;
	}

	public override void Refresh(MechaDiyPresetPartItemData data)
	{
		RefreshPartInfo(data);
		RefreshPaintContent(data);
		RefreshPaintState(data);
	}

	public override void Clear()
	{
		GetText(1).SetText(string.Empty, true);
		DyeColorLayout?.RefreshByData(Array.Empty<MechaDiyPresetDyeColorDisplayData>());
		ChromaDisplayItem?.Clear();
		RefreshPaintState(null);
	}

	private MechaDiyPresetDyeColorDisplayItem CreateDyeColorItem()
	{
		return new MechaDiyPresetDyeColorDisplayItem
		{
			SkipDestroyActor = true
		};
	}

	private void RefreshPartInfo(MechaDiyPresetPartItemData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(data.PartId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		object obj;
		if (!partConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		instance.SetLocalTextNew(text, (string?)obj);
		PartItem?.Refresh(data.PartId, !data.IsPartOwned());
	}

	private void RefreshPaintContent(MechaDiyPresetPartItemData data)
	{
		if (!data.IsPaintLimited && data.PaintFunc == EMechaPaintFunc.Dye)
		{
			DyeColorLayout?.RefreshByData(GetDyeColorData(data));
			ChromaDisplayItem?.Clear();
			return;
		}
		DyeColorLayout?.RefreshByData(Array.Empty<MechaDiyPresetDyeColorDisplayData>());
		if (!data.IsPaintLimited && data.PaintFunc == EMechaPaintFunc.Chroma)
		{
			ChromaDisplayItem?.Refresh(new MechaDiyPresetChromaDisplayData(data.ChromaId, !data.IsChromaOwned()));
		}
		else
		{
			ChromaDisplayItem?.Clear();
		}
	}

	private List<MechaDiyPresetDyeColorDisplayData> GetDyeColorData(MechaDiyPresetPartItemData data)
	{
		int num = Math.Min(data.ZoneColors.Length, MechaSystemUtil.GetDyeZoneCount());
		bool[] array = data.IsZoneColorsOwned();
		bool[] array2 = data.IsZoneColorDefault();
		List<MechaDiyPresetDyeColorDisplayData> list = new List<MechaDiyPresetDyeColorDisplayData>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = data.ZoneColors[i];
			if (num2 != 0)
			{
				list.Add(new MechaDiyPresetDyeColorDisplayData(num2, !array[i], array2[i]));
			}
		}
		return list;
	}

	private void RefreshPaintState(MechaDiyPresetPartItemData? data)
	{
		if (data == null)
		{
			((ULGUIBehaviour)GetGridLayout(3)).GetRootComponent().SetUIActive(false);
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			return;
		}
		if (data.IsPaintLimited)
		{
			((ULGUIBehaviour)GetGridLayout(3)).GetRootComponent().SetUIActive(false);
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(true);
			return;
		}
		switch (data.PaintFunc)
		{
		case EMechaPaintFunc.Dye:
			((ULGUIBehaviour)GetGridLayout(3)).GetRootComponent().SetUIActive(true);
			GetItem(5).SetUIActive(false);
			GetItem(6).SetUIActive(false);
			break;
		case EMechaPaintFunc.Chroma:
			((ULGUIBehaviour)GetGridLayout(3)).GetRootComponent().SetUIActive(false);
			GetItem(5).SetUIActive(true);
			GetItem(6).SetUIActive(false);
			break;
		}
	}
}
