using UnrealEngine;

namespace CSharpScript.Game.World.Define;

public class LoadActorInfo
{
	private const long zero = 0L;

	[StaticVariableRuleIgnore]
	public static readonly LoadActorInfo Undefined = new LoadActorInfo(0L, null, null);

	public readonly long EntityId;

	public readonly Entity? Entity;

	public readonly AActor? Actor;

	private LoadActorInfo(long entityId, Entity? entity, AActor? actor)
	{
		EntityId = entityId;
		Entity = entity;
		Actor = actor;
	}

	public bool IsValid()
	{
		if (EntityId == 0L)
		{
			return false;
		}
		if (Entity == null)
		{
			return false;
		}
		if (Actor == null)
		{
			return false;
		}
		return true;
	}

	public static LoadActorInfo Create(long entityId, Entity? entity = null, AActor? actor = null)
	{
		return new LoadActorInfo(entityId, entity, actor);
	}
}
