using System;
using CSharpScript.Core.Common;
using UnrealEngine;

public class SimpleNpcAnimationComponent : BaseAnimationComponent
{
	protected UCurveFloat? SlopeStepPeriodicCurve;

	protected UCurveFloat? SlopeStepSizeCurve;

	private readonly Vector TmpTargetSight = Vector.Create();

	private Quat? SightFixQuat;

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpDirect = Vector.Create();

	private readonly Vector TmpDirect2 = Vector.Create();

	private int? TemporaryHiddenHandle = 0;

	private int HiddenCount = -1;

	private const float TURN_SPEED = 0.36f;

	private const float TURN_RATIO = 0.04f;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(SimpleNpcActorComponent),
		typeof(CreatureDataComponent)
	};

	protected new SimpleNpcActorComponent? ActorComp => base.ActorComp as SimpleNpcActorComponent;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	private void ResetTemporaryHidden()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (HiddenCount > 0)
		{
			HiddenCount--;
		}
		else if (HiddenCount == 0)
		{
			ActorComp.EnableActor(TemporaryHiddenHandle.Value);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧 【隐藏结束】", new ReadOnlySpan<(string, object)>(("Entity:", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			TemporaryHiddenHandle = null;
			((USkinnedMeshComponent)((ACharacter)ActorComp.Actor).Mesh).VisibilityBasedAnimTickOption = DefaultVisibilityBasedAnimTickOption;
			HiddenCount = -1;
		}
	}

	protected override bool OnInit()
	{
		base.OnInit();
		SlopeStepPeriodicCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CharacterMovementCurves/AngleToStepFrequency.AngleToStepFrequency");
		SlopeStepSizeCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CharacterMovementCurves/AngleToStepLength.AngleToStepLength");
		if (SlopeStepPeriodicCurve == null || SlopeStepSizeCurve == null)
		{
			return false;
		}
		float 注释时的抬升角度 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetModelConfig().注释时的抬升角度;
		if (注释时的抬升角度 != 0f)
		{
			SightFixQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
			Quat.FindBetween(Vector.ForwardVectorProxy, Vector.Create((double)MathF.Cos(注释时的抬升角度 * ((float)Math.PI / 180f)), 0.0, (double)MathF.Sin(注释时的抬升角度 * ((float)Math.PI / 180f))), SightFixQuat);
		}
		return true;
	}

	protected override bool OnStart()
	{
		base.ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<SimpleNpcActorComponent>();
		TsBaseCharacter actor = base.ActorComp.Actor;
		if (((actor != null) ? ((ACharacter)actor).Mesh : null) == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)6, "模型仍未初始化", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		Actor = ActorComp.Actor;
		Mesh = ((ACharacter)Actor).Mesh;
		GetAnimInstanceFromMesh();
		if (MainAnimInstanceInternal == null)
		{
			return false;
		}
		InitBaseInfo();
		CheckNpcAnimationAssets();
		return true;
	}

	protected override void InitBaseInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SightDirect.DeepCopy(Vector.RightVectorProxy);
		SightDirect2.DeepCopy(Vector.RightVectorProxy);
		IsPlayer = false;
		DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
		SetAnimParams();
	}

	protected override void OnActivate()
	{
		StartAnimInstance();
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		ResetTemporaryHidden();
		UpdateHeadRotation(delta);
	}

	protected override void OnDisable(string reason)
	{
		if (HiddenCount >= 0)
		{
			ActorComp.EnableActor(TemporaryHiddenHandle.Value);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧 【组件Disable 隐藏结束】", new ReadOnlySpan<(string, object)>(("Entity:", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
		HiddenCount = -1;
		CommonNpcPerformComponent component = ((EntityComponent)this).Entity.GetComponent<CommonNpcPerformComponent>();
		if (component == null || !component.AnyIdleLoopMontagePlaying)
		{
			UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
			if (mainAnimInstanceInternal != null && ((UnrealObject)mainAnimInstanceInternal).IsValid())
			{
				MontageManager.StopMontage(new IStopMontageParam
				{
					Method = EStopMethod.BlendOut,
					BlendOutTime = 0f
				});
				UKuroAnimLibrary.EndAnimNotifyStates(MainAnimInstanceInternal);
			}
		}
	}

	private void UpdateHeadRotation(float delta)
	{
		if (EnableSightDirectInternal)
		{
			if (SightTargetItemId != 0 || SightTargetPoint != null)
			{
				UpdateSightTargetRotation(TmpTargetSight);
			}
			else
			{
				TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
			}
			LerpSightDirect(delta);
		}
	}

	private void LerpSightDirect(float delta)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TmpDirect.FromUeVector(TmpTargetSight);
		TmpQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
		TmpQuat.Inverse(TmpQuat);
		TmpDirect2.FromUeVector(TmpTargetSight);
		TmpQuat.RotateVector(TmpTargetSight, TmpTargetSight);
		ClampSightDirect(TmpTargetSight, TmpTargetSight);
		if (!SightDirectIsEqual || !TmpTargetSight.Equals(SightDirect, 9.999999747378752E-05))
		{
			BaseAnimationComponent.LerpDirect2dByMaxAngle(SightDirect2, TmpTargetSight, delta * 0.36f, SightDirect2);
			BaseAnimationComponent.LerpVector2dByAlpha(SightDirect, SightDirect2, 1f - MathF.Pow(0.04f, delta * 0.001f), SightDirect);
			SightDirectIsEqual = SightDirect.Equals(SightDirect2, 9.999999747378752E-05);
			if (SightDirect.ContainsNaN())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray9<(string, object)> buffer = default;
				buffer[0] = ("BeforeRotate", TmpDirect);
				buffer[1] = ("BeforeClamp", TmpDirect2);
				buffer[2] = ("TargetDirect", TmpTargetSight);
				buffer[3] = ("SightDirect", SightDirect);
				buffer[4] = ("SightDirect2", SightDirect2);
				buffer[5] = ("quatInverse", TmpQuat);
				buffer[6] = ("IsPlayer", IsPlayer);
				buffer[7] = ("CanResponseInput", false);
				buffer[8] = ("Delta", delta);
				instance.Error((ELogModule)29, (ELogAuthor)6, "UpdateHeadRotation Contains Nan.", (ReadOnlySpan<(string, object)>)buffer);
				SightDirect.Set(0.0, 1.0, 0.0);
				SightDirect2.Set(0.0, 1.0, 0.0);
			}
		}
	}

	private void UpdateSightTargetRotation(Vector @out)
	{
		BaseActorComponent sightTargetItem = GetSightTargetItem();
		if (sightTargetItem == null)
		{
			@out.DeepCopy(ActorComp.ActorForwardProxy);
			return;
		}
		(SightTargetPoint ?? sightTargetItem.ActorLocationProxy).Subtraction(ActorComp.ActorLocationProxy, TmpDirect);
		if (sightTargetItem is BaseCharacterComponent baseCharacterComponent)
		{
			Vector tmpDirect = TmpDirect;
			tmpDirect.Z += (double)(baseCharacterComponent.ScaledHalfHeight - ActorComp.ScaledHalfHeight);
		}
		else
		{
			Vector tmpDirect2 = TmpDirect;
			tmpDirect2.Z -= (double)ActorComp.ScaledHalfHeight;
		}
		if (TmpDirect.IsNearlyZero(9.999999747378752E-05))
		{
			@out.DeepCopy(ActorComp.ActorForwardProxy);
			return;
		}
		@out.DeepCopy(TmpDirect);
		SightFix(@out);
	}

	private void SightFix(Vector sightDirect)
	{
		if (SightFixQuat != null)
		{
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(sightDirect, sightDirect);
			SightFixQuat.RotateVector(sightDirect, sightDirect);
			ActorComp.ActorQuatProxy.RotateVector(sightDirect, sightDirect);
		}
	}

	private void SetAnimParams(bool bUseDistanceMap = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsMobilePlatform();
		FAnimUpdateRateParameters val = new FAnimUpdateRateParameters();
		int num = ((USkinnedMeshComponent)Mesh).LODInfo.Num();
		if (bUseDistanceMap)
		{
			val.bShouldUseDistanceMap = true;
			val.BaseVisibleDistanceThresholds.Empty(true);
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 50 : 800));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 200 : 1500));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 500 : 4000));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 1500 : 5000));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 2500 : 8000));
		}
		else
		{
			val.bShouldUseLodMap = true;
			val.LODToFrameSkipMap.Empty(0);
			for (int i = 0; i < num; i++)
			{
				val.LODToFrameSkipMap.Add(i, (i >= 2) ? (i - 1) : 0);
			}
		}
		val.BaseNonRenderedUpdateRate = 8;
		val.MaxEvalRateForInterpolation = 8;
		FAnimUpdateRateParameters val2 = new FAnimUpdateRateParameters();
		TArray<UActorComponent> val3 = ((AActor)Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int j = 0; j < val3.Num(); j++)
		{
			UActorComponent val4 = val3.Get(j);
			UActorComponent obj = ((val4 is USkeletalMeshComponent) ? val4 : null);
			((USkinnedMeshComponent)obj).bEnableUpdateRateOptimizations = true;
			((USkinnedMeshComponent)obj).SetAnimUpdateRateParameters(ref val2);
			((USkinnedMeshComponent)obj).VisibilityBasedAnimTickOption = DefaultVisibilityBasedAnimTickOption;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		SimpleNpcAnimationComponent simpleNpcAnimationComponent = (SimpleNpcAnimationComponent)(object)componentTemplate;
		if (simpleNpcAnimationComponent.SlopeStepPeriodicCurve == null)
		{
			SlopeStepPeriodicCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlopeStepPeriodicCurve), "SlopeStepPeriodicCurve"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.SlopeStepSizeCurve == null)
		{
			SlopeStepSizeCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlopeStepSizeCurve), "SlopeStepSizeCurve"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.TmpTargetSight != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTargetSight), "TmpTargetSight"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.SightFixQuat == null)
		{
			SightFixQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightFixQuat), "SightFixQuat"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.TmpDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpDirect), "TmpDirect"))
		{
			return false;
		}
		if (simpleNpcAnimationComponent.TmpDirect2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpDirect2), "TmpDirect2"))
		{
			return false;
		}
		TemporaryHiddenHandle = simpleNpcAnimationComponent.TemporaryHiddenHandle;
		HiddenCount = simpleNpcAnimationComponent.HiddenCount;
		return true;
	}
}
