namespace CSharpScript.Game.Module.Map.MapDefine;

public class MapLifeEventTriggerParam<T> : IMapLifeEventTriggerParam
{
	public T? Data;

	public bool State { get; set; }

	object? IMapLifeEventTriggerParam.Data => Data;
}
