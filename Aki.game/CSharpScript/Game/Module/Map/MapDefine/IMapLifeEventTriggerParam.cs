namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IMapLifeEventTriggerParam
{
	bool State { get; set; }

	object? Data { get; }
}
