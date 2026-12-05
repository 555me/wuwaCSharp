using UnrealEngine;

public class VehicleMontageComponent : BaseMontageComponent
{
	public VehicleAnimationComponent? AnimationComponent;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		AnimationComponent = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
		if (!base.OnStart())
		{
			return false;
		}
		return true;
	}

	public override UAnimInstance? GetMainAnimInstance()
	{
		return AnimationComponent.MainAnimInstance;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((VehicleMontageComponent)(object)componentTemplate).AnimationComponent == null)
		{
			AnimationComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimationComponent), "AnimationComponent"))
		{
			return false;
		}
		return true;
	}
}
