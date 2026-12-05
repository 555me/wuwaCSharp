using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public sealed class BoardJob : IJob
{
	public readonly BoardSegment Segment = new BoardSegment();

	public int ExecutionOrder => 10;

	public UniTask ExecuteAsync(IMatchThreePresentation view)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return view.PlayBoardAsync(Segment);
	}
}
