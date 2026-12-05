using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public class SwapFailJob : IJob
{
	private GridPosition A;

	private GridPosition B;

	public int ExecutionOrder => 0;

	public void Set(GridPosition a, GridPosition b)
	{
		A = a;
		B = b;
	}

	public UniTask ExecuteAsync(IMatchThreePresentation view)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return view.PlaySwapFailAsync(A, B);
	}
}
