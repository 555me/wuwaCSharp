using CSharpScript.Game.Common.Event;

public class ExtraEffectBehaviorControl : BuffEffect
{
	private EControlType ControlType;

	private bool IsActive;

	public ExtraEffectBehaviorControl(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		int controlType = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? int.Parse(extraEffectParameters_[0] ?? "0") : 0);
		ControlType = (EControlType)controlType;
	}

	public override void OnCreated()
	{
		if (!TryExecute(new Partial_RequirementPayload(), OwnerBuffComponent))
		{
			IsActive = false;
			OwnerBuffComponent.RemoveBuffByHandle(ActiveHandleId, -1, "怪物类型不满足条件，移除自身");
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		if (IsActive)
		{
			ApplyTaunt(addOrRemove: false);
			if (ControlType == EControlType.Tempt)
			{
				ApplyTemptation(addOrRemove: false);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		IsActive = true;
		string reason = $"被嘲讽buff {BuffId}覆盖";
		foreach (ExtraEffectBehaviorControl item in OwnerEffectManager.FilterById<ExtraEffectBehaviorControl>(EExtraEffectId.Control))
		{
			if (item != this)
			{
				OwnerBuffComponent.RemoveBuffByHandle(item.ActiveHandleId, -1, reason);
			}
		}
		ApplyTaunt(addOrRemove: true);
		if (ControlType == EControlType.Tempt)
		{
			ApplyTemptation(addOrRemove: true);
		}
		return null;
	}

	private void ApplyTaunt(bool addOrRemove)
	{
		EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.AiTauntAddOrRemove, addOrRemove, InstigatorEntityId, ActiveHandleId);
	}

	private void ApplyTemptation(bool addOrRemove)
	{
		if (addOrRemove)
		{
			BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)OwnerEntity).Id, "TemptTarget", InstigatorEntityId);
		}
		else if (BlackboardController.Instance.HasValueByEntity(((ObjectBase)OwnerEntity).Id, "TemptTarget"))
		{
			BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)OwnerEntity).Id, "TemptTarget");
		}
	}
}
