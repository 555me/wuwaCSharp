using System;

public class BuffMapper : PeriodExecution
{
	private long[]? CheckBuffIds;

	private long[]? RemoveBuffIds;

	private long[]? AddBuffIds;

	private long? DefaultBuffId;

	public BuffMapper(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			CheckBuffIds = null;
			RemoveBuffIds = null;
			AddBuffIds = null;
			DefaultBuffId = null;
			return;
		}
		if (extraEffectParameters_.Length != 0 && !string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			string[] array = extraEffectParameters_[0].Split('#');
			CheckBuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				CheckBuffIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			CheckBuffIds = Array.Empty<long>();
		}
		if (extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array2 = extraEffectParameters_[1].Split('#');
			RemoveBuffIds = new long[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				RemoveBuffIds[j] = long.Parse(array2[j]);
			}
		}
		else
		{
			RemoveBuffIds = Array.Empty<long>();
		}
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array3 = extraEffectParameters_[2].Split('#');
			AddBuffIds = new long[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				AddBuffIds[k] = long.Parse(array3[k]);
			}
		}
		else
		{
			AddBuffIds = Array.Empty<long>();
		}
		DefaultBuffId = ((extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3])) ? new long?(long.Parse(extraEffectParameters_[3])) : ((long?)null));
	}

	public override object? OnExecute(params object[] args)
	{
		if (OwnerBuffComponent == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, OwnerEntity, "buff:BuffMapper失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		long[] array = CheckBuffIds ?? Array.Empty<long>();
		long[] array2 = RemoveBuffIds ?? Array.Empty<long>();
		long[] array3 = AddBuffIds ?? Array.Empty<long>();
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			long buffId = array[i];
			if (OwnerBuffComponent.HasBuff(buffId))
			{
				long num = ((i < array2.Length) ? array2[i] : 0);
				if (num > 0)
				{
					OwnerBuffComponent.RemoveBuff(num, -1, $"{BuffId}BuffMapper");
				}
				long num2 = ((i < array3.Length) ? array3[i] : 0);
				if (num2 > 0)
				{
					OwnerBuffComponent.AddIterativeBuff(num2, Buff, null, isIterable: true, $"Buff{BuffId}的额外效果BuffMapper导致的添加");
				}
				flag = true;
				break;
			}
		}
		if (!flag && DefaultBuffId.HasValue && DefaultBuffId > 0)
		{
			OwnerBuffComponent.AddIterativeBuff(DefaultBuffId.Value, Buff, null, isIterable: true, $"Buff{BuffId}的额外效果BuffMapper导致的添加");
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"buff{BuffId} buff映射 检查buff{string.Join(",", CheckBuffIds ?? Array.Empty<long>())} 移除buff{string.Join(",", RemoveBuffIds ?? Array.Empty<long>())} 添加buff{string.Join(",", AddBuffIds ?? Array.Empty<long>())} 默认buff{DefaultBuffId}";
	}
}
