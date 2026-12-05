namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVisionItemComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IVisionItemComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
