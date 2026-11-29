using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.NewWorld.Character.Custom.Components;

public class SafetyLocationComponent : EntityComponent
{
	private LocationSafetyComponent? CompConfig;

	private bool IsMyPlayerInRange;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SafetyLocationComponent>();
		LocationSafetyComponent compConfig = (LocationSafetyComponent)((param is LocationSafetyComponent) ? param : null);
		CompConfig = compConfig;
		return true;
	}

	protected override bool OnStart()
	{
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerOverlapCallback));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnMyPlayerOverlapCallback));
		if (IsMyPlayerInRange)
		{
			OnMyPlayerOverlapCallback(isEnter: false);
		}
		return true;
	}

	private void OnMyPlayerOverlapCallback(bool isEnter)
	{
		IsMyPlayerInRange = isEnter;
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			obj = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<RoleLocationSafetyComponent>() : null);
		}
		RoleLocationSafetyComponent roleLocationSafetyComponent = (RoleLocationSafetyComponent)obj;
		if (roleLocationSafetyComponent != null)
		{
			if (isEnter)
			{
				roleLocationSafetyComponent.AddSafetyLocationConfig(((EntityComponent)this).Entity, CompConfig);
			}
			else
			{
				roleLocationSafetyComponent.RemoveSafetyLocationConfig(((EntityComponent)this).Entity);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SafetyLocationComponent safetyLocationComponent = (SafetyLocationComponent)(object)componentTemplate;
		if (safetyLocationComponent.CompConfig == null)
		{
			CompConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CompConfig), "CompConfig"))
		{
			return false;
		}
		IsMyPlayerInRange = safetyLocationComponent.IsMyPlayerInRange;
		return true;
	}
}
