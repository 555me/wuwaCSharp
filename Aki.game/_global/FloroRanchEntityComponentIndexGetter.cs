using System;
using System.Collections.Generic;

[StaticVariableRuleIgnore]
public class FloroRanchEntityComponentIndexGetter<T> where T : FloroRanchEntityComponentBase
{
	public static Dictionary<string, int> ComponentIndex;

	public static int Index { get; } = (int)(Enum.TryParse<EFloroRanchEntityComponent>(typeof(T).Name, out var result) ? result : ((EFloroRanchEntityComponent)(-1)));

	public static int GetByType(string typeName, bool useCache = false)
	{
		if (!useCache)
		{
			if (!Enum.TryParse<EFloroRanchEntityComponent>(typeName, out var result))
			{
				return -1;
			}
			return (int)result;
		}
		int value = -1;
		if (ComponentIndex != null)
		{
			if (ComponentIndex.TryGetValue(typeName, out value))
			{
				return value;
			}
		}
		else
		{
			ComponentIndex = new Dictionary<string, int>();
		}
		value = (int)(Enum.TryParse<EFloroRanchEntityComponent>(typeName, out var result2) ? result2 : ((EFloroRanchEntityComponent)(-1)));
		if (value != -1)
		{
			ComponentIndex[typeName] = value;
		}
		return value;
	}
}
