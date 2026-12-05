using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Point;

public abstract class ItemInspectPointManager
{
	private readonly Dictionary<int, ItemInspectPoint> TagIdToPointMap = new Dictionary<int, ItemInspectPoint>();

	private int MaxValidCount;

	private int CheckedValidCount;

	public abstract void Init(ISequenceUnlockPoints config);

	protected ItemInspectPoint CreatePoint(IInteractPoint config)
	{
		ItemInspectPoint itemInspectPoint = new ItemInspectPoint();
		itemInspectPoint.EffectConfigs = config.InteractEffects;
		int key = (itemInspectPoint.TagId = config.Tag);
		itemInspectPoint.CancelTrace = config.CancelRaycast == true;
		itemInspectPoint.ProtectTime = config.ProtectTime.GetValueOrDefault();
		itemInspectPoint.InteractionConfig = (IInteractPointInteraction?)(object)config.InteractionConfig;
		TagIdToPointMap[key] = itemInspectPoint;
		if (itemInspectPoint.IsValid = config.IsValidPoint)
		{
			MaxValidCount++;
		}
		return itemInspectPoint;
	}

	protected virtual bool IsCurrentStageComplete()
	{
		return false;
	}

	public int GetMaxValidCount()
	{
		return MaxValidCount;
	}

	public int GetCheckedValidCount()
	{
		return CheckedValidCount;
	}

	public ItemInspectPoint? GetPoint(int tagId)
	{
		if (TagIdToPointMap.TryGetValue(tagId, out ItemInspectPoint value))
		{
			return value;
		}
		return null;
	}

	public bool CheckPoint(int tagId)
	{
		if (!TagIdToPointMap.TryGetValue(tagId, out ItemInspectPoint value))
		{
			return false;
		}
		if (value.IsChecked)
		{
			return false;
		}
		value.IsChecked = true;
		CheckedValidCount++;
		return IsCurrentStageComplete();
	}

	public virtual Nullable GetCurrentStageInteractionType()
	{
		return null;
	}

	public virtual ItemInspectPoint? GetCurrentStageDragPoint()
	{
		return null;
	}

	public virtual List<IInteractEffect>? GetCurrentStageEnterEffects()
	{
		return null;
	}

	public virtual bool ShouldResetAfterCurrentStageEnd()
	{
		return false;
	}

	public virtual bool HasNextStage()
	{
		return false;
	}

	public virtual bool AdvanceToNextStage()
	{
		return false;
	}

	public virtual void ActivateCurrentStage()
	{
	}
}
