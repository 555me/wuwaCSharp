using System;

namespace CSharpScript.Game.Module.ActivityCondition;

public abstract class ActivityConditionProgressBase : ActivityConditionBase
{
	protected abstract override bool OnInitialize(ConditionParams conditionParams);

	public abstract int GetCurrent();

	public abstract int GetTarget();

	protected override bool ValidateInitialized()
	{
		int target = GetTarget();
		if (target > 0)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("conditionId", ConditionId);
		buffer[1] = ("conditionType", GetType().Name);
		buffer[2] = ("target", target);
		instance.Error((ELogModule)121, (ELogAuthor)79, "[ActivityCondition] 进度条件目标值非法", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	protected sealed override bool OnCheck()
	{
		return GetCurrent() >= GetTarget();
	}
}
