namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAdviseItemComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IAdviseItemComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
