using System;

public class ConvertBuffToAnother(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private long[] SourceBuffIds = Array.Empty<long>();

	private long TargetBuffId;

	private bool SaveSourceBuff;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			SourceBuffIds = Array.Empty<long>();
			TargetBuffId = 0L;
			SaveSourceBuff = false;
			return;
		}
		if (!string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			string[] array = extraEffectParameters_[0].Split('#');
			SourceBuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SourceBuffIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			SourceBuffIds = Array.Empty<long>();
		}
		TargetBuffId = ((extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1])) ? long.Parse(extraEffectParameters_[1]) : 0);
		SaveSourceBuff = extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]) && int.Parse(extraEffectParameters_[2]) == 1;
	}

	public override object? OnExecute(params object[] args)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null)
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < SourceBuffIds.Length; i++)
		{
			num += ownerBuffComponent.GetBuffTotalStackById(SourceBuffIds[i]);
		}
		if (!SaveSourceBuff)
		{
			for (int j = 0; j < SourceBuffIds.Length; j++)
			{
				ownerBuffComponent.RemoveBuff(SourceBuffIds[j], -1, "Buff转换效果");
			}
		}
		if (num == 0)
		{
			return null;
		}
		if (TargetBuffId > 0)
		{
			ownerBuffComponent.AddIterativeBuff(TargetBuffId, Buff, num, isIterable: true, "Buff转换效果");
		}
		return null;
	}
}
