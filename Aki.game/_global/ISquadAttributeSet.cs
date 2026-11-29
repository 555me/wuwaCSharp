using Aki.Protocol;

public interface ISquadAttributeSet
{
	float GetBaseValue(ESquadAttributeType attrId);

	float GetCurrentValue(ESquadAttributeType attrId);
}
