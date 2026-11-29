using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Pawn.Controllers;

public class InteractEntity
{
	private const int AdvicePriority = -100;

	private const int MinPriority = -9999;

	public readonly bool IsAdvice;

	private readonly Entity? Entity;

	private readonly BaseActorComponent? ActorComp;

	public int? EntityId;

	public float InteractRange;

	private int PriorityInternal;

	public List<int> DirectOptionInstanceIds = new List<int>();

	public List<string?> DirectOptionNames = new List<string>();

	public List<string?> DirectOptionConditionIcon = new List<string>();

	public List<bool> DirectOptionGray = new List<bool>();

	public int Priority
	{
		get
		{
			if (Entity == null)
			{
				return -9999;
			}
			if (IsAdvice)
			{
				Vector actorLocationProxy = ActorComp.ActorLocationProxy;
				Vector actorLocationProxy2 = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
				double num = Vector.Distance(actorLocationProxy, actorLocationProxy2);
				PriorityInternal = (int)(MathCommon.Clamp(num / (double)InteractRange, 0.0, 1.0) * -100.0);
			}
			return PriorityInternal;
		}
	}

	public InteractEntity(Entity entity)
	{
		Entity = entity;
		EntityId = ((ObjectBase)(entity?)).Id;
		IsAdvice = entity.GetComponent<CreatureDataComponent>().GetAdviceInfo() != null;
		ActorComp = entity.GetComponent<BaseActorComponent>();
		DirectOptionInstanceIds = new List<int>();
		DirectOptionNames = new List<string>();
	}

	public Entity GetEntity()
	{
		return Entity;
	}
}
