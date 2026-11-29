using System;
using System.Collections.Generic;

public class ExtraEffectModifyBuffMaxStack(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] InvolvedBuffIds = Array.Empty<long>();

	protected int[] StackValues = Array.Empty<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			return;
		}
		List<long> list = new List<long>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			string[] array = extraEffectParameters_[i].Split('#');
			if (array.Length >= 2)
			{
				list.Add(long.Parse(array[0]));
				list2.Add(int.Parse(array[1]));
			}
		}
		InvolvedBuffIds = list.ToArray();
		StackValues = list2.ToArray();
	}

	public override void OnCreated()
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null)
		{
			for (int i = 0; i < InvolvedBuffIds.Length; i++)
			{
				ownerBuffComponent.AddBuffStackModifier(InvolvedBuffIds[i], ActiveHandleId, StackValues[i], EBuffStackModifierType.Incremental);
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
		if (ownerBuffComponent != null && InvolvedBuffIds.Length != 0)
		{
			long[] involvedBuffIds = InvolvedBuffIds;
			foreach (long targetBuffId in involvedBuffIds)
			{
				ownerBuffComponent.RemoveBuffStackModifier(targetBuffId, ActiveHandleId);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return string.Concat("修改buff" + string.Join(",", InvolvedBuffIds), " 修改层数", string.Join(",", StackValues));
	}
}
