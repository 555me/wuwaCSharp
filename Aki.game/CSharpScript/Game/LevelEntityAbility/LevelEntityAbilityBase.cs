using CSharpScript.Core.Framework;

namespace CSharpScript.Game.LevelEntityAbility;

[OverrideFunctionRoot]
public abstract class LevelEntityAbilityBase
{
	public readonly bool NeedTick;

	public readonly ELevelEntityAbilityType Type;

	public readonly EAbilityTickPhase TickPhase;

	public readonly int TickOrder;

	public readonly bool NeedTickActivate;

	public virtual bool NeedTickInternal => false;

	public LevelEntityAbilityBase(ELevelEntityAbilityType Type, EAbilityTickPhase TickPhase, int TickOrder, bool NeedTickActivate)
	{
		this.Type = Type;
		this.TickPhase = TickPhase;
		this.TickOrder = TickOrder;
		this.NeedTickActivate = NeedTickActivate;
		NeedTick = NeedTickInternal;
	}

	public virtual bool OnAddAbility(Entity entity)
	{
		return true;
	}

	public virtual bool ShouldActivate(Entity entity)
	{
		return true;
	}

	public virtual bool ShouldDeactivate(Entity entity)
	{
		return false;
	}

	[OverrideFunction]
	public virtual void OnTick(Entity entity, float deltaMilliseconds)
	{
	}

	public abstract void OnActivated(Entity entity);

	public abstract void OnDeactivated(Entity entity);

	public virtual void OnDestroy(Entity entity)
	{
	}
}
