namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridTemplateT
{
	public ERollBlockGridType GridType { get; set; }

	public string TemplateId { get; set; }

	public IRollBlockGridTemplateT()
	{
		GridType = ERollBlockGridType.Empty;
		TemplateId = null;
	}
}
