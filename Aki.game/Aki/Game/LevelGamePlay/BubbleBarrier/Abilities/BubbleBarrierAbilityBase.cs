using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

public abstract class BubbleBarrierAbilityBase : LevelEntityAbilityBase
{
	protected BubbleBarrierComponent? Component;

	protected BubbleBarrierAbilityBase(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		Component = entity.GetComponent<BubbleBarrierComponent>();
		return Component != null;
	}

	protected void SetConstantTickRequested(Entity entity, bool requested)
	{
		if (Component != null)
		{
			HashSet<ELevelEntityAbilityType> constantTickRequests = Component.RuntimeRenderContext.ConstantTickRequests;
			if (requested ? constantTickRequests.Add(Type) : constantTickRequests.Remove(Type))
			{
				EventSystem.Instance.EmitWithTarget(entity, EEventName.BubbleBarrierConstantTickChanged);
			}
		}
	}

	public override void OnDestroy(Entity entity)
	{
		SetConstantTickRequested(entity, requested: false);
		Component = null;
	}
}
