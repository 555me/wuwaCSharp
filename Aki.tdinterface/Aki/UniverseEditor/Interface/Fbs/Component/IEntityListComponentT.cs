namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityListComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public IEntityListComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
