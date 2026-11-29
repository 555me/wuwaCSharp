namespace CSharpScript.Game.Module.PermanentRogue;

public class IllustratedTokenDataInfo : IIllustratedTokenDataInfo
{
	public int ConfigId { get; set; }

	public int CollectionIndex { get; set; }

	public bool IsLock { get; set; }

	public bool HasRedDot { get; set; }

	public bool IsSelectOn { get; set; }
}
