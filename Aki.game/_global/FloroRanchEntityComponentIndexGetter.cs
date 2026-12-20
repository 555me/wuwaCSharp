using System;

[StaticVariableRuleIgnore]
public class FloroRanchEntityComponentIndexGetter<T> where T : FloroRanchEntityComponentBase
{
	public static int Index = (int)(Enum.TryParse<EFloroRanchEntityComponent>(typeof(T).Name, out var result) ? result : ((EFloroRanchEntityComponent)(-1)));
}
