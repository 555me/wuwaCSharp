using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public class CharacterAttributeTypes : IStaticVariableResetter
{
	public enum ESegmentIndex
	{
		Normal
	}

	public readonly struct AttributeSegment
	{
		public string Name { get; }

		public ESegmentIndex Index { get; }

		public EAttributeType Base
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
		}

		public EAttributeType Max
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
		}

		public AttributeSegment(string name, ESegmentIndex index, EAttributeType baseId, EAttributeType maxId)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			Name = name;
			Index = index;
			Base = baseId;
			Max = maxId;
		}
	}

	public interface IModifier
	{
		ECalculationPolicyType Type { get; }
	}

	public interface IAddValueModifier : IModifier
	{
		float Value1 { get; }
	}

	public interface IAddRateModifier : IModifier
	{
		float Value1 { get; }
	}

	public interface IAddFromAttrModifier : IModifier
	{
		EAttributeType SourceAttributeId { get; set; }

		long SourceEntity { get; set; }

		EAttributeBasedFloatCalculationType SourceCalculationType { get; set; }

		float? SnapshotSource { get; set; }

		float? Min { get; set; }

		float? Ratio { get; set; }

		float? Max { get; set; }

		bool FloorAfterRatio { get; set; }

		float Value1 { get; set; }

		float Value2 { get; set; }
	}

	public interface IAddFromAttrRateModifier : IModifier
	{
		EAttributeType SourceAttributeId { get; }

		long SourceEntity { get; }

		EAttributeBasedFloatCalculationType SourceCalculationType { get; }

		int? SnapshotSource { get; }

		float? Min { get; }

		float? Ratio { get; }

		float? Max { get; }

		bool FloorAfterRatio { get; }

		float Value1 { get; }
	}

	public interface IOverrideValue : IModifier
	{
		float Value1 { get; }
	}

	public interface IOverrideFromAttrModifier : IModifier
	{
		Nullable SourceAttributeId { get; set; }

		long SourceEntity { get; set; }

		EAttributeBasedFloatCalculationType? SourceCalculationType { get; set; }

		float? SnapshotSource { get; set; }

		float? Min { get; set; }

		float? Ratio { get; set; }

		float? Max { get; set; }

		bool FloorAfterRatio { get; set; }

		float Value1 { get; set; }

		float Value2 { get; set; }
	}

	public class OverrideFromAttrModifier : IOverrideFromAttrModifier, IModifier
	{
		public ECalculationPolicyType Type { get; set; }

		public Nullable SourceAttributeId { get; set; }

		public long SourceEntity { get; set; }

		public EAttributeBasedFloatCalculationType? SourceCalculationType { get; set; }

		public float? SnapshotSource { get; set; }

		public float? Min { get; set; }

		public float? Ratio { get; set; }

		public float? Max { get; set; }

		public bool FloorAfterRatio { get; set; }

		public float Value1 { get; set; }

		public float Value2 { get; set; }
	}

	public interface IMultiplyMagnitude1Modifier : IModifier
	{
		float Value1 { get; set; }
	}

	public class MultiplyMagnitude1Modifier : IMultiplyMagnitude1Modifier, IModifier
	{
		public ECalculationPolicyType Type { get; set; }

		public float Value1 { get; set; }
	}

	public class AttributeModifier : IModifier, IAddValueModifier, IAddRateModifier, IAddFromAttrModifier, IAddFromAttrRateModifier, IOverrideValue, IOverrideFromAttrModifier, IMultiplyMagnitude1Modifier
	{
		public ECalculationPolicyType Type { get; set; }

		public float Value1 { get; set; }

		public float Value2 { get; set; }

		public long SourceEntity { get; set; }

		public EAttributeType SourceAttributeId
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public EAttributeBasedFloatCalculationType SourceCalculationType { get; set; }

		public float? SnapshotSource { get; set; }

		public float? Min { get; set; }

		public float? Ratio { get; set; }

		public float? Max { get; set; }

		public bool FloorAfterRatio { get; set; }

		EAttributeType IAddFromAttrRateModifier.SourceAttributeId
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return SourceAttributeId;
			}
		}

		long IAddFromAttrRateModifier.SourceEntity => SourceEntity;

		EAttributeBasedFloatCalculationType IAddFromAttrRateModifier.SourceCalculationType => SourceCalculationType;

		int? IAddFromAttrRateModifier.SnapshotSource
		{
			get
			{
				if (!SnapshotSource.HasValue)
				{
					return null;
				}
				return (int)SnapshotSource.Value;
			}
		}

		float? IAddFromAttrRateModifier.Min => Min;

		float? IAddFromAttrRateModifier.Ratio => Ratio;

		float? IAddFromAttrRateModifier.Max => Max;

		float IAddFromAttrRateModifier.Value1 => Value1;

		float IAddValueModifier.Value1 => Value1;

		float IAddRateModifier.Value1 => Value1;

		float IOverrideValue.Value1 => Value1;

		Nullable IOverrideFromAttrModifier.SourceAttributeId
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return SourceAttributeId;
			}
			set
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				SourceAttributeId = value.GetValueOrDefault();
			}
		}

		EAttributeBasedFloatCalculationType? IOverrideFromAttrModifier.SourceCalculationType
		{
			get
			{
				return SourceCalculationType;
			}
			set
			{
				SourceCalculationType = value.GetValueOrDefault();
			}
		}
	}

	public delegate void AttributeChangeListener(EAttributeType attrId, float newValue, float oldValue);

	public const int PER_TEN_THOUSAND = 10000;

	public const float DIVIDED_TEN_THOUSAND = 0.0001f;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<AttributeSegment> attributeSegments;

	[StaticVariableRuleIgnore]
	public static readonly int SEGMENT_COUNT;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<EAttributeType> normalAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<EAttributeType> allAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlySet<EAttributeType> validAttributeIdSet;

	[StaticVariableRuleIgnore]
	private static readonly int ROUTE_TABLE_LENGTH;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<int> segmentLengths;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<int> segmentOfAttr;

	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyList<int> localIndexOfAttr;

	[StaticVariableRuleIgnore]
	public static readonly int ATTRIBUTE_COUNT;

	[StaticVariableRuleIgnore]
	public static readonly List<EAttributeType> specialEnergyIds;

	[StaticVariableRuleIgnore]
	public static readonly EAttributeType[] energyAttrIds;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<EAttributeType> stateAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EAttributeType, EAttributeType> attributeIdsWithMax;

	private static Dictionary<EAttributeType, EAttributeType>? _attributeIdsMaxToAttrId;

	[StaticVariableRuleIgnore]
	public static readonly EAttributeType[] attrsNotClampZero;

	private const int ATTACK_SPEED_MAX = 20000;

	private const int REDUCE_MAX = 10000;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EAttributeType, int> attrsCurrentValueClamp;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EAttributeType, EAttributeType> attrsAutoRecoverSpeedMap;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EAttributeType, EAttributeType> attrsAutoRecoverMaxMap;

	public static Dictionary<EAttributeType, EAttributeType> AttributeIdsMaxToAttrId => _attributeIdsMaxToAttrId;

	static CharacterAttributeTypes()
	{
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected I4, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected I4, but got Unknown
		attributeSegments = new AttributeSegment[1]
		{
			new AttributeSegment("Normal", ESegmentIndex.Normal, (EAttributeType)0, (EAttributeType)148)
		};
		SEGMENT_COUNT = attributeSegments.Count;
		normalAttributeIds = BuildSegmentIds(ESegmentIndex.Normal);
		allAttributeIds = BuildAllAttributeIds();
		validAttributeIdSet = new HashSet<EAttributeType>(allAttributeIds);
		ROUTE_TABLE_LENGTH = ComputeRouteTableLength();
		segmentLengths = BuildSegmentLengths();
		ATTRIBUTE_COUNT = allAttributeIds.Count;
		EAttributeType[] array = new EAttributeType[5];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._7A8C53659DAEA03A0F1DCC578123D27F8B6457456D695A1E4C7037CC9247B374));
		specialEnergyIds = new List<EAttributeType>(new _003C_003Ez__ReadOnlyArray<EAttributeType>(array));
		EAttributeType[] array2 = new EAttributeType[6];
		RuntimeHelpers.InitializeArray(array2, __ldtoken(_003CPrivateImplementationDetails_003E._2C23178FC03C89FFD99D45EDEDC6C9A06CCF2BBB0FF7D2CEA81B762580E36C25));
		energyAttrIds = array2;
		stateAttributeIds = new HashSet<EAttributeType>
		{
			(EAttributeType)3,
			(EAttributeType)70,
			(EAttributeType)85,
			(EAttributeType)128,
			(EAttributeType)79,
			(EAttributeType)60,
			(EAttributeType)89,
			(EAttributeType)90,
			(EAttributeType)91,
			(EAttributeType)92,
			(EAttributeType)93,
			(EAttributeType)94,
			(EAttributeType)118,
			(EAttributeType)120,
			(EAttributeType)122,
			(EAttributeType)124,
			(EAttributeType)126,
			(EAttributeType)77,
			(EAttributeType)62,
			(EAttributeType)64,
			(EAttributeType)66,
			(EAttributeType)68,
			(EAttributeType)45,
			(EAttributeType)136,
			(EAttributeType)138,
			(EAttributeType)147
		};
		attributeIdsWithMax = new Dictionary<EAttributeType, EAttributeType>
		{
			{
				(EAttributeType)3,
				(EAttributeType)2
			},
			{
				(EAttributeType)70,
				(EAttributeType)69
			},
			{
				(EAttributeType)85,
				(EAttributeType)84
			},
			{
				(EAttributeType)128,
				(EAttributeType)127
			},
			{
				(EAttributeType)79,
				(EAttributeType)78
			},
			{
				(EAttributeType)60,
				(EAttributeType)59
			},
			{
				(EAttributeType)62,
				(EAttributeType)61
			},
			{
				(EAttributeType)64,
				(EAttributeType)63
			},
			{
				(EAttributeType)66,
				(EAttributeType)65
			},
			{
				(EAttributeType)68,
				(EAttributeType)67
			},
			{
				(EAttributeType)45,
				(EAttributeType)44
			},
			{
				(EAttributeType)118,
				(EAttributeType)117
			},
			{
				(EAttributeType)120,
				(EAttributeType)119
			},
			{
				(EAttributeType)122,
				(EAttributeType)121
			},
			{
				(EAttributeType)124,
				(EAttributeType)123
			},
			{
				(EAttributeType)126,
				(EAttributeType)125
			},
			{
				(EAttributeType)77,
				(EAttributeType)76
			},
			{
				(EAttributeType)89,
				(EAttributeType)76
			},
			{
				(EAttributeType)90,
				(EAttributeType)76
			},
			{
				(EAttributeType)91,
				(EAttributeType)76
			},
			{
				(EAttributeType)92,
				(EAttributeType)76
			},
			{
				(EAttributeType)93,
				(EAttributeType)76
			},
			{
				(EAttributeType)94,
				(EAttributeType)76
			},
			{
				(EAttributeType)136,
				(EAttributeType)135
			},
			{
				(EAttributeType)138,
				(EAttributeType)139
			},
			{
				(EAttributeType)147,
				(EAttributeType)146
			}
		};
		EAttributeType[] array3 = new EAttributeType[18];
		RuntimeHelpers.InitializeArray(array3, __ldtoken(_003CPrivateImplementationDetails_003E._0C8F391E72E6A067C9D31CB621D2220C4B2E40D9441B83B97CAD43BFF3D0FE06));
		attrsNotClampZero = array3;
		attrsCurrentValueClamp = new Dictionary<EAttributeType, int>
		{
			{
				(EAttributeType)115,
				20000
			},
			{
				(EAttributeType)116,
				20000
			},
			{
				(EAttributeType)16,
				10000
			},
			{
				(EAttributeType)37,
				10000
			},
			{
				(EAttributeType)38,
				10000
			},
			{
				(EAttributeType)39,
				10000
			},
			{
				(EAttributeType)40,
				10000
			},
			{
				(EAttributeType)41,
				10000
			},
			{
				(EAttributeType)42,
				10000
			},
			{
				(EAttributeType)43,
				10000
			}
		};
		attrsAutoRecoverSpeedMap = new Dictionary<EAttributeType, EAttributeType>
		{
			{
				(EAttributeType)79,
				(EAttributeType)80
			},
			{
				(EAttributeType)85,
				(EAttributeType)86
			},
			{
				(EAttributeType)136,
				(EAttributeType)137
			}
		};
		attrsAutoRecoverMaxMap = new Dictionary<EAttributeType, EAttributeType>
		{
			{
				(EAttributeType)79,
				(EAttributeType)78
			},
			{
				(EAttributeType)85,
				(EAttributeType)84
			},
			{
				(EAttributeType)136,
				(EAttributeType)135
			}
		};
		int[] array4 = new int[ROUTE_TABLE_LENGTH];
		int[] array5 = new int[ROUTE_TABLE_LENGTH];
		for (int i = 0; i < ROUTE_TABLE_LENGTH; i++)
		{
			array4[i] = -1;
			array5[i] = -1;
		}
		foreach (AttributeSegment attributeSegment in attributeSegments)
		{
			int num = (int)attributeSegment.Base;
			int num2 = (int)attributeSegment.Max;
			for (int j = num + 1; j < num2; j++)
			{
				array4[j] = (int)attributeSegment.Index;
				array5[j] = j - num - 1;
			}
		}
		segmentOfAttr = array4;
		localIndexOfAttr = array5;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static EAttributeType[] BuildSegmentIds(ESegmentIndex segIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between I4 and Unknown
		foreach (AttributeSegment attributeSegment in attributeSegments)
		{
			if (attributeSegment.Index == segIndex)
			{
				List<EAttributeType> list = new List<EAttributeType>();
				for (int i = attributeSegment.Base + 1; i < (int)attributeSegment.Max; i++)
				{
					list.Add((EAttributeType)i);
				}
				return list.ToArray();
			}
		}
		return Array.Empty<EAttributeType>();
	}

	private static EAttributeType[] BuildAllAttributeIds()
	{
		List<EAttributeType> list = new List<EAttributeType>(normalAttributeIds.Count);
		list.AddRange(normalAttributeIds);
		return list.ToArray();
	}

	public static bool IsValidAttributeId(EAttributeType attrId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return validAttributeIdSet.Contains(attrId);
	}

	private static int ComputeRouteTableLength()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		int num = 0;
		foreach (AttributeSegment attributeSegment in attributeSegments)
		{
			num = Math.Max(num, (int)attributeSegment.Max);
		}
		return num;
	}

	private static int[] BuildSegmentLengths()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		int[] array = new int[attributeSegments.Count];
		foreach (AttributeSegment attributeSegment in attributeSegments)
		{
			array[(int)attributeSegment.Index] = attributeSegment.Max - attributeSegment.Base - 1;
		}
		return array;
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		_attributeIdsMaxToAttrId = new Dictionary<EAttributeType, EAttributeType>();
		foreach (KeyValuePair<EAttributeType, EAttributeType> item in attributeIdsWithMax)
		{
			AttributeIdsMaxToAttrId[item.Value] = item.Key;
		}
	}

	public static void ResetStaticDefaultValue()
	{
		_attributeIdsMaxToAttrId = null;
	}
}
