using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

public class ActivityGameplayTurnStateBase<TStateType> where TStateType : struct, Enum
{
	public virtual void Tick(float delta)
	{
	}

	public virtual void Enter(TStateType? prev)
	{
	}

	public virtual void Exit(TStateType? next)
	{
	}

	public virtual UniTask EnterAsync(TStateType? prev)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask ExitAsync(TStateType? next)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
