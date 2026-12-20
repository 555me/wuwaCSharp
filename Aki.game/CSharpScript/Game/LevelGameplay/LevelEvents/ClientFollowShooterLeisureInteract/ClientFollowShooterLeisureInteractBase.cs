using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.ClientFollowShooterLeisureInteract;

public abstract class ClientFollowShooterLeisureInteractBase
{
	protected readonly LevelEventClientFollowShooterLeisureInteract EventBase;

	protected EntityHandle? FollowShooterHandle;

	private bool HasFinished;

	protected ClientFollowShooterLeisureInteractBase(LevelEventClientFollowShooterLeisureInteract eventBase)
	{
		EventBase = eventBase;
	}

	public void Execute(IClientFollowShooterLeisureInteractType parameters, EntityHandle? followShooterHandle)
	{
		Reset();
		FollowShooterHandle = followShooterHandle;
		ExecuteInternal(parameters);
	}

	public virtual void Reset()
	{
		FollowShooterHandle = null;
		HasFinished = false;
	}

	protected abstract void ExecuteInternal(IClientFollowShooterLeisureInteractType parameters);

	protected void Finish(bool result)
	{
		if (!HasFinished)
		{
			HasFinished = true;
			EventBase.FinishInteract(this, result);
		}
	}
}
public abstract class ClientFollowShooterLeisureInteractBase<TParameters> : ClientFollowShooterLeisureInteractBase where TParameters : IClientFollowShooterLeisureInteractType
{
	protected ClientFollowShooterLeisureInteractBase(LevelEventClientFollowShooterLeisureInteract eventBase)
		: base(eventBase)
	{
	}

	protected sealed override void ExecuteInternal(IClientFollowShooterLeisureInteractType parameters)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TParameters val = (TParameters)(object)((parameters is TParameters) ? parameters : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("InteractType", parameters.Type);
			buffer[1] = ("ParameterType", ((object)parameters).GetType().Name);
			instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机场景交互参数类型错误", (ReadOnlySpan<(string, object)>)buffer);
			Finish(result: false);
		}
		else
		{
			Execute(val);
		}
	}

	protected abstract void Execute(TParameters parameters);
}
