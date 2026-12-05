namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryReceiveCorruptedChestRewardT
{
	public int Cost { get; set; }

	public int CostGroup { get; set; }

	public string ChangeSelfEntityStateAfterReceived { get; set; }

	public byte NullMask { get; set; }

	public IHonamiStoryReceiveCorruptedChestRewardT()
	{
		Cost = 0;
		CostGroup = 0;
		ChangeSelfEntityStateAfterReceived = null;
		NullMask = 0;
	}
}
