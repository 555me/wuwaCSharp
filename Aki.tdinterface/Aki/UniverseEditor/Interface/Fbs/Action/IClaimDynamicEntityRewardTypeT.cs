namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClaimDynamicEntityRewardTypeT
{
	public EDynamicEntityRewardType Type { get; set; }

	public IClaimDynamicEntityRewardTypeT()
	{
		Type = EDynamicEntityRewardType.Traffic;
	}
}
