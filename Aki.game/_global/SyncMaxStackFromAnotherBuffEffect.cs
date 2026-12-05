using System;

public class SyncMaxStackFromAnotherBuffEffect : BuffEffect
{
	private long SourceBuffId;

	public SyncMaxStackFromAnotherBuffEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			SourceBuffId = long.Parse(extraEffectParameters_[0]);
		}
	}

	public override void OnCreated()
	{
		if (OwnerEntity != null)
		{
			AbilityEvent.Instance.Add(OwnerEntity, EAbilityEventName.OnBuffMaxStackModifier, SourceBuffId, new Action<long>(OnBuffMaxStackModifier));
		}
		SyncMaxStack();
	}

	public override void OnRemoved(bool bPremature)
	{
		if (OwnerEntity != null)
		{
			AbilityEvent.Instance.Remove(OwnerEntity, EAbilityEventName.OnBuffMaxStackModifier, SourceBuffId, new Action<long>(OnBuffMaxStackModifier));
		}
		OwnerBuffComponent?.RemoveBuffStackModifier(BuffId, ActiveHandleId);
	}

	protected void OnBuffMaxStackModifier(long buffId)
	{
		SyncMaxStack();
	}

	private void SyncMaxStack()
	{
		if (OwnerBuffComponent != null)
		{
			int? num = OwnerBuffComponent.CalculateBuffStackMax(SourceBuffId);
			if (num.HasValue)
			{
				OwnerBuffComponent.AddBuffStackModifier(BuffId, ActiveHandleId, num.Value, EBuffStackModifierType.Override);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"同步buff[{SourceBuffId}]的最大层数";
	}
}
