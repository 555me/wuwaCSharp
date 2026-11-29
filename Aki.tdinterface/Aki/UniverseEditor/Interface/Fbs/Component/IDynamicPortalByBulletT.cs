namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalByBulletT
{
	public EDynamicPortalCreateType Type { get; set; }

	public IDynamicPortalConfigT PortalA { get; set; }

	public IDynamicPortalConfigT PortalB { get; set; }

	public EPortalModel InitOpenPortal { get; set; }

	public IPortalRenderConfigT RenderConfig { get; set; }

	public IDynamicBulletConfigT TypeA { get; set; }

	public IDynamicBulletConfigT TypeB { get; set; }

	public byte NullMask { get; set; }

	public IDynamicPortalByBulletT()
	{
		Type = EDynamicPortalCreateType.Bullet;
		PortalA = null;
		PortalB = null;
		InitOpenPortal = EPortalModel.A;
		RenderConfig = null;
		TypeA = null;
		TypeB = null;
		NullMask = 0;
	}
}
