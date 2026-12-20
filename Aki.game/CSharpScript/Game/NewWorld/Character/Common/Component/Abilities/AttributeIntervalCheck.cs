using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class AttributeIntervalCheck
{
	public EAttributeType ListenAttributeId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public Nullable MaxAttributeId { get; private set; }

	public float LowerBound { get; set; }

	public float UpperBound { get; set; }

	public bool IsPerTenThousand { get; }

	public AttributeIntervalCheck(EAttributeType listenId, float lowerBound, float upperBound, bool isPerTenThousandth)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ListenAttributeId = listenId;
		LowerBound = lowerBound;
		UpperBound = upperBound;
		IsPerTenThousand = isPerTenThousandth;
		if (IsPerTenThousand && CharacterAttributeTypes.attributeIdsWithMax.TryGetValue(ListenAttributeId, out var value))
		{
			MaxAttributeId = value;
		}
	}

	public bool CheckListenActiveness(float newValue, BaseAttributeComponent listenAttributeComponent)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPerTenThousand)
		{
			if (newValue <= UpperBound)
			{
				return newValue > LowerBound;
			}
			return false;
		}
		if (!MaxAttributeId.HasValue)
		{
			return false;
		}
		float currentValue = listenAttributeComponent.GetCurrentValue(MaxAttributeId.Value);
		float num = newValue / currentValue * 10000f;
		if (num <= UpperBound)
		{
			return num > LowerBound;
		}
		return false;
	}

	public bool CheckActiveness(BaseAttributeComponent? targetAttributeComponent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (targetAttributeComponent == null)
		{
			return false;
		}
		float currentValue = targetAttributeComponent.GetCurrentValue(ListenAttributeId);
		if (!IsPerTenThousand)
		{
			if (currentValue <= UpperBound)
			{
				return currentValue > LowerBound;
			}
			return false;
		}
		if (!MaxAttributeId.HasValue)
		{
			return false;
		}
		float currentValue2 = targetAttributeComponent.GetCurrentValue(MaxAttributeId.Value);
		float num = currentValue / currentValue2 * 10000f;
		if (num <= UpperBound)
		{
			return num > LowerBound;
		}
		return false;
	}

	public string GetDebugString()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		string value = ((object)ListenAttributeId/*cast due to constrained. prefix*/).ToString();
		Nullable maxAttributeId = MaxAttributeId;
		string text = (maxAttributeId.HasValue ? ((object)maxAttributeId.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null);
		string value2 = (IsPerTenThousand ? (UpperBound * 0.0001f * 100f + "%") : UpperBound.ToString(CultureInfo.InvariantCulture));
		string value3 = (IsPerTenThousand ? (LowerBound * 0.0001f * 100f + "%") : LowerBound.ToString(CultureInfo.InvariantCulture));
		return $"属性{value}位于{((!string.IsNullOrEmpty(text)) ? (text + "的") : "")}{value3}~{value2}之间";
	}
}
