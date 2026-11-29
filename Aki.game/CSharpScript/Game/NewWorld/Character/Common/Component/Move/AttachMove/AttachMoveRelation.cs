using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;

public class AttachMoveRelation
{
	public string Key = "";

	public CharacterActorComponent? Leader;

	public BaseActorComponent? FollowerActor;

	public BaseMoveComponent? FollowerMoveComp;

	public int LeaderEntityId;

	public int FollowerEntityId;

	public Action? StopFn;
}
