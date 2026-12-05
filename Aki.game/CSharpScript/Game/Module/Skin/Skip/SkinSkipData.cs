namespace CSharpScript.Game.Module.Skin.Skip;

public class SkinSkipData : ISkinSkipData
{
	public int Id { get; set; }

	public int ConfigId { get; set; }

	public ESkinSkipType Type { get; set; }

	public string Text { get; set; }

	public int SortIndex { get; set; }
}
