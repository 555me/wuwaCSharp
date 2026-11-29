namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseTab<T>
{
	T TabType { get; set; }

	string TabNameKey { get; set; }
}
