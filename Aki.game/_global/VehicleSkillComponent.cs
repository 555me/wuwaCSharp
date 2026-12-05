using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using UnrealEngine;

public class VehicleSkillComponent : BaseSkillComponent
{
	[StaticVariableRuleIgnore]
	private static readonly Stat StatDoSkillBegin6 = Stat.Create("Vehicle DoSkillBegin Target&Rotation", "", "");

	private VehicleAnimationComponent? AnimComp;

	private VehicleMoveComponent? MoveComp;

	private VehicleActorComponent? VehicleActorComp;

	public override Type[] Dependencies => new Type[1] { typeof(VehicleActorComponent) };

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInit()
	{
		if (!base.OnInit())
		{
			return false;
		}
		AnimComp = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		VehicleActorComp = ActorComp as VehicleActorComponent;
		return true;
	}

	public override UAnimInstance? GetMainAnimInstance()
	{
		return AnimComp.MainAnimInstance;
	}

	protected override void DoSkillBeginMoveAction(Skill skill, SSkillInfo info)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止移动"]))
		{
			MoveComp?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		}
		SetSkillTargetDirection(TEnumAsByte<ESkillTargetDirection>.op_Implicit(info.SkillDirection), TEnumAsByte<ESkillTargetPriority>.op_Implicit(info.SkillTarget.SkillTargetPriority));
		AnimComp?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Skill, enableAutoCancel: false);
	}

	public void SetSkillTargetDirection(ESkillTargetDirection direction, ESkillTargetPriority priority = ESkillTargetPriority.摇杆方向优先)
	{
		BaseLockOnComponent? lockOnComp = LockOnComp;
		if (lockOnComp == null || !((EntityComponent)lockOnComp).Valid)
		{
			return;
		}
		switch (direction)
		{
		case ESkillTargetDirection.技能目标方向:
		{
			EntityHandle? skillTarget2 = SkillTarget;
			if (skillTarget2 != null && skillTarget2.Valid)
			{
				TurnToSkillTarget();
			}
			else if (priority == ESkillTargetPriority.镜头方向优先_精准模式_)
			{
				TurnToCameraDir();
			}
			else
			{
				TurnToInputDir();
			}
			break;
		}
		case ESkillTargetDirection.技能目标方向_载具专用_:
		{
			EntityHandle? skillTarget = SkillTarget;
			if (skillTarget != null && skillTarget.Valid)
			{
				TurnToSkillTarget();
			}
			else if (priority == ESkillTargetPriority.镜头方向优先_精准模式_)
			{
				TurnToCameraDir();
			}
			break;
		}
		case ESkillTargetDirection.摇杆方向:
			TurnToInputDir();
			break;
		case ESkillTargetDirection.相机方向:
			TurnToCameraDir();
			break;
		case ESkillTargetDirection.角色方向:
			break;
		}
	}

	private void TurnToInputDir()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (VehicleActorComp.IsAutonomousProxy && IsHasInputDir())
		{
			MathUtils.Instance.LookRotationUpFirst(VehicleActorComp.InputDirectProxy, MoveComp.GravityUp, (object)TmpRotator);
			TmpTransform.Set((IVector)(object)VehicleActorComp.ActorLocationProxy, (IQuat)(object)TmpRotator.Quaternion((Quat)null), (IVector)(object)VehicleActorComp.ActorScaleProxy);
			VehicleActorComp.SetActorTransform(TmpTransform.ToUeTransform(), "载具.释放技能.转向输入方向", sweep: false, ESetRotationPriority.Skill);
		}
	}

	public bool IsHasInputDir()
	{
		if (!CheckIsLoaded())
		{
			return false;
		}
		Vector inputDirectProxy = VehicleActorComp.InputDirectProxy;
		if (0.0 < Math.Abs(inputDirectProxy.X) || 0.0 < Math.Abs(inputDirectProxy.Y))
		{
			return true;
		}
		return false;
	}

	private void TurnToCameraDir()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Rotator tmpRotator = TmpRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tmpRotator.FromUeRotator(ref cameraRotation);
		TmpRotator.Vector(TmpVector);
		MathUtils.Instance.LookRotationUpFirst(TmpVector, VehicleActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
		TmpTransform.Set((IVector)(object)VehicleActorComp.ActorLocationProxy, (IQuat)(object)TmpRotator.Quaternion((Quat)null), (IVector)(object)VehicleActorComp.ActorScaleProxy);
		VehicleActorComp.SetActorTransform(TmpTransform.ToUeTransform(), "载具.释放技能.转向摄像机方向", sweep: false, ESetRotationPriority.Skill);
	}

	private void TurnToSkillTarget()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (SkillTarget != null)
		{
			Vector tmpVector = TmpVector;
			FTransformDouble targetTransform = GetTargetTransform();
			FVectorDouble location = targetTransform.GetLocation();
			tmpVector.FromUeVector(ref location);
			TmpVector.SubtractionEqual(VehicleActorComp.ActorLocationProxy);
			MathUtils.Instance.LookRotationUpFirst(TmpVector, VehicleActorComp?.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)TmpRotator);
			VehicleActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "载具.释放技能.转向技能目标", sweep: false);
		}
	}

	protected override void DoSkillEndMoveAction(SSkillInfo info)
	{
		AnimComp?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.Skill);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleSkillComponent vehicleSkillComponent = (VehicleSkillComponent)(object)componentTemplate;
		if (vehicleSkillComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (vehicleSkillComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (vehicleSkillComponent.VehicleActorComp == null)
		{
			VehicleActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleActorComp), "VehicleActorComp"))
		{
			return false;
		}
		return true;
	}
}
