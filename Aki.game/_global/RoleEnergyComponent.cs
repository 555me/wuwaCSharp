using Aki.Protocol;

public class RoleEnergyComponent : EntityComponent
{
	private CharacterActorComponent? ActorComponent;

	private BaseAttributeComponent? AttributeComponent;

	private bool EnableRefreshStarScarByEnergy = true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		AttributeComponent?.AddListeners(RoleEnergyConstants.energyAttrIds, RefreshStarScarMaterialProperty, "RoleEnergyComponent");
		RefreshStarScarMaterialProperty((EAttributeType)0, 0f, 0f);
		return true;
	}

	protected override bool OnEnd()
	{
		AttributeComponent?.RemoveListeners(RoleEnergyConstants.energyAttrIds, RefreshStarScarMaterialProperty);
		return true;
	}

	private void RefreshStarScarMaterialProperty(EAttributeType attribute, float newValue, float oldValue)
	{
		RefreshStarScarMaterial();
	}

	public void RefreshStarScarMaterial()
	{
		if (EnableRefreshStarScarByEnergy)
		{
			float num = AttributeComponent?.GetCurrentValue((EAttributeType)60) ?? 0f;
			float num2 = AttributeComponent?.GetCurrentValue((EAttributeType)59) ?? 1f;
			ActorComponent?.Actor?.CharRenderingComponent?.SetStarScarEnergy(num / num2);
		}
	}

	public void SetEnableRefreshStarScarByEnergy(bool enable)
	{
		EnableRefreshStarScarByEnergy = enable;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleEnergyComponent roleEnergyComponent = (RoleEnergyComponent)(object)componentTemplate;
		if (roleEnergyComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (roleEnergyComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		EnableRefreshStarScarByEnergy = roleEnergyComponent.EnableRefreshStarScarByEnergy;
		return true;
	}
}
