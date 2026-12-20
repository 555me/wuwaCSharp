using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

public sealed class SummonedSkillEndConfig
{
	public PD_CharacterControllerData_C? EndMaterial { get; init; }

	public TSoftObjectPtr<UEffectModelBase>? EndEffect { get; init; }

	public FVector EffectLocationOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		init
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float HideDelay { get; init; }

	public string Reason { get; init; } = "SummonedSkillUtil";
}
