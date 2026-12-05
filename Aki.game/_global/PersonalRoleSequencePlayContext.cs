using AkiClient.Game.Aki.Scene.NewGacha.BP;
using UnrealEngine;

public class PersonalRoleSequencePlayContext : IPersonalRoleSequencePlayContext
{
	public int RoleConfigId { get; set; }

	public ALevelSequenceActor SequenceActor { get; set; }

	public AActor SceneSequenceCamera { get; set; }

	public BP_UpdateInteract_C UpdateInteractBp { get; set; }
}
