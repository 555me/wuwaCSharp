namespace CSharpScript.Game.Module.PermanentRogue;

public interface IRogueEndingItemParam
{
	int ConfigId { get; set; }

	int Index { get; set; }

	float? Rotation { get; set; }

	bool IsSubView { get; set; }

	bool IsUnlock { get; set; }
}
