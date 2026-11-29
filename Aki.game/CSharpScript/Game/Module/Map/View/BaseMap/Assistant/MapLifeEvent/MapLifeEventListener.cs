using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;

public abstract class MapLifeEventListener
{
	protected readonly BaseMap TargetExpressionMap;

	protected MapLifeEventListener(BaseMap map)
	{
		TargetExpressionMap = map;
	}

	public virtual UniTask OnWorldMapBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void OnWorldMapBeforeShow()
	{
	}

	public virtual void OnWorldMapAfterShow()
	{
	}
}
