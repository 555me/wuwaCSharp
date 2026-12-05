namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStaticPortalT
{
	public EPortalType Type { get; set; }

	public EPortalModel PortalModel { get; set; }

	public IPortalRenderConfigT RenderConfig { get; set; }

	public int LinkPortalEntityId { get; set; }

	public bool IsStreamSource { get; set; }

	public byte NullMask { get; set; }

	public IStaticPortalT()
	{
		Type = EPortalType.Static;
		PortalModel = EPortalModel.A;
		RenderConfig = null;
		LinkPortalEntityId = 0;
		IsStreamSource = false;
		NullMask = 0;
	}
}
