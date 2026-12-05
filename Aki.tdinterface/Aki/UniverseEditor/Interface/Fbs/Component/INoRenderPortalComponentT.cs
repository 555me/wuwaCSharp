namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoRenderPortalComponentT
{
	public bool Disabled { get; set; }

	public IStaticNoRenderPortalT Config { get; set; }

	public byte NullMask { get; set; }

	public INoRenderPortalComponentT()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
