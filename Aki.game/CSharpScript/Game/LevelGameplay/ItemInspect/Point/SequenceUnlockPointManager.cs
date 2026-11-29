using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Point;

public class SequenceUnlockPointManager : ItemInspectPointManager
{
	private int CurrentStageIndex;

	private readonly List<List<ItemInspectPoint>> PointGroups = new List<List<ItemInspectPoint>>();

	private readonly List<ISequenceInteractStage> StageConfigs = new List<ISequenceInteractStage>();

	public override void Init(ISequenceUnlockPoints config)
	{
		foreach (ISequenceInteractStage stage in config.Stages)
		{
			List<ItemInspectPoint> list = new List<ItemInspectPoint>();
			foreach (IInteractPoint interactPoint in stage.InteractPoints)
			{
				list.Add(CreatePoint(interactPoint));
			}
			PointGroups.Add(list);
			StageConfigs.Add(stage);
		}
	}

	protected override bool IsCurrentStageComplete()
	{
		if (CurrentStageIndex >= PointGroups.Count)
		{
			return false;
		}
		foreach (ItemInspectPoint item in PointGroups[CurrentStageIndex])
		{
			if (!item.IsChecked)
			{
				return false;
			}
		}
		return true;
	}

	public override List<IInteractEffect>? GetCurrentStageEnterEffects()
	{
		if (CurrentStageIndex < 0 || CurrentStageIndex >= StageConfigs.Count)
		{
			return null;
		}
		return StageConfigs[CurrentStageIndex].EnterStageEffects;
	}

	public override bool ShouldResetAfterCurrentStageEnd()
	{
		if (CurrentStageIndex >= 0 && CurrentStageIndex < StageConfigs.Count)
		{
			return StageConfigs[CurrentStageIndex].IsResetAfterStageEnd == true;
		}
		return false;
	}

	public override bool HasNextStage()
	{
		return CurrentStageIndex + 1 < PointGroups.Count;
	}

	public override bool AdvanceToNextStage()
	{
		if (!HasNextStage())
		{
			return false;
		}
		CurrentStageIndex++;
		return true;
	}

	public override void ActivateCurrentStage()
	{
		if (CurrentStageIndex < 0 || CurrentStageIndex >= PointGroups.Count)
		{
			return;
		}
		foreach (ItemInspectPoint item in PointGroups[CurrentStageIndex])
		{
			item.IsActive = true;
		}
	}

	public override Nullable GetCurrentStageInteractionType()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentStageIndex < 0 || CurrentStageIndex >= PointGroups.Count)
		{
			return null;
		}
		List<ItemInspectPoint> list = PointGroups[CurrentStageIndex];
		if (list == null || list.Count == 0)
		{
			return null;
		}
		IInteractPointInteraction? interactionConfig = list[0].InteractionConfig;
		if (interactionConfig == null)
		{
			return null;
		}
		return interactionConfig.Type;
	}

	public override ItemInspectPoint? GetCurrentStageDragPoint()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		if (CurrentStageIndex < 0 || CurrentStageIndex >= PointGroups.Count)
		{
			return null;
		}
		List<ItemInspectPoint> list = PointGroups[CurrentStageIndex];
		ItemInspectPoint itemInspectPoint = null;
		foreach (ItemInspectPoint item in list)
		{
			IInteractPointInteraction? interactionConfig = item.InteractionConfig;
			if (interactionConfig != null && (int)interactionConfig.Type <= 0)
			{
				if (itemInspectPoint != null)
				{
					Log.Instance.Error((ELogModule)109, (ELogAuthor)27, "物品检视，同一阶段配置了多个拖拽交互点，取第一个", new ReadOnlySpan<(string, object)>(("阶段", (object)CurrentStageIndex)));
					break;
				}
				itemInspectPoint = item;
			}
		}
		return itemInspectPoint;
	}
}
