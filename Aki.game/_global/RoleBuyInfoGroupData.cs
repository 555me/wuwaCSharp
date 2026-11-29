using Aki.Protocol;

public class RoleBuyInfoGroupData
{
	public RogueResGainData? Data1;

	public RogueResGainData? Data2;

	public RoleBuyInfoGroupData(RogueResGainData? data1 = null, RogueResGainData? data2 = null)
	{
		Data1 = data1;
		Data2 = data2;
	}
}
