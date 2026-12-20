using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.ServerStorage;

public class ServerStorageDefine
{
	public const int SERVER_STORAGE_SAVE_DELAY = 3000;

	[StaticVariableRuleIgnore]
	public static IReadOnlyDictionary<EClientStorageSystemIdType, Func<EClientStorageSystemIdType, ServerStorageEntryBase>> ServerStorageEntryRegistry = new Dictionary<EClientStorageSystemIdType, Func<EClientStorageSystemIdType, ServerStorageEntryBase>>
	{
		{
			(EClientStorageSystemIdType)0,
			(EClientStorageSystemIdType key) =>
			{
				throw new InvalidOperationException("None key is not valid");
			}
		},
		{
			(EClientStorageSystemIdType)1,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMapMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)2,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)3,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)4,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)5,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)6,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)7,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)8,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)9,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)10,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)11,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)12,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)13,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)14,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)15,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)16,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)17,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)18,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageString(key);
			}
		},
		{
			(EClientStorageSystemIdType)19,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)20,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)21,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)22,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)23,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)24,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)57,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)25,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)26,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)27,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)28,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)29,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)30,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)31,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)32,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)33,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)34,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)35,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)36,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)37,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)38,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)39,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)40,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)41,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)47,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)44,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)45,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)46,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)42,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)43,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)56,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)49,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)51,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)52,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)50,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)53,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)55,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)58,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)54,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)59,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)108,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)91,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)60,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)61,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)62,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)63,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)64,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)65,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)66,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)67,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)68,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)69,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)70,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)71,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)72,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)77,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)78,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)79,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)80,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageLong(key);
			}
		},
		{
			(EClientStorageSystemIdType)81,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)82,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)83,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)106,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)107,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)73,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)74,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)76,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)84,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageString(key);
			}
		},
		{
			(EClientStorageSystemIdType)85,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)86,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)87,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)92,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)93,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)88,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)89,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)90,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)94,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)95,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)96,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)97,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)98,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)99,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)100,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)101,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageBoolean(key);
			}
		},
		{
			(EClientStorageSystemIdType)102,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)103,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)104,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageNumber(key);
			}
		},
		{
			(EClientStorageSystemIdType)105,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)111,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		},
		{
			(EClientStorageSystemIdType)110,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)112,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)113,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)114,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageSet(key);
			}
		},
		{
			(EClientStorageSystemIdType)109,
			(EClientStorageSystemIdType key) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new ServerStorageMap(key);
			}
		}
	};
}
