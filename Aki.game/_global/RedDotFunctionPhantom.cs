public class RedDotFunctionPhantom : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		return FunctionModel.Instance.RedDotFunctionPhantomCondition();
	}
}
