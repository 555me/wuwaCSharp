namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class INodeRefOccupationDataT
{
	public TNodeRefTiming NodeRefTiming { get; set; }

	public TRefType RefType { get; set; }

	public TRefSourceDataUnion RefSource { get; set; }

	public string Occupation { get; set; }

	public byte NullMask { get; set; }

	public INodeRefOccupationDataT()
	{
		NodeRefTiming = TNodeRefTiming.Enter;
		RefType = TRefType.Release;
		RefSource = null;
		Occupation = null;
		NullMask = 0;
	}
}
