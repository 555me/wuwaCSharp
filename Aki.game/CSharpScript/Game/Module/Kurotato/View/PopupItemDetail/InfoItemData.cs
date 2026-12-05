namespace CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;

public class InfoItemData : IInfoItemData
{
	public int Level { get; set; }

	public string Description { get; set; } = string.Empty;

	public int BuildLevel { get; set; }

	public bool IsArrowLevel { get; set; }
}
