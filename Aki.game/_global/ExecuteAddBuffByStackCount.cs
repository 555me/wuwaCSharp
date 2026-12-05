using System;

public class ExecuteAddBuffByStackCount : PeriodExecution
{
	public long[][]? Ids;

	public ExecuteAddBuffByStackCount(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		TargetType = EExecutionTargetType.Self;
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			Ids = Array.Empty<long[]>();
			return;
		}
		Ids = new long[extraEffectParameters_.Length][];
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			Ids[i] = Array.ConvertAll(extraEffectParameters_[i].Split('#'), long.Parse);
		}
	}

	public override object? OnExecute(params object[] args)
	{
		int stackCount = Buff.StackCount;
		long[] levelValue = AbilityUtils.GetLevelValue(Ids, stackCount, Array.Empty<long>());
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("持有者", Buff?.GetOwnerDebugName());
			buffer[2] = ("施加者", Buff.InstigatorId);
			instance.Warn((ELogModule)35, (ELogAuthor)20, "尝试执行添加buff的额外效果时找不到对应的buff接收者", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		long[] array = levelValue;
		foreach (long buffId in array)
		{
			ownerBuffComponent.AddIterativeBuff(buffId, Buff, 1, isIterable: true, $"因为其它瞬间型buff额外效果迭代添加（前置buff Id={BuffId}）");
		}
		return null;
	}
}
