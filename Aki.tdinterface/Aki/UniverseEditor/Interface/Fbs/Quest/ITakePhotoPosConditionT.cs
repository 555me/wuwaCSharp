namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhotoPosConditionT
{
	public int RangeEntity { get; set; }

	public string TidDescription { get; set; }

	public ITakePhotoPosConditionT()
	{
		RangeEntity = 0;
		TidDescription = null;
	}
}
