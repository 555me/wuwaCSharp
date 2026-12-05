using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Utils;

public class AttributeChangedTrigger : Trigger
{
	protected ETriggerTargetType TargetType;

	protected EAttributeType AttributeId;

	public AttributeChangedTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		AttributeId = (EAttributeType)Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0");
	}

	protected override void OnActive()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			AbilityEvent.Instance.Add(target, EAbilityEventName.OnAttributeChange, (long)AttributeId, new Action<EAttributeType, Entity, float, float>(OnEvent));
		}
		switch (TargetType)
		{
		case ETriggerTargetType.Self:
		{
			CharacterTriggerComponent? ownerTriggerComp2 = OwnerTriggerComp;
			TriggerEventOnActive((ownerTriggerComp2 != null) ? ((EntityComponent)ownerTriggerComp2).Entity : null);
			break;
		}
		case ETriggerTargetType.LocalFormation:
		case ETriggerTargetType.AllFormation:
		{
			bool onlyMyRole = TargetType == ETriggerTargetType.LocalFormation;
			{
				foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole))
				{
					TriggerEventOnActive((Entity?)(object)teamEntity.Entity);
				}
				break;
			}
		}
		case ETriggerTargetType.Enemy:
			break;
		}
	}

	protected override void OnInactive()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target != null)
		{
			AbilityEvent.Instance.Remove(target, EAbilityEventName.OnAttributeChange, (long)AttributeId, new Action<EAttributeType, Entity, float, float>(OnEvent));
		}
	}

	protected void OnEvent(EAttributeType _, Entity target, float newValue, float oldValue)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["Target"] = target,
				["NewValue"] = newValue,
				["OldValue"] = oldValue
			});
		}
	}

	private void TriggerEventOnActive(Entity? entity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent baseAttributeComponent = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent != null && entity != null)
		{
			float currentValue = baseAttributeComponent.GetCurrentValue(AttributeId);
			OnEvent(AttributeId, entity, currentValue, currentValue);
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
