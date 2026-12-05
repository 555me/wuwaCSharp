using System;

public class DynamicModifyBuffStackEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public long[] BuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			BuffIds = Array.Empty<long>();
			return;
		}
		string[] array = extraEffectParameters_[0].Split('|');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			BuffIds[i] = ((array2.Length != 0) ? long.Parse(array2[0]) : 0);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnCreated()
	{
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null)
		{
			long[] buffIds = BuffIds;
			foreach (long targetBuffId in buffIds)
			{
				ownerBuffComponent.RemoveBuffStackModifier(targetBuffId, ActiveHandleId);
			}
		}
	}
}
