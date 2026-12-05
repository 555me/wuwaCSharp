using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Monster.Common;
using AkiClient.Game.Aki.Data.Condition.Enum;
using AkiClient.Game.Aki.Protocol;
using UnrealEngine;

public class AiConditions
{
	public Dictionary<int, TsFloatRange> Tags = new Dictionary<int, TsFloatRange>();

	public Dictionary<EAttributeType, TsFloatRange> Attributes = new Dictionary<EAttributeType, TsFloatRange>();

	public List<AiAttributeRate> AttributeRates = new List<AiAttributeRate>();

	public Dictionary<EAttributeType, List<int>> AttributeRateDenominatorMap = new Dictionary<EAttributeType, List<int>>();

	public Dictionary<EAttributeType, List<int>> AttributeRateNumeratorMap = new Dictionary<EAttributeType, List<int>>();

	public SConditionGroupType Logic;

	public AiConditions(SAiConditions aiConditions)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		Logic = (SConditionGroupType)TEnumAsByte<SConditionGroupType>.op_Implicit(aiConditions.Logic);
		Tags.EnsureCapacity(aiConditions.Tags.Num());
		Enumerator<FGameplayTag, FFloatRange> enumerator = aiConditions.Tags.GetEnumerator();
		FFloatRange value;
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out var key, out value);
				FGameplayTag val = key;
				FFloatRange val2 = value;
				Tags[GameplayTagExtensions.TagId(val)] = new TsFloatRange(TEnumAsByte<ERangeBoundTypes>.op_Implicit(val2.LowerBound.Type) == 0, val2.LowerBound.Value, val2.UpperBound.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Attributes.EnsureCapacity(aiConditions.Attributes.Num());
		Enumerator<TEnumAsByte<EAttributeType>, FFloatRange> enumerator2 = aiConditions.Attributes.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Deconstruct(out var key2, out value);
				TEnumAsByte<EAttributeType> val3 = key2;
				FFloatRange val4 = value;
				Attributes[(EAttributeType)TEnumAsByte<EAttributeType>.op_Implicit(val3)] = new TsFloatRange(TEnumAsByte<ERangeBoundTypes>.op_Implicit(val4.LowerBound.Type) == 0, val4.LowerBound.Value, val4.UpperBound.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		int num = aiConditions.AttributeRates.Num();
		AttributeRates.EnsureCapacity(num);
		for (int i = 0; i < num; i++)
		{
			AiAttributeRate aiAttributeRate = new AiAttributeRate(aiConditions.AttributeRates.Get(i));
			AttributeRates.Add(aiAttributeRate);
			if (!AttributeRateDenominatorMap.TryGetValue(aiAttributeRate.Denominator, out List<int> value2))
			{
				value2 = (AttributeRateDenominatorMap[aiAttributeRate.Denominator] = new List<int>());
			}
			value2.Add(i);
			if (!AttributeRateNumeratorMap.TryGetValue(aiAttributeRate.Numerator, out value2))
			{
				value2 = (AttributeRateNumeratorMap[aiAttributeRate.Numerator] = new List<int>());
			}
			value2.Add(i);
		}
	}
}
