namespace CSharpScript.Game.Module.Roguelike;

public interface IPhantomSelectItemData
{
	int PhantomId { get; set; }

	int Index { get; set; }

	bool IsLock { get; set; }
}
