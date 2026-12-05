namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IComponentBaseT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IComponentBaseT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
