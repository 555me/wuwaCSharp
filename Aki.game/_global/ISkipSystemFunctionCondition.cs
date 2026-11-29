public interface ISkipSystemFunctionCondition : ISkipCondition<ESkipConditionType>
{
	EFunctionType FunctionType { get; set; }
}
