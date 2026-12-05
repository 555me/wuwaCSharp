namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDurabilityWornT
{
	public int SlightWear { get; set; }

	public int SevereWear { get; set; }

	public byte NullMask { get; set; }

	public IDurabilityWornT()
	{
		SlightWear = 0;
		SevereWear = 0;
		NullMask = 0;
	}
}
