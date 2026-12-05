using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class CharacterPendulumComponent : EntityComponent
{
	private const int LIMIT_FRAME_TIME = 33;

	private const int LIMIT_FRAME_TIME2 = 50;

	private const int UPDATE_UP_Z = 5;

	private const int UPDATE_UP_Z2 = 11;

	private const int LIMIT_FORCE = 600000;

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector = Vector.Create();

	private TsBaseCharacter? Player;

	private bool HookedInternal;

	private double UpLengthInternal;

	private readonly Vector GrabPointInternal = Vector.Create();

	private string SocketNameInternal = "";

	private double RopeForceInternal;

	private double DistanceRopeToActorInternal;

	private float AirControlInternal;

	private int FrameIndex;

	private float DefaultAirControl;

	private readonly Vector Velocity = Vector.Create();

	private readonly Action<float> ReceivePendulumEvent = (float deltaTime) =>
	{
	};

	private readonly Action<int, EMovementMode, EMovementMode, byte, byte> OnCharMovementModeChanged = (int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode) =>
	{
	};

	public bool Hooked
	{
		get
		{
			return HookedInternal;
		}
		set
		{
			HookedInternal = value;
		}
	}

	public double UpLength
	{
		get
		{
			return UpLengthInternal;
		}
		set
		{
			UpLengthInternal = value;
		}
	}

	public FVectorDouble GrabPoint
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return GrabPointInternal.ToUeVector(false);
		}
		set
		{
			GrabPointInternal.FromUeVector(ref value);
		}
	}

	public string SocketName
	{
		get
		{
			return SocketNameInternal;
		}
		set
		{
			SocketNameInternal = value;
		}
	}

	public double RopeForce
	{
		get
		{
			return RopeForceInternal;
		}
		set
		{
			RopeForceInternal = value;
		}
	}

	public double DistanceRopeToActor
	{
		get
		{
			return DistanceRopeToActorInternal;
		}
		set
		{
			DistanceRopeToActorInternal = value;
		}
	}

	public float AirControl
	{
		get
		{
			return AirControlInternal;
		}
		set
		{
			AirControlInternal = value;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		CharacterActorComponent characterActorComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		Player = characterActorComponent.Actor;
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CustomMovePendulum, ReceivePendulumEvent);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharMovementModeChanged);
		UCharacterMovementComponent characterMovement = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>().CharacterMovement;
		DefaultAirControl = characterMovement.AirControl;
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CustomMovePendulum, ReceivePendulumEvent);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharMovementModeChanged);
		BreakRope();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (1 == FrameIndex)
		{
			FrameIndex = 0;
		}
		else
		{
			ThrowRopeAndSwing(delta);
		}
	}

	protected void DrawCube(FTransformDouble transform, float duration)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		int num = 156;
		FLinearColor val = new FLinearColor((float)num, (float)num, (float)num, (float)num);
		FVectorDouble location = transform.GetLocation();
		int num2 = 10;
		FVector val2 = new FVector((float)num2, (float)num2, (float)num2);
		FVectorDouble val3 = new FVectorDouble((double)val2.X * 0.5, (double)val2.Y * 0.5, (double)val2.Z * 0.5);
		FRotator val4 = transform.Rotator();
		int num3 = 30;
		UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, location, val3, val, val4, duration, (float)num3);
		double num4 = 0.5;
		FVectorDouble val5 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(num4, num4, num4));
		FVectorDouble val6 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(0.0 - num4, 0.0 - num4, 0.0 - num4));
		int num5 = 15;
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val5, val6, val, duration, (float)num5);
		FVectorDouble val7 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(num4, 0.0 - num4, num4));
		FVectorDouble val8 = UKismetMathLibrary.D_TransformLocation(ref transform, new FVectorDouble(0.0 - num4, num4, num4));
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val7, val8, val, duration, (float)num5);
	}

	private void ThrowRopeAndSwing(double delta)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		if (!HookedInternal)
		{
			return;
		}
		Vector velocity = Velocity;
		FVectorDouble val = ((AActor)Player).D_GetVelocity();
		velocity.FromUeVector(ref val);
		double num = 1.0;
		if (delta > 33.0)
		{
			double num2 = ((delta > 50.0) ? (delta / 50.0) : (delta / 33.0));
			num = Velocity.Size() / num2;
			if (1.0 < num && Velocity.Z < 0.0)
			{
				CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
				int num3 = ((delta > 50.0) ? 11 : 5);
				TmpVector.Set(0.0, 0.0, Math.Abs(Velocity.Z) / num * (double)num3);
				component.MoveCharacter(TmpVector, (float)(delta * 0.0010000000474974513), "钩锁.ThrowRopeAndSwing");
			}
		}
		Vector val2 = Vector.Create((IVector)(object)((AActor)Player).D_K2_GetActorLocation());
		val2.Subtraction(GrabPointInternal, val2);
		double num4 = Vector.DotProduct(Velocity, val2);
		val2.Normalize(9.99999993922529E-09);
		Vector val3 = Vector.Create();
		val2.Multiply(num4, val3);
		val3.Multiply(RopeForce, val3);
		UCharacterMovementComponent? characterMovement = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>().CharacterMovement;
		if (val3.Size() > 600000.0)
		{
			val3.Normalize(9.99999993922529E-09);
			val3.Multiply(600000.0, val3);
		}
		characterMovement.AddForce(val3.ToUeVectorOld());
		characterMovement.AirControl = AirControlInternal;
	}

	private void BreakRope()
	{
		HookedInternal = false;
		((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>().CharacterMovement.AirControl = DefaultAirControl;
	}

	public void SetPendulumData(double addVelocityX, double addVelocityY, double addVelocityZ, double forwardLossPercentage, double lossPercentage, double gravity, double friction, double deceleration, double accelerator, double maxSpeed, double maxFallingSpeed)
	{
		HookedInternal = true;
		FrameIndex = 1;
	}

	public void Reset()
	{
		FrameIndex = 0;
		BreakRope();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPendulumComponent characterPendulumComponent = (CharacterPendulumComponent)(object)componentTemplate;
		if (characterPendulumComponent.Player == null)
		{
			Player = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Player), "Player"))
		{
			return false;
		}
		HookedInternal = characterPendulumComponent.HookedInternal;
		UpLengthInternal = characterPendulumComponent.UpLengthInternal;
		if (characterPendulumComponent.GrabPointInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GrabPointInternal), "GrabPointInternal"))
		{
			return false;
		}
		SocketNameInternal = characterPendulumComponent.SocketNameInternal;
		RopeForceInternal = characterPendulumComponent.RopeForceInternal;
		DistanceRopeToActorInternal = characterPendulumComponent.DistanceRopeToActorInternal;
		AirControlInternal = characterPendulumComponent.AirControlInternal;
		FrameIndex = characterPendulumComponent.FrameIndex;
		DefaultAirControl = characterPendulumComponent.DefaultAirControl;
		if (characterPendulumComponent.Velocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Velocity), "Velocity"))
		{
			return false;
		}
		if (characterPendulumComponent.ReceivePendulumEvent != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReceivePendulumEvent), "ReceivePendulumEvent"))
		{
			return false;
		}
		if (characterPendulumComponent.OnCharMovementModeChanged != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnCharMovementModeChanged), "OnCharMovementModeChanged"))
		{
			return false;
		}
		return true;
	}
}
