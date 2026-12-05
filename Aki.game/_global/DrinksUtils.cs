public class DrinksUtils
{
	public static EDrinksRequireType GetStepType(int step)
	{
		if (step < 2)
		{
			return EDrinksRequireType.DrinksBase;
		}
		if (step < 4)
		{
			return EDrinksRequireType.Batching;
		}
		return EDrinksRequireType.Ornament;
	}
}
