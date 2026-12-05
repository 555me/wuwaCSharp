namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicPortalConfigT
{
	public EPortalModel PortalModel { get; set; }

	public string TemplateId { get; set; }

	public IDynamicPortalConfigT()
	{
		PortalModel = EPortalModel.A;
		TemplateId = null;
	}
}
