using System;

public class ModifyFormationAttributeDecreaseRate : BuffEffect
{
	protected EFormationAttributeId? AttributeId;

	protected float Rate;

	protected string? ModifierHandle;

	public ModifyFormationAttributeDecreaseRate(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0 || string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)20, "SetFormationAttributeRate参数错误，没有合法的队伍属性id", new ReadOnlySpan<(string, object)>(("buffId", (object)BuffId)));
			return;
		}
		AttributeId = (EFormationAttributeId)int.Parse(extraEffectParameters_[0]);
		Rate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
		ModifierHandle = $"buff{ActiveHandleId}";
	}

	public override void OnCreated()
	{
		if (AttributeId.HasValue && CheckExecutable())
		{
			FormationAttributeController.Instance.AddSpeedModifier(ModifierHandle, AttributeId.Value, EModifierType.DecreaseModify, Rate);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (AttributeId.HasValue && CheckExecutable())
		{
			FormationAttributeController.Instance.RemoveSpeedModifier(ModifierHandle, AttributeId.Value);
		}
	}
}
