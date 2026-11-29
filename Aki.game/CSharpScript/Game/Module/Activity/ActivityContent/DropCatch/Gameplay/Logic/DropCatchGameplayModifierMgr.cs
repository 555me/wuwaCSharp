using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayModifierMgr(IGameplayLogicContext context) : DropCatchGameplayBaseMgr(context)
{
	private readonly Dictionary<IDropCatchGameplayAttribute, Dictionary<int, IDropCatchGameplayModifier>> Modifiers = new Dictionary<IDropCatchGameplayAttribute, Dictionary<int, IDropCatchGameplayModifier>>();

	private int ModifierIdCounter;

	private readonly HashSet<IDropCatchGameplayAttribute> AttrToRefresh = new HashSet<IDropCatchGameplayAttribute>();

	private readonly HashSet<int> ModifiersToDelete = new HashSet<int>();

	private readonly Dictionary<IDropCatchGameplayAttribute, int> SkillModifiers = new Dictionary<IDropCatchGameplayAttribute, int>();

	public override void Init()
	{
		Modifiers.Clear();
		ModifierIdCounter = 0;
		AttrToRefresh.Clear();
		ModifiersToDelete.Clear();
	}

	public override void OnTick(float deltaTime)
	{
		AttrToRefresh.Clear();
		foreach (KeyValuePair<IDropCatchGameplayAttribute, Dictionary<int, IDropCatchGameplayModifier>> modifier in Modifiers)
		{
			IDropCatchGameplayAttribute key = modifier.Key;
			Dictionary<int, IDropCatchGameplayModifier> value = modifier.Value;
			ModifiersToDelete.Clear();
			bool flag = false;
			foreach (KeyValuePair<int, IDropCatchGameplayModifier> item in value)
			{
				int key2 = item.Key;
				IDropCatchGameplayModifier value2 = item.Value;
				if (value2.Duration.HasValue && !(value2.Duration <= 0f))
				{
					value2.Duration -= deltaTime;
					if (value2.Duration <= 0f)
					{
						ModifiersToDelete.Add(key2);
						flag = true;
					}
				}
			}
			foreach (int item2 in ModifiersToDelete)
			{
				value.Remove(item2);
			}
			if (flag)
			{
				AttrToRefresh.Add(key);
			}
		}
		foreach (IDropCatchGameplayAttribute item3 in AttrToRefresh)
		{
			RefreshValueByAttr(item3);
		}
	}

	public int AddModifierToAttr(IDropCatchGameplayAttribute attr, EDropCatchModifierType type, float value, float? duration)
	{
		if (!Modifiers.TryGetValue(attr, out Dictionary<int, IDropCatchGameplayModifier> value2))
		{
			value2 = new Dictionary<int, IDropCatchGameplayModifier>();
			Modifiers.Add(attr, value2);
		}
		float? duration2 = duration;
		if (duration2.HasValue)
		{
			duration2 = duration2.Value * (float)TimeUtil.Instance.InverseMillisecond;
		}
		int num = ++ModifierIdCounter;
		value2.Add(num, new IDropCatchGameplayModifier
		{
			Type = type,
			Value = value,
			Duration = duration2
		});
		RefreshValueByAttr(attr);
		return num;
	}

	public void RemoveModifierFromAttr(IDropCatchGameplayAttribute attr, int modifierId)
	{
		if (Modifiers.TryGetValue(attr, out Dictionary<int, IDropCatchGameplayModifier> value))
		{
			value.Remove(modifierId);
			if (value.Count == 0)
			{
				Modifiers.Remove(attr);
			}
			RefreshValueByAttr(attr);
		}
	}

	private void RefreshValueByAttr(IDropCatchGameplayAttribute attr)
	{
		float baseValue = attr.GetBaseValue();
		Modifiers.TryGetValue(attr, out Dictionary<int, IDropCatchGameplayModifier> value);
		float num = baseValue;
		if (value != null && value.Count > 0)
		{
			float? num2 = null;
			float num3 = 1f;
			float num4 = 0f;
			foreach (IDropCatchGameplayModifier value2 in value.Values)
			{
				switch (value2.Type)
				{
				case EDropCatchModifierType.Override:
					num2 = value2.Value;
					break;
				case EDropCatchModifierType.Rate:
					num3 *= value2.Value;
					break;
				case EDropCatchModifierType.Offset:
					num4 += value2.Value;
					break;
				}
			}
			num = ((!num2.HasValue) ? ((num + num4) * num3) : num2.Value);
		}
		attr.SetFinalValue(num);
	}

	public void AddSkillModifier(IDropCatchGameplayAttribute attr, int modifierId)
	{
		if (SkillModifiers.ContainsKey(attr))
		{
			SkillModifiers[attr] = modifierId;
		}
		else
		{
			SkillModifiers.Add(attr, modifierId);
		}
	}

	public void ClearAllSkillModifiers()
	{
		foreach (KeyValuePair<IDropCatchGameplayAttribute, int> skillModifier in SkillModifiers)
		{
			RemoveModifierFromAttr(skillModifier.Key, skillModifier.Value);
		}
		SkillModifiers.Clear();
	}

	public override void Destroy()
	{
		Modifiers.Clear();
		AttrToRefresh.Clear();
		ModifiersToDelete.Clear();
	}
}
