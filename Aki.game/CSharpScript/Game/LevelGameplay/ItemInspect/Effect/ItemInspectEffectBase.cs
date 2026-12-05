using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public abstract class ItemInspectEffectBase
{
	private IInteractEffect? Params;

	private Action<bool, ItemInspectEffectBase>? OnFinish;

	public void ExecuteEffect(IInteractEffect @params, Action<bool, ItemInspectEffectBase> onFinish)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		Params = @params;
		OnFinish = onFinish;
		float valueOrDefault = @params.DelayTime.GetValueOrDefault();
		if (valueOrDefault <= 0f)
		{
			Execute(@params);
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Execute(@params);
		}), valueOrDefault * 1000f, (Stat)null, (string)null, true, 1f);
	}

	public Nullable GetEffectType()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		IInteractEffect? val = Params;
		if (val == null)
		{
			return null;
		}
		return val.Type;
	}

	protected abstract void Execute(IInteractEffect @params);

	protected void FinishExecute(bool result)
	{
		OnFinish?.Invoke(result, this);
	}
}
