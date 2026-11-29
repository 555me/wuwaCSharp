namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIndependentSystemRewardComponentT
{
	public bool Disabled { get; set; }

	public IDarkTideIndependentSystemRewardT RewardType { get; set; }

	public byte NullMask { get; set; }

	public IIndependentSystemRewardComponentT()
	{
		Disabled = false;
		RewardType = null;
		NullMask = 0;
	}
}
