namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICollectComponentT
{
	public bool Disabled { get; set; }

	public bool IsDisableOneClickCollection { get; set; }

	public byte NullMask { get; set; }

	public ICollectComponentT()
	{
		Disabled = false;
		IsDisableOneClickCollection = false;
		NullMask = 0;
	}
}
