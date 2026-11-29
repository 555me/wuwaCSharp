using System;
using System.Collections.Generic;

public class ReplaceBuffOnAddEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected Dictionary<long, long> ReplaceBuffMap = new Dictionary<long, long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		ReplaceBuffMap.Clear();
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length >= 2)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			string[] array2 = extraEffectParameters_[1].Split('#');
			int num = Math.Min(array.Length, array2.Length);
			for (int i = 0; i < num; i++)
			{
				ReplaceBuffMap[long.Parse(array[i])] = long.Parse(array2[i]);
			}
		}
	}

	public override void OnCreated()
	{
		foreach (KeyValuePair<long, long> item in ReplaceBuffMap)
		{
			OwnerBuffComponent?.AddReplaceBuff(item.Key, new BuffReplace
			{
				ReplaceBuffId = item.Value,
				PreMessageId = Buff?.MessageId
			});
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		foreach (KeyValuePair<long, long> item in ReplaceBuffMap)
		{
			OwnerBuffComponent?.RemoveReplaceBuff(item.Key);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override string GetDebugEffectString()
	{
		string text = "";
		foreach (KeyValuePair<long, long> item in ReplaceBuffMap)
		{
			text += $"当添加buff {item.Key} 时替换为buff {item.Value}\n";
		}
		return text;
	}
}
