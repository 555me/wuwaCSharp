namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueEndingItemParam : IRogueEndingItemParam
{
	public int ConfigId { get; set; }

	public int Index { get; set; }

	public float? Rotation { get; set; }

	public bool IsSubView { get; set; }

	public bool IsUnlock { get; set; }
}
