using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public sealed class DiceGameBadgeDataComponent : DiceGameEntityDataComponent
{
	private Nullable ActiveMarkType;

	private bool ActivationInitialized;

	private bool IsCoreInternal;

	internal DiceGameBadgeMarkInfo? MarkInfo { get; private set; }

	internal int Level { get; private set; }

	internal bool Locked { get; private set; }

	internal int? BountyPoint { get; private set; }

	internal DiceGameBadgeTrialTaskInfo? TaskInfo { get; private set; }

	internal void SetLocked(bool locked)
	{
		Locked = locked;
	}

	internal override string GetIcon()
	{
		return DiceGamePresentationConfig.GetItemIcon(ConfId, Level);
	}

	internal override string GetEntryScoreIcon()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCore())
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(ConfId);
			object obj;
			if (!badge.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
				obj = valueOrDefault.BadgeIcon;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
		foreach (DiceGameCoreBadgeLevel coreBadgeLevel in DiceGameConfig.Instance.GetCoreBadgeLevels(ConfId))
		{
			DiceGameCoreBadgeLevel current = coreBadgeLevel;
			if (current.Level == Level)
			{
				return current.EntryScoreIcon ?? string.Empty;
			}
		}
		return string.Empty;
	}

	internal override void Refresh(DiceGameMatchUnit entityData)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBadgeUnitInfo badgeInfo = entityData.BadgeInfo;
		if (badgeInfo == null)
		{
			throw new InvalidOperationException("DiceGame badge data is required.");
		}
		base.Refresh(entityData);
		IsCoreInternal = badgeInfo.IsCore;
		Level = badgeInfo.Level;
		SetMarkInfo(NoLinq.FirstOrDefault<DiceGameBadgeMarkInfo>((IEnumerable<DiceGameBadgeMarkInfo>)badgeInfo.MarkInfoList));
		DiceGameBadgeTrialTaskInfo taskInfo = badgeInfo.TaskInfo;
		TaskInfo = ((taskInfo != null) ? taskInfo.Clone() : null);
		if (!ActivationInitialized)
		{
			ActivationInitialized = true;
			ActiveMarkType = null;
			if (MarkInfo != null && MarkInfo.MaxCount > 0 && MarkInfo.Count == MarkInfo.MaxCount)
			{
				ActiveMarkType = MarkInfo.Type;
			}
		}
	}

	internal override bool IsCore()
	{
		return IsCoreInternal;
	}

	internal void SetMarkInfo(DiceGameBadgeMarkInfo? markInfo)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		MarkInfo = ((markInfo != null) ? markInfo.Clone() : null);
		Nullable activeMarkType = ActiveMarkType;
		DiceGameBadgeMarkInfo? markInfo2 = MarkInfo;
		if (activeMarkType != ((markInfo2 != null) ? new Nullable(markInfo2.Type) : ((Nullable)null)))
		{
			ActiveMarkType = null;
		}
	}

	internal void SetBountyPoint(int? point)
	{
		BountyPoint = point;
	}

	internal void SetTask(DiceGameBadgeTrialTaskInfo task)
	{
		TaskInfo = task.Clone();
	}

	internal void ClearTrialTask()
	{
		TaskInfo = null;
	}

	internal override DiceGameBadgeMarkInfo? GetBadgeMarkInfo()
	{
		return MarkInfo;
	}

	internal override DiceGameBadgeTrialTaskInfo? GetBadgeTask()
	{
		return TaskInfo;
	}

	internal override int GetBadgeLevel()
	{
		return Level;
	}

	internal override Nullable GetActiveMarkType()
	{
		return ActiveMarkType;
	}

	internal void SetMarkActive(DiceGameBadgeMarkType type, bool active)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			ActiveMarkType = type;
		}
		else if (ActiveMarkType == (Nullable)type)
		{
			ActiveMarkType = null;
		}
	}

	internal bool IsMarkActive(DiceGameBadgeMarkType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return ActiveMarkType == (Nullable)type;
	}

	protected override void OnEnd()
	{
		ActivationInitialized = false;
		Locked = false;
		MarkInfo = null;
		ActiveMarkType = null;
		TaskInfo = null;
		BountyPoint = null;
		base.OnEnd();
	}
}
