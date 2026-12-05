using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenActorBehavior
{
	bool Initialize(IPathDrivenActorRuntimeData runtimeData);

	void PrepareCollisionBeforeSpawn(IPathDrivenActorRuntimeData runtimeData);

	void RestoreCollisionAfterSpawn(IPathDrivenActorRuntimeData runtimeData);

	void ClearCollisionBeforeRecycle(IPathDrivenActorRuntimeData runtimeData);

	void OnFinishing(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason);

	void Cleanup(IPathDrivenActorRuntimeData runtimeData);

	void OnStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated);

	void OnSpawnerStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated);

	UniTask<bool> OnTrackSwitched(IPathDrivenActorRuntimeData runtimeData, FTransformDouble fromTransform, FTransformDouble toTransform);
}
