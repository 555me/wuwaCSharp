namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInformationViewConfigT
{
	public int InfoDisplayGroup { get; set; }

	public byte NullMask { get; set; }

	public IInformationViewConfigT()
	{
		InfoDisplayGroup = 0;
		NullMask = 0;
	}
}
