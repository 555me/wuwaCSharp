using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.ExtraEffect;

public class AbnormalThunder : PeriodExecution
{
	protected float ReductionRateThunder;

	protected float ReductionRateExplode;

	protected long ExplodeBuffId;

	protected long ExecuteAddBuffId;

	public AbnormalThunder(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		if (parameters.ExtraEffectParameters_ != null)
		{
			ReductionRateThunder = float.Parse(((parameters.ExtraEffectParameters_.Length != 0) ? parameters.ExtraEffectParameters_[0] : null) ?? "0") * 0.0001f;
			ReductionRateExplode = float.Parse(((parameters.ExtraEffectParameters_.Length > 1) ? parameters.ExtraEffectParameters_[1] : null) ?? "0") * 0.0001f;
			ExplodeBuffId = long.Parse(((parameters.ExtraEffectParameters_.Length > 2) ? parameters.ExtraEffectParameters_[2] : null) ?? "0");
			ExecuteAddBuffId = long.Parse(((parameters.ExtraEffectParameters_.Length > 5) ? parameters.ExtraEffectParameters_[5] : null) ?? "0");
		}
	}

	public override object? OnExecute(params object[] args)
	{
		BuffEffectExecutePush();
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		BaseTagComponent? tagComponent = ownerBuffComponent.GetTagComponent();
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.异常状态.基础元素异常.屏蔽消层.电磁效应"]))
		{
			int num = (int)Math.Ceiling((float)Buff.StackCount * ReductionRateThunder);
			if (num > 0)
			{
				ownerBuffComponent.RemoveBuff(BuffId, num, "电磁效应触发时移除buff");
			}
		}
		ActiveBuffInternal buffById = ownerBuffComponent.GetBuffById(ExplodeBuffId);
		if (buffById != null)
		{
			int stackCount = (int)Math.Ceiling((float)buffById.StackCount * ReductionRateExplode);
			ownerBuffComponent.RemoveBuff(ExplodeBuffId, stackCount, "电磁效应触发时移除buff");
		}
		if (ExecuteAddBuffId > 0)
		{
			OwnerBuffComponent?.AddIterativeBuff(ExecuteAddBuffId, Buff, null, isIterable: true, "电磁效应触发时buff添加");
		}
		return null;
	}

	protected override void DoBuffStackOverflow(int oldStack, int newStack, int stackLimitMax)
	{
		int num = newStack - stackLimitMax;
		if (num > 0 && ExplodeBuffId > 0)
		{
			OwnerBuffComponent?.AddIterativeBuff(ExplodeBuffId, Buff, num, isIterable: true, "电磁效应叠层溢出添加");
		}
	}
}
