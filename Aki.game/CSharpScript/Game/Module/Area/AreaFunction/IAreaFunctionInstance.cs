namespace CSharpScript.Game.Module.Area.AreaFunction;

public interface IAreaFunctionInstance
{
	void OnEnter();

	void OnTick(double deltaMs);

	void OnLeave(string reason);
}
