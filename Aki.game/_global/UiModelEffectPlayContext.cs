using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class UiModelEffectPlayContext
{
	public string? EffectPath;

	public FTransformDouble Transform = MathUtils.Instance.DefaultTransformDouble;

	public USceneComponent? AttachTargetComponent;

	public bool Attached = true;

	public bool AttachLocationOnly;

	public FName SocketName = FNameUtil.EMPTY;

	public bool IsForceShow = true;

	public FVectorDouble Location = Vector.ZeroVectorDouble;

	public FRotator Rotator = Rotator.ZeroRotator;

	public FVectorDouble Scale = Vector.OneVectorDouble;

	public EAttachmentRule LocationRule;

	public EAttachmentRule RotationRule;

	public EAttachmentRule ScaleRule;

	public EEffectType EffectType = EEffectType.UiScene3D;

	public Action<ELoadEffectResult, int>? Callback;

	public void Reset()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		EffectPath = null;
		Transform = MathUtils.Instance.DefaultTransformDouble;
		AttachTargetComponent = null;
		Attached = true;
		AttachLocationOnly = false;
		SocketName = FNameUtil.EMPTY;
		IsForceShow = true;
		Location = Vector.ZeroVectorDouble;
		Rotator = Rotator.ZeroRotator;
		Scale = Vector.OneVectorDouble;
		LocationRule = (EAttachmentRule)0;
		RotationRule = (EAttachmentRule)0;
		ScaleRule = (EAttachmentRule)0;
		EffectType = EEffectType.UiScene3D;
		Callback = null;
	}

	public UiModelEffectPlayContext()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
	}
}
