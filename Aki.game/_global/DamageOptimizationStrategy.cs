using System;

public class DamageOptimizationStrategy : BaseOptimizationStrategy
{
	private int DamageOptimizationId;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override void OnEnable()
	{
		Log.Instance.Info((ELogModule)258, (ELogAuthor)58, "DamageUIOptimizationStrategy Enable", default(ReadOnlySpan<(string, object)>));
		DamageOptimizationId = DamageUiController.Instance.EnableDamageViewOptimization();
	}

	protected override void OnDisable()
	{
		Log.Instance.Info((ELogModule)258, (ELogAuthor)58, "DamageUIOptimizationStrategy Disable", default(ReadOnlySpan<(string, object)>));
		DamageUiController.Instance.DisableDamageViewOptimization(DamageOptimizationId);
	}
}
