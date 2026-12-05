namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenActorTickBehavior : IPathDrivenActorBehavior
{
	void Tick(IPathDrivenActorRuntimeData runtimeData, float deltaSeconds);
}
