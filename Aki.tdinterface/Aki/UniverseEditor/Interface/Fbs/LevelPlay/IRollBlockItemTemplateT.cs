namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockItemTemplateT
{
	public ERollBlockItemType ItemType { get; set; }

	public string TemplateId { get; set; }

	public IRollBlockItemTemplateT()
	{
		ItemType = ERollBlockItemType.BreakableObstacle;
		TemplateId = null;
	}
}
