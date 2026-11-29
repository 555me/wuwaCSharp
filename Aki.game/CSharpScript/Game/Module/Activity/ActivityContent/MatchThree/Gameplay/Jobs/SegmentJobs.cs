using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public class SegmentJobs
{
	public readonly List<IJob> Jobs = new List<IJob>();

	public readonly BatchJob<MechanicTipEvent> MechanicTips = new BatchJob<MechanicTipEvent>(4, (IMatchThreePresentation v, List<MechanicTipEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayMechanicTipAsync(e);
	});

	public readonly BatchJob<SkillTipEvent> SkillTips = new BatchJob<SkillTipEvent>(4, (IMatchThreePresentation v, List<SkillTipEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlaySkillTipAsync(e);
	});

	public readonly BatchJob<SkillTrailEvent> SkillTrails = new BatchJob<SkillTrailEvent>(5, (IMatchThreePresentation v, List<SkillTrailEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlaySkillTrailAsync(e);
	});

	public readonly BatchJob<MechanicTrailEvent> MechanicTrails = new BatchJob<MechanicTrailEvent>(5, (IMatchThreePresentation v, List<MechanicTrailEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayMechanicTrailAsync(e);
	});

	public readonly BatchJob<RecycleTrailSettleEvent> RecycleTrailSettles = new BatchJob<RecycleTrailSettleEvent>(11, (IMatchThreePresentation v, List<RecycleTrailSettleEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayRecycleTrailSettleAsync(e);
	});

	public readonly BatchJob<ScorePopEvent> ScorePops = new BatchJob<ScorePopEvent>(10, (IMatchThreePresentation v, List<ScorePopEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayScorePopAsync(e);
	});

	public readonly BatchJob<PieceTransformEvent> Transforms = new BatchJob<PieceTransformEvent>(6, (IMatchThreePresentation v, List<PieceTransformEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayPieceTransformAsync(e);
	});

	public readonly BatchJob<PieceAttachEvent> Attaches = new BatchJob<PieceAttachEvent>(6, (IMatchThreePresentation v, List<PieceAttachEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayPieceAttachAsync(e);
	});

	public readonly BatchJob<PieceRecolorEvent> Recolors = new BatchJob<PieceRecolorEvent>(5, (IMatchThreePresentation v, List<PieceRecolorEvent> e) =>
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return v.PlayPieceRecolorAsync(e);
	});

	public readonly BoardJob Board = new BoardJob();

	public static void Pack<T>(List<T> src, BatchJob<T> dst, List<IJob> jobs)
	{
		if (src.Count != 0)
		{
			dst.Events.Clear();
			dst.Events.AddRange(src);
			jobs.Add(dst);
		}
	}

	public void PackBoard(List<PieceClearEvent> clears, List<PieceHitEvent> hits, List<PieceMoveEvent> moves)
	{
		Board.Segment.Clear();
		Board.Segment.Clears.AddRange(clears);
		Board.Segment.Hits.AddRange(hits);
		Board.Segment.Moves.AddRange(moves);
		if (!Board.Segment.IsEmpty)
		{
			Jobs.Add(Board);
		}
	}
}
