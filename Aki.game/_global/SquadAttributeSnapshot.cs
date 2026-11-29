using Aki.Protocol;

public class SquadAttributeSnapshot : ISquadAttributeSet
{
	public readonly float[] BaseValues = new float[3];

	public readonly float[] CurrentValues = new float[3];

	public float GetBaseValue(ESquadAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BaseValues[attrId];
	}

	public float GetCurrentValue(ESquadAttributeType attrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CurrentValues[attrId];
	}
}
