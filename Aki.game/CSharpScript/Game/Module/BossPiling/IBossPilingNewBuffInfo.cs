namespace CSharpScript.Game.Module.BossPiling;

public interface IBossPilingNewBuffInfo
{
	int BuffId { get; set; }

	int OldValue { get; set; }

	int NewValue { get; set; }

	bool NeedAccelerate { get; set; }
}
