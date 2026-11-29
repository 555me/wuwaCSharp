using AkiClient.Game.Aki.Scene.NewGacha.BP;
using UnrealEngine;

public interface IPersonalRoleSequencePlayContext
{
	int RoleConfigId { get; set; }

	ALevelSequenceActor SequenceActor { get; set; }

	AActor SceneSequenceCamera { get; set; }

	BP_UpdateInteract_C UpdateInteractBp { get; set; }
}
