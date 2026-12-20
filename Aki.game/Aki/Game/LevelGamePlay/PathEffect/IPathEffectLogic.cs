namespace Aki.Game.LevelGamePlay.PathEffect;

public interface IPathEffectLogic
{
	bool Start(Entity entity, IPathEffectLogicConfigBase config);

	void Tick(Entity entity, float deltaMilliseconds);

	void Stop(Entity entity);
}
