public class ConstEvaluator(float value) : IModifyParamEvaluator
{
	public float GetValue(float t)
	{
		return value;
	}
}
