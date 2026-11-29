using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public interface IJob
{
	int ExecutionOrder { get; }

	UniTask ExecuteAsync(IMatchThreePresentation presenter);
}
