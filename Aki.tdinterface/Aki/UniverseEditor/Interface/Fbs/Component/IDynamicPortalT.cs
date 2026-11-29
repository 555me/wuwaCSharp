namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalT
{
	public EPortalType Type { get; set; }

	public EPortalModel PortalModel { get; set; }

	public IPortalRenderConfigT RenderConfig { get; set; }

	public IDynamicPortalT()
	{
		Type = EPortalType.Static;
		PortalModel = EPortalModel.A;
		RenderConfig = null;
	}
}
