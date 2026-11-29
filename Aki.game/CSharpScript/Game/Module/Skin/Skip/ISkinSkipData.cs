namespace CSharpScript.Game.Module.Skin.Skip;

public interface ISkinSkipData
{
	int Id { get; set; }

	int ConfigId { get; set; }

	ESkinSkipType Type { get; set; }

	string Text { get; set; }

	int SortIndex { get; set; }
}
