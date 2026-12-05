using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Presenter;

public class BagHighlightPresenter
{
	private readonly ActivityDangoBrawlData Data;

	private readonly DropResolver Resolver;

	private IDangoBrawlBagDropZoneExtra? LastHighlightedSink;

	public BagHighlightPresenter(ActivityDangoBrawlData data, DropResolver resolver)
	{
		Data = data;
		Resolver = resolver;
	}

	public void Update(IDragVisual visual, DragTarget target)
	{
		DangoBrawlDropZone zone = Resolver.GetZone(EDragTargetKind.Bag);
		if (zone?.BagExtra == null || !target.Bag.HasValue)
		{
			return;
		}
		if (LastHighlightedSink != null && LastHighlightedSink != zone.BagExtra)
		{
			LastHighlightedSink.ClearHighlight();
		}
		LastHighlightedSink = zone.BagExtra;
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		if (bagpackData == null)
		{
			return;
		}
		DangoBrawlPlacementResult dangoBrawlPlacementResult = DangoBrawlPlaceUtil.EvaluatePlan(bagpackData, visual, target.Bag.Value.LeftTopPos, target.Bag.Value.Rotate, followerBestEffort: true);
		if (dangoBrawlPlacementResult.PlacedCells.Length == 0)
		{
			return;
		}
		Dictionary<int, EDangoBrawlPlaceMode> dictionary = new Dictionary<int, EDangoBrawlPlaceMode>();
		DangoBrawlFollowerVerdict[] followerVerdicts = dangoBrawlPlacementResult.FollowerVerdicts;
		for (int i = 0; i < followerVerdicts.Length; i++)
		{
			DangoBrawlFollowerVerdict dangoBrawlFollowerVerdict = followerVerdicts[i];
			dictionary[dangoBrawlFollowerVerdict.Uid] = dangoBrawlFollowerVerdict.Mode;
		}
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
		List<PanelPos> list = new List<PanelPos>(dangoBrawlPlacementResult.PlacedCells.Length);
		List<EDangoBrawlGridState> list2 = new List<EDangoBrawlGridState>(dangoBrawlPlacementResult.PlacedCells.Length);
		DangoBrawlPlacedCell[] placedCells = dangoBrawlPlacementResult.PlacedCells;
		for (int i = 0; i < placedCells.Length; i++)
		{
			DangoBrawlPlacedCell dangoBrawlPlacedCell = placedCells[i];
			if (hashSet.Add((dangoBrawlPlacedCell.Pos.RowIndex, dangoBrawlPlacedCell.Pos.ColIndex)))
			{
				EDangoBrawlPlaceMode eDangoBrawlPlaceMode = (dictionary.TryGetValue(dangoBrawlPlacedCell.OwnerUid, out var value) ? value : dangoBrawlPlacementResult.PrimaryMode);
				list.Add(dangoBrawlPlacedCell.Pos);
				list2.Add((eDangoBrawlPlaceMode == EDangoBrawlPlaceMode.Direct) ? EDangoBrawlGridState.Success : EDangoBrawlGridState.Fail);
			}
		}
		zone.BagExtra.HighlightGrids(list.ToArray(), list2.ToArray());
	}

	public void UpdateFromPointer(IDragVisual visual, FVector pointerPos)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlDropZone zone = Resolver.GetZone(EDragTargetKind.Bag);
		if (zone?.BagExtra == null)
		{
			Clear();
			return;
		}
		FVector2D lguiPos = DangoBrawlUtil.PointerToItemCenter(DangoBrawlUtil.PointerToLgui(pointerPos), visual.DragAnchorOffset);
		if (!DropResolver.IsPointInItem(zone.HitItem, lguiPos))
		{
			Clear();
			return;
		}
		DragTarget dragTarget = Resolver.Resolve(visual, pointerPos);
		if (dragTarget == null || dragTarget.Kind != EDragTargetKind.Bag || !dragTarget.Bag.HasValue)
		{
			zone.BagExtra.ClearHighlight();
		}
		else
		{
			Update(visual, dragTarget);
		}
	}

	public void Clear()
	{
		LastHighlightedSink?.ClearHighlight();
		LastHighlightedSink = null;
	}
}
