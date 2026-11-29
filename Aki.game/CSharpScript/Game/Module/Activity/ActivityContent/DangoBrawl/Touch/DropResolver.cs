using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DropResolver
{
	private readonly Dictionary<EDragTargetKind, DangoBrawlDropZone> DropZones = new Dictionary<EDragTargetKind, DangoBrawlDropZone>();

	public void RegisterZone(DangoBrawlDropZone zone)
	{
		DropZones[zone.Kind] = zone;
	}

	public void UnregisterZone(EDragTargetKind kind)
	{
		DropZones.Remove(kind);
	}

	public void Start()
	{
	}

	public void Stop()
	{
		DropZones.Clear();
	}

	public DangoBrawlDropZone? GetZone(EDragTargetKind kind)
	{
		if (!DropZones.TryGetValue(kind, out DangoBrawlDropZone value))
		{
			return null;
		}
		return value;
	}

	public IDangoBrawlBenchDropZoneExtra? GetBenchDropZoneExtra()
	{
		if (!DropZones.TryGetValue(EDragTargetKind.Bench, out DangoBrawlDropZone value))
		{
			return null;
		}
		return value.BenchExtra;
	}

	public static bool IsPointInItem(UUIItem item, FVector2D lguiPos)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)item).IsValid())
		{
			return false;
		}
		(float, float, float, float) uiBounds = DangoBrawlUtil.GetUiBounds(item);
		if (lguiPos.X >= uiBounds.Item1 && lguiPos.X <= uiBounds.Item2 && lguiPos.Y >= uiBounds.Item4)
		{
			return lguiPos.Y <= uiBounds.Item3;
		}
		return false;
	}

	public DragTarget? Resolve(IDragVisual visual, FVector pointerPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = DangoBrawlUtil.PointerToItemCenter(DangoBrawlUtil.PointerToLgui(pointerPos), visual.DragAnchorOffset);
		foreach (DangoBrawlDropZone value in DropZones.Values)
		{
			if (IsPointInItem(value.HitItem, val))
			{
				return value.Kind switch
				{
					EDragTargetKind.Bag => MakeBagTarget(value, visual, val), 
					EDragTargetKind.Bench => MakeBenchTarget(value, visual, val), 
					EDragTargetKind.Shop => new DragTarget
					{
						Kind = EDragTargetKind.Shop
					}, 
					_ => null, 
				};
			}
		}
		return null;
	}

	private DragTarget? MakeBagTarget(DangoBrawlDropZone zone, IDragVisual visual, FVector2D centerLgui)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PanelPos? panelPos = SnapBagLeftTopByPointer(zone.BagExtra, visual, centerLgui);
		if (!panelPos.HasValue)
		{
			return null;
		}
		return new DragTarget
		{
			Kind = EDragTargetKind.Bag,
			Bag = new DragTargetBag
			{
				LeftTopPos = panelPos.Value,
				Rotate = GetVisualRotate(visual)
			}
		};
	}

	private static DragTarget MakeBenchTarget(DangoBrawlDropZone zone, IDragVisual visual, FVector2D centerLgui)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		EDangoBrawlRotate benchDisplayRotate = DangoBrawlUtil.GetBenchDisplayRotate(visual.ConfigId, visual.Rotate);
		UUIItem draggableRootItem = visual.DraggableItem.GetDraggableRootItem();
		(int RowSize, int ColSize) boundSize = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(visual.ConfigId, visual.Rotate));
		int item = boundSize.RowSize;
		int item2 = boundSize.ColSize;
		(int RowSize, int ColSize) boundSize2 = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(visual.ConfigId, benchDisplayRotate));
		int item3 = boundSize2.RowSize;
		int item4 = boundSize2.ColSize;
		float num = ((item2 > 0) ? (draggableRootItem.GetWidth() / (float)item2) : draggableRootItem.GetWidth());
		float num2 = ((item > 0) ? (draggableRootItem.GetHeight() / (float)item) : draggableRootItem.GetHeight());
		float num3 = (float)item4 * num;
		float num4 = (float)item3 * num2;
		float num5 = centerLgui.X - num3 * 0.5f;
		float num6 = centerLgui.Y + num4 * 0.5f;
		return new DragTarget
		{
			Kind = EDragTargetKind.Bench,
			Bench = new DragTargetBench
			{
				LguiPos = new FVector2D(num5, num6),
				Rotate = benchDisplayRotate
			}
		};
	}

	private static PanelPos? SnapBagLeftTopByPointer(IDangoBrawlBagDropZoneExtra? sink, IDragVisual visual, FVector2D centerLgui)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (sink == null)
		{
			return null;
		}
		UUIItem gridContainer = sink.GetGridContainer();
		if (gridContainer == null || !((UnrealObject)gridContainer).IsValid())
		{
			return null;
		}
		int num = 136;
		(int RowSize, int ColSize) boundSize = DangoBrawlUtil.GetBoundSize(DangoBrawlUtil.RotatePanelPosList(visual.ConfigId, GetVisualRotate(visual)));
		int item = boundSize.RowSize;
		int num2 = boundSize.ColSize * num;
		int num3 = item * num;
		float num4 = centerLgui.X - (float)num2 * 0.5f;
		float num5 = centerLgui.Y + (float)num3 * 0.5f;
		FVector lGUISpaceAbsolutePosition = gridContainer.GetLGUISpaceAbsolutePosition();
		int colIndex = DangoBrawlUtil.SnapGridIndex(num4 - lGUISpaceAbsolutePosition.X, num);
		return new PanelPos(DangoBrawlUtil.SnapGridIndex(lGUISpaceAbsolutePosition.Y - num5, num), colIndex);
	}

	private static EDangoBrawlRotate GetVisualRotate(IDragVisual visual)
	{
		if (visual.TemplateType != EDangoBrawlTemplateType.Bag && visual.TemplateType != EDangoBrawlTemplateType.Item)
		{
			return EDangoBrawlRotate.Direction0;
		}
		return visual.Rotate;
	}
}
