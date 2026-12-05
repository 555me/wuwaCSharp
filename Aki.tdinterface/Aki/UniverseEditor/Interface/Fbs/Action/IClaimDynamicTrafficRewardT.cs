namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClaimDynamicTrafficRewardT
{
	public EDynamicEntityRewardType Type { get; set; }

	public IClaimDynamicTrafficRewardT()
	{
		Type = EDynamicEntityRewardType.Traffic;
	}
}
