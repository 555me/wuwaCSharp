using CSharpScript.Game.Module.Roguelike;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskRogueActivity : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeController.Instance.OpenRoguelikeActivityView();
		Finish();
	}
}
