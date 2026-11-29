namespace CSharpScript.Game.Module.MapRogue;

public class ItemInfoData : IItemInfoData
{
	public string TitleId { get; set; } = string.Empty;

	public string Value { get; set; } = string.Empty;

	public bool ValueChangeColor { get; set; }
}
