using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using AkiClient.Game.Aki.Data.Condition.Enum;
using UnrealEngine;

public class ConditionEventPair
{
	private AiConditions? Conditions;

	public UKuroBooleanEventBinder? EventBinder;

	private BaseTagComponent? TagComponent;

	private BaseAttributeComponent? AttributeComponent;

	private readonly HashSet<int> TagTrueSet = new HashSet<int>();

	private readonly HashSet<EAttributeType> AttributeTrueSet = new HashSet<EAttributeType>();

	private readonly HashSet<int> AttributeRateTrueSet = new HashSet<int>();

	private int TrueCount;

	private int SumCount;

	private readonly List<ITagTask> AsyncTagTasks = new List<ITagTask>();

	private EAttributeType[]? ListenAttributeIds;

	private EAttributeType[]? ListenAttributeRateIds;

	private BaseTagComponent.TTagChangedCallback GetTagChangedClosure(int tagId)
	{
		return (int newCount, int changedTagId, int exactTagId, int oldCount) =>
		{
			if (Conditions.Tags[tagId].InRange((float)newCount))
			{
				if (!TagTrueSet.Contains(tagId))
				{
					TagTrueSet.Add(tagId);
					IncreaseCount();
				}
			}
			else if (TagTrueSet.Contains(tagId))
			{
				TagTrueSet.Remove(tagId);
				DecreaseCount();
			}
		};
	}

	private void OnAttrChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Conditions.Attributes[attributeId].InRange(newValue))
		{
			if (!AttributeTrueSet.Contains(attributeId))
			{
				AttributeTrueSet.Add(attributeId);
				IncreaseCount();
			}
		}
		else if (AttributeTrueSet.Contains(attributeId))
		{
			AttributeTrueSet.Remove(attributeId);
			DecreaseCount();
		}
	}

	private void OnAttrRateChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeComponent == null)
		{
			return;
		}
		if (Conditions.AttributeRateNumeratorMap.TryGetValue(attributeId, out List<int> value))
		{
			foreach (int item in value)
			{
				AiAttributeRate aiAttributeRate = Conditions.AttributeRates[item];
				float currentValue = AttributeComponent.GetCurrentValue(aiAttributeRate.Denominator);
				if (currentValue == 0f)
				{
					continue;
				}
				if (aiAttributeRate.Range.InRange(newValue / currentValue))
				{
					if (!AttributeRateTrueSet.Contains(item))
					{
						AttributeRateTrueSet.Add(item);
						IncreaseCount();
					}
				}
				else if (AttributeRateTrueSet.Contains(item))
				{
					AttributeRateTrueSet.Remove(item);
					DecreaseCount();
				}
			}
		}
		if (!Conditions.AttributeRateDenominatorMap.TryGetValue(attributeId, out List<int> value2) || newValue == 0f)
		{
			return;
		}
		foreach (int item2 in value2)
		{
			AiAttributeRate aiAttributeRate2 = Conditions.AttributeRates[item2];
			float currentValue2 = AttributeComponent.GetCurrentValue(aiAttributeRate2.Numerator);
			if (aiAttributeRate2.Range.InRange(currentValue2 / newValue))
			{
				if (!AttributeRateTrueSet.Contains(item2))
				{
					AttributeRateTrueSet.Add(item2);
					IncreaseCount();
				}
			}
			else if (AttributeRateTrueSet.Contains(item2))
			{
				AttributeRateTrueSet.Remove(item2);
				DecreaseCount();
			}
		}
	}

	public void InitConditions(SAiConditions conditions, UKuroBooleanEventBinder eventBinder, CharacterActorComponent actorComp)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		Conditions = new AiConditions(conditions);
		EventBinder = eventBinder;
		TagComponent = ((EntityComponent)actorComp).Entity.GetComponent<BaseTagComponent>();
		AttributeComponent = ((EntityComponent)actorComp).Entity.GetComponent<BaseAttributeComponent>();
		SumCount = Conditions.Tags.Count + Conditions.Attributes.Count + Conditions.AttributeRates.Count;
		BaseTagComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			foreach (KeyValuePair<int, TsFloatRange> tag in Conditions.Tags)
			{
				int key = tag.Key;
				ITagTask tagTask = component.ListenForTagAnyCountChanged(key, GetTagChangedClosure(key));
				if (tagTask != null)
				{
					AsyncTagTasks.Add(tagTask);
				}
			}
		}
		if (AttributeComponent != null)
		{
			HashSet<EAttributeType> hashSet = new HashSet<EAttributeType>();
			foreach (KeyValuePair<EAttributeType, TsFloatRange> attribute in Conditions.Attributes)
			{
				EAttributeType key2 = attribute.Key;
				hashSet.Add(key2);
			}
			if (Conditions.Attributes.Count > 0 && AttributeComponent != null)
			{
				ListenAttributeIds = new EAttributeType[hashSet.Count];
				hashSet.CopyTo(ListenAttributeIds);
				AttributeComponent.AddListeners(ListenAttributeIds, OnAttrChanged, "AiConditionEvent");
			}
			hashSet.Clear();
			foreach (AiAttributeRate attributeRate in Conditions.AttributeRates)
			{
				hashSet.Add(attributeRate.Numerator);
				hashSet.Add(attributeRate.Denominator);
			}
			if (Conditions.AttributeRates.Count > 0 && AttributeComponent != null)
			{
				ListenAttributeRateIds = new EAttributeType[hashSet.Count];
				hashSet.CopyTo(ListenAttributeRateIds);
				AttributeComponent.AddListeners(ListenAttributeRateIds, OnAttrRateChanged, "AiConditionEvent2");
			}
		}
		ResetConditions(onlyTrue: true);
	}

	public void Clear()
	{
		if (ListenAttributeIds != null)
		{
			AttributeComponent?.RemoveListeners(ListenAttributeIds, OnAttrChanged);
			ListenAttributeIds = null;
		}
		if (ListenAttributeRateIds != null)
		{
			AttributeComponent?.RemoveListeners(ListenAttributeRateIds, OnAttrRateChanged);
			ListenAttributeRateIds = null;
		}
		Conditions = null;
		if (EventBinder != null)
		{
			((FMulticastScriptDelegate)EventBinder.Callback).Clear();
			EventBinder = null;
		}
		TagComponent = null;
		AttributeComponent = null;
		TagTrueSet.Clear();
		AttributeTrueSet.Clear();
		AttributeRateTrueSet.Clear();
		TrueCount = 0;
		SumCount = 0;
		foreach (ITagTask asyncTagTask in AsyncTagTasks)
		{
			asyncTagTask.EndTask();
		}
		AsyncTagTasks.Clear();
	}

	private void IncreaseCount()
	{
		TrueCount++;
		if (Conditions.Logic == SConditionGroupType.AND)
		{
			if (TrueCount == SumCount)
			{
				EventBinder.Callback.Broadcast(true);
			}
		}
		else if (TrueCount == 1)
		{
			EventBinder.Callback.Broadcast(true);
		}
	}

	private void DecreaseCount()
	{
		TrueCount--;
		if (Conditions.Logic == SConditionGroupType.AND)
		{
			if (TrueCount == SumCount - 1)
			{
				EventBinder.Callback.Broadcast(false);
			}
		}
		else if (TrueCount == 0)
		{
			EventBinder.Callback.Broadcast(false);
		}
	}

	public void ResetConditions(bool onlyTrue = false)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		TrueCount = 0;
		if (TagComponent != null)
		{
			foreach (KeyValuePair<int, TsFloatRange> tag in Conditions.Tags)
			{
				int key = tag.Key;
				if (tag.Value.InRange((float)TagComponent.GetTagCount(key)))
				{
					TagTrueSet.Add(key);
					TrueCount++;
				}
			}
		}
		if (AttributeComponent != null)
		{
			foreach (KeyValuePair<EAttributeType, TsFloatRange> attribute in Conditions.Attributes)
			{
				EAttributeType key2 = attribute.Key;
				TsFloatRange value = attribute.Value;
				float currentValue = AttributeComponent.GetCurrentValue(key2);
				if (value.InRange(currentValue))
				{
					AttributeTrueSet.Add(key2);
					TrueCount++;
				}
			}
			int num = 0;
			foreach (AiAttributeRate attributeRate in Conditions.AttributeRates)
			{
				float currentValue2 = AttributeComponent.GetCurrentValue(attributeRate.Numerator);
				float currentValue3 = AttributeComponent.GetCurrentValue(attributeRate.Denominator);
				if (currentValue3 != 0f && attributeRate.Range.InRange(currentValue2 / currentValue3))
				{
					AttributeRateTrueSet.Add(num);
					TrueCount++;
				}
				num++;
			}
		}
		if (Conditions.Logic == SConditionGroupType.AND)
		{
			if (TrueCount == SumCount)
			{
				EventBinder.Callback.Broadcast(true);
				return;
			}
		}
		else if (TrueCount > 0)
		{
			EventBinder.Callback.Broadcast(true);
			return;
		}
		if (!onlyTrue)
		{
			EventBinder.Callback.Broadcast(false);
		}
	}
}
