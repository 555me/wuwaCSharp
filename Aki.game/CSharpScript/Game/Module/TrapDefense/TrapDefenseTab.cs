namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTab<T> : ITrapDefenseTab<T>
{
	public T TabType { get; set; }

	public string TabNameKey { get; set; } = "";
}
