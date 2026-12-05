using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SquadAttributeTypes : IStaticVariableResetter
{
	public const int SQUAD_ATTRIBUTE_ID_MAX = 3;

	public const int PER_TEN_THOUSAND = 10000;

	public const float DIVIDED_TEN_THOUSAND = 0.0001f;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<ESquadAttributeType> squadStateAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<ESquadAttributeType> squadWritableAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<ESquadAttributeType> squadLocalAttributeIds;

	[StaticVariableRuleIgnore]
	public static readonly HashSet<ESquadAttributeType> squadAttrsNotClampZero;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESquadAttributeType, ESquadAttributeType> squadAttrIdsWithMax;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESquadAttributeType, ESquadAttributeType> squadAttrIdsMaxToAttrId;

	static SquadAttributeTypes()
	{
		squadStateAttributeIds = new HashSet<ESquadAttributeType> { (ESquadAttributeType)2 };
		squadWritableAttributeIds = new HashSet<ESquadAttributeType>();
		squadLocalAttributeIds = new HashSet<ESquadAttributeType>();
		squadAttrsNotClampZero = new HashSet<ESquadAttributeType>();
		squadAttrIdsWithMax = new Dictionary<ESquadAttributeType, ESquadAttributeType> { 
		{
			(ESquadAttributeType)2,
			(ESquadAttributeType)1
		} };
		squadAttrIdsMaxToAttrId = new Dictionary<ESquadAttributeType, ESquadAttributeType> { 
		{
			(ESquadAttributeType)1,
			(ESquadAttributeType)2
		} };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
