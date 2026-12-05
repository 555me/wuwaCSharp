using CSharpScript.Game.Module.PhantomArena;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMapWithPhantomAreaChallenge : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		PhantomArenaBattleController.OpenPhantomArenaMapEntrance((int)data[0], true);
		Finish();
	}
}
