using System;

public class ModifyTeamMemberBuff(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private ETeamMemberType MemberType;

	private bool AddBuff = true;

	private long[] BuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			MemberType = ETeamMemberType.Self;
			AddBuff = true;
			BuffIds = Array.Empty<long>();
			return;
		}
		MemberType = ((extraEffectParameters_.Length != 0) ? ((ETeamMemberType)int.Parse(extraEffectParameters_[0])) : ETeamMemberType.Self);
		AddBuff = extraEffectParameters_.Length <= 1 || int.Parse(extraEffectParameters_[1]) == 0;
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array = extraEffectParameters_[2].Split('#');
			BuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				BuffIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			BuffIds = Array.Empty<long>();
		}
	}

	public override object? OnExecute(params object[] args)
	{
		switch (MemberType)
		{
		case ETeamMemberType.Self:
			DoExecute(OwnerEntity);
			break;
		case ETeamMemberType.LocalFormation:
		case ETeamMemberType.AllFormation:
		{
			bool onlyMyRole = MemberType == ETeamMemberType.LocalFormation;
			foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole))
			{
				DoExecute((Entity?)(object)teamEntity?.Entity);
			}
			break;
		}
		}
		return null;
	}

	private void DoExecute(Entity? entity)
	{
		if (entity == null)
		{
			return;
		}
		BaseBuffComponent component = entity.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return;
		}
		if (AddBuff)
		{
			for (int i = 0; i < BuffIds.Length; i++)
			{
				component.AddIterativeBuff(BuffIds[i], Buff, null, isIterable: true, $"Buff{BuffId}的额外效果ModifyTeamMemberBuff导致的添加");
			}
		}
		else
		{
			for (int j = 0; j < BuffIds.Length; j++)
			{
				component.RemoveBuff(BuffIds[j], -1, $"Buff{BuffId}的额外效果ModifyTeamMemberBuff");
			}
		}
	}

	public override string GetDebugEffectString()
	{
		string value = "自己";
		if (MemberType == ETeamMemberType.LocalFormation)
		{
			value = "小队";
		}
		else if (MemberType == ETeamMemberType.AllFormation)
		{
			value = "队伍";
		}
		return $"buff{BuffId} {(AddBuff ? "添加" : "移除")}{value}的buff{string.Join(",", BuffIds)}";
	}
}
