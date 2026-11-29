public interface ISkipConditionChecker
{
	ISkipCondition<ESkipConditionType> Parse(int[] @params);

	bool Check(int[] @params);
}
