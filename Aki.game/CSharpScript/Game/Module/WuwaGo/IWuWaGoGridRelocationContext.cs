using CSharpScript.Game.Module.WuwaGo.Model;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoGridRelocationContext
{
	WuWaGoGrid Grid { get; }

	Vector StartCoordinate { get; }

	Vector TargetCoordinate { get; }
}
