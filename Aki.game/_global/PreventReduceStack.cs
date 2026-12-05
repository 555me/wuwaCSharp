using System;

public class PreventReduceStack(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] InvolvedBuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			InvolvedBuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				InvolvedBuffIds[i] = long.Parse(array[i]);
			}
		}
	}

	public override void OnCreated()
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null)
		{
			long[] involvedBuffIds = InvolvedBuffIds;
			foreach (long buffId in involvedBuffIds)
			{
				ownerBuffComponent.AddBuffRoutineExpirationLock(buffId);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null)
		{
			long[] involvedBuffIds = InvolvedBuffIds;
			foreach (long buffId in involvedBuffIds)
			{
				ownerBuffComponent.RemoveBuffRoutineExpirationLock(buffId);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return "阻止buff" + string.Join(",", InvolvedBuffIds) + "随时间自然衰减";
	}
}
