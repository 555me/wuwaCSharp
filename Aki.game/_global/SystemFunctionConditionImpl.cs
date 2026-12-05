public class SystemFunctionConditionImpl : ISkipSystemFunctionCondition, ISkipCondition<ESkipConditionType>
{
	public ESkipConditionType ConditionType { get; set; }

	public EFunctionType FunctionType { get; set; }
}
