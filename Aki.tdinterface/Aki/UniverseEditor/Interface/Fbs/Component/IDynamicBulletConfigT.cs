namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicBulletConfigT
{
	public int BulletId { get; set; }

	public EPortalModel PortalModel { get; set; }

	public string TemplateId { get; set; }

	public IDynamicBulletConfigT()
	{
		BulletId = 0;
		PortalModel = EPortalModel.A;
		TemplateId = null;
	}
}
