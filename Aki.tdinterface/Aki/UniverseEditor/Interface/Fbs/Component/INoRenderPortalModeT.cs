namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoRenderPortalModeT
{
	public ENoRenderPortalType Type { get; set; }

	public EPortalModel PortalModel { get; set; }

	public INoRenderPortalModeT()
	{
		Type = ENoRenderPortalType.Static;
		PortalModel = EPortalModel.A;
	}
}
