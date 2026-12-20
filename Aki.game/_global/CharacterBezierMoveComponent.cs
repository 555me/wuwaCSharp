using System;
using UnrealEngine;

public class CharacterBezierMoveComponent : EntityComponent, IStaticVariableResetter
{
	private const string DISABLE_REASON = "BezierMove";

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private UeMovementTickManageComponent? UeMovementComp;

	private BezierMoveUnit? BezierUnit;

	private float RunTime;

	private int? DisableKey;

	private int UeMovementCompDisableHandle;

	private EBezierMoveFacingMode FacingMode;

	private static Vector? _tmpVector;

	private static Vector? _tmpVector2;

	private static Rotator? _tmpRotator;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	public bool Moving => !DisableKey.HasValue;

	private static Vector TmpVector => _tmpVector;

	private static Vector TmpVector2 => _tmpVector2;

	private static Rotator TmpRotator => _tmpRotator;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterBezierMoveComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_tmpVector = Vector.Create();
		_tmpVector2 = Vector.Create();
		_tmpRotator = Rotator.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		_tmpVector = null;
		_tmpVector2 = null;
		_tmpRotator = null;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		BezierUnit = new BezierMoveUnit();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		UeMovementComp = ((EntityComponent)this).Entity.GetComponent<UeMovementTickManageComponent>();
		DisableKey = ((EntityComponent)this).Disable("[CharacterBezierMove.OnStart] 默认Disable");
		return true;
	}

	protected override bool OnEnd()
	{
		StopBezierMove();
		return true;
	}

	public void SetConfig(Vector startPoint, Vector endPoint, Vector startSpeed, Vector endSpeed, float maxSpeed, EBezierMoveFacingMode facingMode = EBezierMoveFacingMode.Facing2D)
	{
		FacingMode = facingMode;
		BezierUnit.SetAll(startPoint, endPoint, startSpeed, endSpeed, maxSpeed);
	}

	public void StartBezierMove()
	{
		if (ActorComp != null && MoveComp != null)
		{
			BezierUnit.SetStartPoint(ActorComp.ActorLocationProxy);
			BezierUnit.Init();
			RunTime = 0f;
			if (DisableKey.HasValue)
			{
				((EntityComponent)this).Enable(DisableKey, "CharacterBezierMove.StartBezierMove");
				DisableKey = null;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("BezierUnit", BezierUnit);
			buffer[2] = ("FacingMode", FacingMode);
			instance.Info((ELogModule)85, (ELogAuthor)6, "StartBezierMove", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void StopBezierMove()
	{
		if (!DisableKey.HasValue)
		{
			DisableKey = ((EntityComponent)this).Disable("[CharacterBezierMove.StopBezierMove] 移动结束");
		}
	}

	protected override void OnEnable()
	{
		if (UeMovementComp != null && UeMovementCompDisableHandle == 0)
		{
			UeMovementCompDisableHandle = ((EntityComponent)UeMovementComp).Disable("BezierMove");
		}
	}

	protected override void OnDisable(string reason)
	{
		if (UeMovementComp != null && UeMovementCompDisableHandle != 0)
		{
			((EntityComponent)UeMovementComp).Enable((int?)UeMovementCompDisableHandle, "BezierMove");
			UeMovementCompDisableHandle = 0;
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.ConsumeRootMotion();
			BezierUnit.GetSpeed(RunTime, TmpVector);
			MoveComp?.SetForceSpeed((IVector)(object)TmpVector);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return;
		}
		float num = delta * 0.001f;
		if (!((double)num < 1E-08))
		{
			RunTime += num;
			bool flag = RunTime >= BezierUnit.TimeLength;
			if (flag)
			{
				RunTime = BezierUnit.TimeLength;
			}
			BezierUnit.GetLocation(RunTime, TmpVector);
			ActorComp.SetActorLocationNoTeleport(TmpVector.ToUeVector(false), "[CharacterBezierMoveComponent.OnTick]");
			BezierUnit.GetSpeed(RunTime, TmpVector);
			ActorComp.SetActorVelocity(TmpVector);
			ActorComp.ResetCachedVelocityTime();
			UpdateFacing(TmpVector);
			if (flag)
			{
				StopBezierMove();
			}
		}
	}

	private void UpdateFacing(Vector speed)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (FacingMode == EBezierMoveFacingMode.None || ActorComp == null)
		{
			return;
		}
		TmpVector2.DeepCopy(speed);
		if (TmpVector2.Normalize(9.99999993922529E-09))
		{
			Vector val = MoveComp?.GravityUp ?? Vector.UpVectorProxy;
			if (FacingMode == EBezierMoveFacingMode.Facing2D)
			{
				MathUtils.Instance.LookRotationUpFirst(TmpVector2, val, (object)TmpRotator);
			}
			else
			{
				MathUtils.Instance.LookRotationForwardFirst(TmpVector2, val, (object)TmpRotator);
			}
			ActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "[CharacterBezierMoveComponent.UpdateFacing]", sweep: false);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorComp.ActorForwardProxy));
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterBezierMoveComponent characterBezierMoveComponent = (CharacterBezierMoveComponent)(object)componentTemplate;
		if (characterBezierMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterBezierMoveComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterBezierMoveComponent.UeMovementComp == null)
		{
			UeMovementComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeMovementComp), "UeMovementComp"))
		{
			return false;
		}
		if (characterBezierMoveComponent.BezierUnit == null)
		{
			BezierUnit = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BezierUnit), "BezierUnit"))
		{
			return false;
		}
		RunTime = characterBezierMoveComponent.RunTime;
		DisableKey = characterBezierMoveComponent.DisableKey;
		UeMovementCompDisableHandle = characterBezierMoveComponent.UeMovementCompDisableHandle;
		FacingMode = characterBezierMoveComponent.FacingMode;
		return true;
	}
}
