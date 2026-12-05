using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public interface IMatchThreePresentation
{
	UniTask PlaySwapAsync(GridPosition a, GridPosition b);

	UniTask PlaySwapFailAsync(GridPosition a, GridPosition b);

	UniTask PlayBoardAsync(BoardSegment board);

	UniTask PlayMechanicTipAsync(IReadOnlyList<MechanicTipEvent> tips);

	UniTask PlaySkillTipAsync(IReadOnlyList<SkillTipEvent> tips);

	UniTask PlayPieceTransformAsync(IReadOnlyList<PieceTransformEvent> transforms);

	UniTask PlayPieceAttachAsync(IReadOnlyList<PieceAttachEvent> attaches);

	UniTask PlayPieceRecolorAsync(IReadOnlyList<PieceRecolorEvent> recolors);

	UniTask PlaySkillTrailAsync(IReadOnlyList<SkillTrailEvent> trails);

	UniTask PlayMechanicTrailAsync(IReadOnlyList<MechanicTrailEvent> trails);

	UniTask PlayRecycleTrailSettleAsync(IReadOnlyList<RecycleTrailSettleEvent> settles);

	UniTask PlayScorePopAsync(IReadOnlyList<ScorePopEvent> pops);

	UniTask PlayReshuffleAsync();
}
