namespace CSharpScript.Game.Module.PermanentRogue;

public interface IIllustratedTokenDataInfo
{
	int ConfigId { get; set; }

	int CollectionIndex { get; set; }

	bool IsLock { get; set; }

	bool HasRedDot { get; set; }

	bool IsSelectOn { get; set; }
}
