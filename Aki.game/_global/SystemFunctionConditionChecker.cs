public class SystemFunctionConditionChecker : ISkipConditionChecker
{
	public ISkipCondition<ESkipConditionType> Parse(int[] @params)
	{
		return new SystemFunctionConditionImpl
		{
			ConditionType = ESkipConditionType.SystemFunction,
			FunctionType = (EFunctionType)@params[0]
		};
	}

	public bool Check(int[] @params)
	{
		if (!(Parse(@params) is SystemFunctionConditionImpl { FunctionType: var functionType }))
		{
			return false;
		}
		return FunctionModel.Instance.IsOpen((int)functionType);
	}
}
