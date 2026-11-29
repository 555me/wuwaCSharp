using System.Collections.Generic;
using Aki.Config;

public class ConvertBuffByGroupExecution(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private int GroupId;

	private readonly List<(long Src, long Dst)> Mappings = new List<(long, long)>();

	private bool MappingsInitialized;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		GroupId = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0 && !string.IsNullOrEmpty(extraEffectParameters_[0])) ? int.Parse(extraEffectParameters_[0]) : 0);
		int num = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1])) ? int.Parse(extraEffectParameters_[1]) : 0);
		TargetType = ((num == 1) ? EExecutionTargetType.Instigator : EExecutionTargetType.Self);
	}

	public override object? OnExecute(params object[] args)
	{
		EnsureMappings();
		if (Mappings.Count == 0)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("GroupId", GroupId);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "[Buff转化]映射为空，跳过执行", buffer);
			return null;
		}
		IBuffComponent effectTarget = GetEffectTarget();
		if (effectTarget == null)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity? ownerEntity2 = OwnerEntity;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("buffId", BuffId);
			buffer2[1] = ("GroupId", GroupId);
			buffer2[2] = ("TargetType", TargetType);
			instance2.Warn(CombatLog.EDebugModule.Buff, ownerEntity2, "[Buff转化]转换目标为空，跳过执行", buffer2);
			return null;
		}
		foreach (var mapping in Mappings)
		{
			long item = mapping.Src;
			long item2 = mapping.Dst;
			int buffTotalStackById = effectTarget.GetBuffTotalStackById(item);
			if (buffTotalStackById > 0)
			{
				effectTarget.RemoveBuff(item, -1, "按Buff组转换Buff效果");
				effectTarget.AddIterativeBuff(item2, Buff, buffTotalStackById, isIterable: true, "按Buff组转换Buff效果");
			}
		}
		return null;
	}

	private void EnsureMappings()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (MappingsInitialized)
		{
			return;
		}
		MappingsInitialized = true;
		IReadOnlyList<TransBuffGroup> configList = ConfigTransBuffGroupByGroupId.GetConfigList(GroupId, true);
		if (configList == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("GroupId", GroupId);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "[Buff转化]未查询到转换表配置(GetConfigList返回null)", buffer);
			return;
		}
		foreach (TransBuffGroup item in configList)
		{
			TransBuffGroup current = item;
			long srcBuff = current.SrcBuff;
			long dstBuff = current.DstBuff;
			if (srcBuff > 0 && dstBuff > 0)
			{
				Mappings.Add((srcBuff, dstBuff));
			}
		}
	}
}
