namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpawnT
{
	public int TemplateGuid { get; set; }

	public ITransformT Transform { get; set; }

	public ISpawnT()
	{
		TemplateGuid = 0;
		Transform = null;
	}
}
