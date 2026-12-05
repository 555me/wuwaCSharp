using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayBaseMgr
{
	protected IGameplayLogicContext Context;

	public DropCatchGameplayBaseMgr(IGameplayLogicContext context)
	{
		Context = context;
	}

	public virtual void Init()
	{
	}

	public virtual UniTask InitAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void OnReadyTick(float deltaTime)
	{
	}

	public virtual void OnTick(float deltaTime)
	{
	}

	public virtual void Destroy()
	{
	}
}
