using System;
using Aki.Protocol;

public class AttributeSnapshot : IAttributeSet
{
	private readonly float[][] BaseValuesBySeg = BaseAttributeComponent.CreateNumberSegContainer();

	private readonly float[][] CurrentValuesBySeg = BaseAttributeComponent.CreateNumberSegContainer();

	public float GetBaseValue(EAttributeType attrId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		return BaseValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]];
	}

	public float GetCurrentValue(EAttributeType attrId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		return CurrentValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]];
	}

	internal void SetCurrentValue(EAttributeType attrId, float value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		CurrentValuesBySeg[CharacterAttributeTypes.segmentOfAttr[(int)attrId]][CharacterAttributeTypes.localIndexOfAttr[(int)attrId]] = value;
	}

	internal void CopyFrom(float[][] baseValuesBySeg, float[][] currentValuesBySeg)
	{
		for (int i = 0; i < CharacterAttributeTypes.SEGMENT_COUNT; i++)
		{
			Array.Copy(baseValuesBySeg[i], BaseValuesBySeg[i], BaseValuesBySeg[i].Length);
			Array.Copy(currentValuesBySeg[i], CurrentValuesBySeg[i], CurrentValuesBySeg[i].Length);
		}
	}
}
