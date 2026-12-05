using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleStrengthComponent : EntityComponent
{
	private const float BANNED_SPRINT_THRESHOLD_MIN = 1f;

	private const float BANNED_SPRINT_THRESHOLD_MAX = 20f;

	protected BaseTagComponent? TagComp;

	private bool BannedSprint;

	private bool IsListeningStrength;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	private void SetBannedSprint(bool banned)
	{
		if (BannedSprint != banned)
		{
			BannedSprint = banned;
			if (banned)
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用氮气.氮气耗尽"]);
			}
			else
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用氮气.氮气耗尽"]);
			}
		}
	}

	private void RegisterStrengthListener()
	{
		if (!IsListeningStrength)
		{
			IsListeningStrength = true;
			FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
		}
	}

	private void UnregisterStrengthListener()
	{
		if (IsListeningStrength)
		{
			IsListeningStrength = false;
			FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MotorcycleStrength, OnStrengthChanged);
		}
	}

	private void OnStrengthChanged(EFormationAttributeId attributeId, float newValue, float oldValue)
	{
		if (BannedSprint)
		{
			if (newValue > 20f)
			{
				SetBannedSprint(banned: false);
			}
		}
		else if (newValue < 1f)
		{
			SetBannedSprint(banned: true);
		}
	}

	private void OnVehicleDriverChange(Entity? oldDriver, Entity? newDriver)
	{
		int? num = Global.BaseCharacter?.GetEntityIdNoBlueprint();
		if (newDriver != null && ((ObjectBase)newDriver).Id == num)
		{
			RegisterStrengthListener();
			float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.MotorcycleStrength);
			if (value < 1f)
			{
				SetBannedSprint(banned: true);
			}
			else if (value > 20f)
			{
				SetBannedSprint(banned: false);
			}
		}
		else if (oldDriver != null && ((ObjectBase)oldDriver).Id == num)
		{
			UnregisterStrengthListener();
			SetBannedSprint(banned: false);
		}
	}

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (!(EntityComponent)(object)TagComp)
		{
			return false;
		}
		EventSystem.Instance.AddWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		return true;
	}

	protected override bool OnEnd()
	{
		UnregisterStrengthListener();
		EventSystem.Instance.RemoveWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleStrengthComponent motorcycleStrengthComponent = (MotorcycleStrengthComponent)(object)componentTemplate;
		if (motorcycleStrengthComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		BannedSprint = motorcycleStrengthComponent.BannedSprint;
		IsListeningStrength = motorcycleStrengthComponent.IsListeningStrength;
		return true;
	}
}
