namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPortalModeT
{
	public EPortalType Type { get; set; }

	public EPortalModel PortalModel { get; set; }

	public IPortalRenderConfigT RenderConfig { get; set; }

	public IPortalModeT()
	{
		Type = EPortalType.Static;
		PortalModel = EPortalModel.A;
		RenderConfig = null;
	}
}
