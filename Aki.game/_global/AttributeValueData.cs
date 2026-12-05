public class AttributeValueData
{
	public int AttributeId;

	public double AttributeValue;

	public bool IsRatio;

	public AttributeValueData(int attributeId, double attributeValue, bool isRatio)
	{
		AttributeId = attributeId;
		AttributeValue = attributeValue;
		IsRatio = isRatio;
	}
}
