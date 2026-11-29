namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalCreatorComponentT
{
	public bool Disabled { get; set; }

	public IDynamicPortalByBulletT Model { get; set; }

	public byte NullMask { get; set; }

	public IDynamicPortalCreatorComponentT()
	{
		Disabled = false;
		Model = null;
		NullMask = 0;
	}
}
