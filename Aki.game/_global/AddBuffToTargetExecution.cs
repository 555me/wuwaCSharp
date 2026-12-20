using System;

public class AddBuffToTargetExecution(RequireAndLimits requireAndLimits) : InitExecution(requireAndLimits)
{
	private EAddBuffInstigatorType InstigatorType;

	private EAddBuffTargetType AddBuffTargetType;

	private long[] BuffIds = Array.Empty<long>();

	private bool IsParameterValid;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		BuffIds = Array.Empty<long>();
		IsParameterValid = false;
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 3)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "给指定目标添加Buff参数不足", ("buffId", (object)BuffId));
			return;
		}
		if (!int.TryParse(extraEffectParameters_[0], out var result) || !Enum.IsDefined(typeof(EAddBuffInstigatorType), result))
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("参数", extraEffectParameters_[0]);
			instance.Error(CombatLog.EDebugModule.Buff, null, "给指定目标添加Buff的施加者类型无效", buffer);
			return;
		}
		if (!int.TryParse(extraEffectParameters_[1], out var result2) || !Enum.IsDefined(typeof(EAddBuffTargetType), result2))
		{
			CombatLog instance2 = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("buffId", BuffId);
			buffer2[1] = ("参数", extraEffectParameters_[1]);
			instance2.Error(CombatLog.EDebugModule.Buff, null, "给指定目标添加Buff的目标类型无效", buffer2);
			return;
		}
		if (string.IsNullOrWhiteSpace(extraEffectParameters_[2]))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, null, "给指定目标添加Buff的Buff列表为空", ("buffId", (object)BuffId));
			return;
		}
		string[] array = extraEffectParameters_[2].Split('#');
		long[] array2 = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (!long.TryParse(array[i].Trim(), out var result3) || result3 <= 0)
			{
				CombatLog instance3 = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("buffId", BuffId);
				buffer3[1] = ("参数", array[i]);
				instance3.Error(CombatLog.EDebugModule.Buff, null, "给指定目标添加Buff的Buff列表包含无效ID", buffer3);
				return;
			}
			array2[i] = result3;
		}
		InstigatorType = (EAddBuffInstigatorType)result;
		AddBuffTargetType = (EAddBuffTargetType)result2;
		BuffIds = array2;
		IsParameterValid = true;
	}

	public override object? OnExecute(params object[] args)
	{
		bool flag = default;
		int num;
		if (args.Length != 0)
		{
			object obj = args[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		int num2 = num & (flag ? 1 : 0);
		Entity ownerEntity = OwnerEntity;
		IActiveBuff buff = Buff;
		if (num2 == 0 || !IsParameterValid || ownerEntity == null || !((ObjectBase)ownerEntity).Valid || buff == null)
		{
			return null;
		}
		Entity val = ResolveTarget(ownerEntity);
		BaseBuffComponent baseBuffComponent = ((val != null && ((ObjectBase)val).Valid) ? val.GetComponent<BaseBuffComponent>() : null);
		if (baseBuffComponent == null || !((EntityComponent)baseBuffComponent).Valid)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("目标类型", AddBuffTargetType);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "给指定目标添加Buff失败，未找到有效的目标Buff组件", buffer);
			return null;
		}
		long num3 = ((InstigatorType != EAddBuffInstigatorType.Owner) ? baseBuffComponent.CreatureDataId : (ownerEntity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0));
		if (num3 <= 0)
		{
			CombatLog instance2 = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("buffId", BuffId);
			buffer2[1] = ("施加者类型", InstigatorType);
			instance2.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "给指定目标添加Buff失败，未找到有效的施加者", buffer2);
			return null;
		}
		long[] buffIds = BuffIds;
		foreach (long buffId in buffIds)
		{
			baseBuffComponent.AddBuff(buffId, new AddBuffParam
			{
				InstigatorId = num3,
				PreMessageId = buff.MessageId,
				ServerId = buff.ServerId,
				Reason = $"Buff{BuffId}的额外效果给指定目标添加Buff"
			});
		}
		return null;
	}

	private Entity? ResolveTarget(Entity owner)
	{
		if (AddBuffTargetType == EAddBuffTargetType.Summoner)
		{
			long num = owner.GetComponent<CreatureDataComponent>()?.GetSummonerId() ?? 0;
			if (num <= 0)
			{
				return null;
			}
			return (Entity?)(object)CreatureModel.Instance.GetEntity(num)?.Entity;
		}
		return null;
	}
}
