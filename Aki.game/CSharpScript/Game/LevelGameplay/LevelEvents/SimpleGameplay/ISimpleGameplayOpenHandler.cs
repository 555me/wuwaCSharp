using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public interface ISimpleGameplayOpenHandler : ISimpleGameplayHandlerBase
{
	void Open(IUiGame config, OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host);
}
public interface ISimpleGameplayOpenHandler<in TConfig> : ISimpleGameplayOpenHandler, ISimpleGameplayHandlerBase where TConfig : IUiGame
{
	void Open(TConfig config, OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host);

	void ISimpleGameplayOpenHandler.Open(IUiGame config, OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host)
	{
		Open((TConfig)(object)config, parameters, host);
	}
}
