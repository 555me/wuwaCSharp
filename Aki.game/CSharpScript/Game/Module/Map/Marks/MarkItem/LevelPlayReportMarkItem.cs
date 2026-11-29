using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class LevelPlayReportMarkItem : ConfigMarkItem
{
	public LevelPlayReportMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.LevelPlayReportMarkItemView;
	}

	protected override LevelPlayReportMarkItemView CreateView()
	{
		return new LevelPlayReportMarkItemView(this);
	}

	public bool IsPunishReportFinish()
	{
		return IsGamePlayFinishWithReward;
	}

	public bool CanGetReward()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		int relativeId = value.RelativeId;
		LevelPlayReportModel instance = LevelPlayReportModel.Instance;
		value = MarkConfig.Value;
		return instance.HaveLevelPlayReportRewardCanGet(value.RelativeDungeonId, relativeId);
	}

	public PunishReportTarget GetPunishReportTarget()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		int relativeId = value.RelativeId;
		LevelPlayReportModel instance = LevelPlayReportModel.Instance;
		value = MarkConfig.Value;
		return instance.GetLevelPlayReportTarget(value.RelativeDungeonId, relativeId);
	}

	protected override void InitIcon()
	{
		UpdateIconPath();
	}

	public override void UpdateIconPath()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MarkConfig.Value;
		IconPath = value.UnlockMarkPic;
	}
}
