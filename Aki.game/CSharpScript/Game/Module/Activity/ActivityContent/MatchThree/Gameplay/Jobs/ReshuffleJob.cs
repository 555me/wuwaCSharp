using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public class ReshuffleJob : IJob
{
	public int ExecutionOrder => 0;

	public UniTask ExecuteAsync(IMatchThreePresentation view)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return view.PlayReshuffleAsync();
	}
}
