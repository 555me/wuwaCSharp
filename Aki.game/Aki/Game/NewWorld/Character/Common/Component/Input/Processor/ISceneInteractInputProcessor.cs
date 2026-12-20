using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using AkiClient.Game.Aki.Character.Input.Structures;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public interface ISceneInteractInputProcessor
{
	ESceneInteractType InteractType { get; }

	SInputCommand? HandlePress(ISceneInteractPoint point, SceneInteractInputContext context);

	void OnPointRemoved(int pointId);

	void OnRoleChanged(EntityHandle? newRole, EntityHandle? oldRole);

	void Clear();
}
