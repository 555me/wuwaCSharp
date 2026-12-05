using System;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class EndSkillBehaviorParam
{
	public required Entity Entity;

	public ESkillBehaviorActionType ActionType;

	public Nullable MovementMode;

	public Nullable CollisionChannel;

	public Nullable CollisionResponse;

	public BaseSkillComponent? SummonSkillComponent;

	public int? SummonSkillId;

	public long? GameplayCue;
}
