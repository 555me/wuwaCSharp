using System;

public class ModifyFuLuoLuoSpecialEnergy(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private int[] NumberParams = Array.Empty<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			NumberParams = Array.Empty<int>();
			return;
		}
		NumberParams = new int[extraEffectParameters_.Length];
		for (int i = 0; i < extraEffectParameters_.Length; i++)
		{
			NumberParams[i] = int.Parse(extraEffectParameters_[i]);
		}
	}

	public override object? OnExecute(params object[] args)
	{
		if (OwnerEntity != null)
		{
			int energyType = ((NumberParams.Length != 0) ? NumberParams[0] : 0);
			if (!AbilityUtils.ModifyFuLuoLuoSpecialEnergy(OwnerEntity, energyType))
			{
				CombatLog instance = CombatLog.Instance;
				Entity? ownerEntity = OwnerEntity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("handle", Buff?.Handle);
				buffer[1] = ("buffId", BuffId);
				instance.Error(CombatLog.EDebugModule.Buff, ownerEntity, "buff额外效果修改弗洛洛特殊能量失败", buffer);
			}
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"buff{BuffId} 修改弗洛洛特殊能量 {string.Join(",", NumberParams)}";
	}
}
