public class DynamicFlowActorInfo
{
	public long CreatureId;

	public int PbDataId;

	public bool IsValid()
	{
		if (CreatureId == 0L)
		{
			return PbDataId != 0;
		}
		return true;
	}
}
