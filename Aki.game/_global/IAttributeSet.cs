using Aki.Protocol;

public interface IAttributeSet
{
	float GetBaseValue(EAttributeType attrId);

	float GetCurrentValue(EAttributeType attrId);
}
