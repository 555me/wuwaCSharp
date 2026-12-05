using Aki.Protocol;

public class AttributeSnapshot : IAttributeSet
{
	public readonly float[] BaseValues = new float[143];

	public readonly float[] CurrentValues = new float[143];

	public float GetBaseValue(EAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BaseValues[attrId];
	}

	public float GetCurrentValue(EAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CurrentValues[attrId];
	}
}
