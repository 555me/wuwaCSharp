namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingNewBuffInfo : IBossPilingNewBuffInfo
{
	public int BuffId { get; set; }

	public int OldValue { get; set; }

	public int NewValue { get; set; }

	public bool NeedAccelerate { get; set; }
}
