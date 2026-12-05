using System;

public class AddBuffTrigger(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : PassiveEffects(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private long[] BuffIds = Array.Empty<long>();

	private EPassiveEffectTargetType InstigatorType = EPassiveEffectTargetType.ForBuffInstigator;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		EventType = (EBuffTriggerType)int.Parse(extraEffectParameters_[0]);
		TargetType = (EPassiveEffectTargetType)int.Parse(extraEffectParameters_[1]);
		string[] array = extraEffectParameters_[2].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
		InstigatorType = ((extraEffectParameters_.Length > 3) ? ((EPassiveEffectTargetType)int.Parse(extraEffectParameters_[3])) : EPassiveEffectTargetType.ForBuffInstigator);
	}

	public override object? OnExecute(params object[] parameters)
	{
		IBuffComponent effectTarget = GetEffectTarget();
		IBuffComponent targetByType = GetTargetByType(InstigatorType);
		if (effectTarget == null)
		{
			return null;
		}
		IActiveBuff buffByHandle = OwnerBuffComponent.GetBuffByHandle(ActiveHandleId);
		if (buffByHandle != null && buffByHandle.IsValid())
		{
			for (int i = 0; i < BuffIds.Length; i++)
			{
				effectTarget.AddIterativeBuff(BuffIds[i], buffByHandle, null, isIterable: true, $"因为触发其它buff额外效果而添加（前置buff Id={BuffId}, handle={ActiveHandleId}）", ExecuteContext?.BulletMessageId, targetByType);
			}
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
