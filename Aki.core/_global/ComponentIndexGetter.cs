[StaticVariableRuleIgnore]
public static class ComponentIndexGetter<T> where T : EntityComponent
{
	public static int Index = EntityComponentConstant.GetComponentIndex(typeof(T));
}
