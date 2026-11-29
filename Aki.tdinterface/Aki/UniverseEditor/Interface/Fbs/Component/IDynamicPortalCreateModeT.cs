namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalCreateModeT
{
	public EDynamicPortalCreateType Type { get; set; }

	public IDynamicPortalConfigT PortalA { get; set; }

	public IDynamicPortalConfigT PortalB { get; set; }

	public EPortalModel InitOpenPortal { get; set; }

	public IPortalRenderConfigT RenderConfig { get; set; }

	public byte NullMask { get; set; }

	public IDynamicPortalCreateModeT()
	{
		Type = EDynamicPortalCreateType.Bullet;
		PortalA = null;
		PortalB = null;
		InitOpenPortal = EPortalModel.A;
		RenderConfig = null;
		NullMask = 0;
	}
}
