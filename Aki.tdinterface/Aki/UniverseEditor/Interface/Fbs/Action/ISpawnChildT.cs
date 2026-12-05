namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpawnChildT
{
	public string TemplateGuid { get; set; }

	public ITransformT Transform { get; set; }

	public ISpawnChildT()
	{
		TemplateGuid = null;
		Transform = null;
	}
}
