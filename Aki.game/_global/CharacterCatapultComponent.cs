using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CharacterCatapultComponent : EntityComponent, IStaticVariableResetter, IMoveDebugToggle
{
	public const int MODEL_BUFFER_TIME_LENGTH = 200;

	public const int SUPER_CATAPULT_SKILL_ID = 400107;

	private const string TRACE_PROFILE = "AnimalCliffJump";

	private const int TRAJECTORY_TRACE_COUNT = 5;

	private const int MAX_TRAJECTORY_TRACE_COUNT = 10;

	private const double MAX_TRAJECTORY_CHORD_ERROR_SQUARED = 225.0;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private float RunTime;

	public bool LockRotator;

	private bool IsSuperCatapult;

	private bool OverrideVelocityDuringCatapult;

	private bool IsCatapulting;

	private Action? RiseFinishedCallback;

	private readonly Vector TempOffset = Vector.Create();

	private readonly Vector TempHit = Vector.Create();

	private readonly Vector TrajectoryMidpoint = Vector.Create();

	private bool DebugLog;

	private bool DebugDraw;

	private static Vector? _tmpVector;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent)
	};

	public BigJumpUnit CatapultUnit { get; private set; }

	private static Vector TmpVector => _tmpVector;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static CharacterCatapultComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_tmpVector = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		_tmpVector = null;
	}

	private void OnCustomMoveCatapult(float deltaSeconds)
	{
		if (!((double)deltaSeconds < 1E-08))
		{
			CatapultUnit.GetOffset(RunTime, deltaSeconds, TmpVector);
			float runTime = RunTime;
			RunTime += deltaSeconds;
			MoveComp.MoveCharacter(TmpVector, deltaSeconds);
			if (OverrideVelocityDuringCatapult)
			{
				CatapultUnit.GetSpeed(RunTime, TmpVector);
				MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			}
			if (LockRotator)
			{
				ActorComp?.SetInputRotator((IRotator)(object)CatapultUnit.GetEndRotator());
			}
			if (runTime < CatapultUnit.RisingTime && RunTime >= CatapultUnit.RisingTime)
			{
				Action? riseFinishedCallback = RiseFinishedCallback;
				RiseFinishedCallback = null;
				riseFinishedCallback?.Invoke();
			}
			if (RunTime > CatapultUnit.TimeLength)
			{
				StopCatapult("TimeLengthReached");
			}
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CatapultUnit = new BigJumpUnit();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		MoveComp.RegisterDebugToggle(this);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveCatapult, (Delegate)new Action<float>(OnCustomMoveCatapult));
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CustomMoveCatapult, (Delegate)new Action<float>(OnCustomMoveCatapult));
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		LogCatapultEnd("ComponentEnd");
		MoveComp?.UnregisterDebugToggle(this);
		RiseFinishedCallback = null;
		return true;
	}

	public void SetConfig(float time1, Vector startPoint, Vector middlePoint, Vector endPoint, string curvePath = "", float gravity2 = 1960f, Rotator? endRotator = null, Vector? gravityDirect = null, bool isSuperCatapult = false)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		IsSuperCatapult = isSuperCatapult;
		LockRotator = gravity2 > 0f;
		CatapultUnit.SetAll(time1, startPoint, middlePoint, endPoint, curvePath, gravity2, endRotator, gravityDirect);
		if (DebugDraw)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)ActorComp.Actor, startPoint.ToUeVector(false), 25f, 12, (Nullable)ColorUtils.LinearGreen, 5f, 2f);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)ActorComp.Actor, endPoint.ToUeVector(false), 25f, 12, (Nullable)ColorUtils.LinearRed, 5f, 2f);
		}
	}

	public void StartCatapult(Action? onRiseFinished = null, bool overrideVelocityDuringCatapult = false)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		LogCatapultEnd("Restart");
		CatapultUnit.SetStartPoint(ActorComp.ActorLocationProxy);
		CatapultUnit.Init();
		RunTime = 0f;
		IsCatapulting = true;
		RiseFinishedCallback = onRiseFinished;
		OverrideVelocityDuringCatapult = overrideVelocityDuringCatapult;
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 6,
			Context = "[CharacterCatapultComponent.StartCatapult]"
		});
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		component?.SetLocationAndRotatorWithModelBuffer(ActorComp.ActorLocationProxy.ToUeVector(false), CatapultUnit.GetEndRotator().ToUeRotator(), 200f, "Catapult Start");
		if (IsSuperCatapult)
		{
			UAnimMontage skillMontageInstance = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>().GetSkillMontageInstance(400107, 0);
			if (component?.MainAnimInstance != null && skillMontageInstance != null && ((UnrealObject)skillMontageInstance).IsValid())
			{
				float num = component.MainAnimInstance.Montage_GetPosition(skillMontageInstance);
				float num2 = (((UAnimSequenceBase)skillMontageInstance).SequenceLength - num) / CatapultUnit.RisingTime;
				component.MainAnimInstance.Montage_SetPlayRate(skillMontageInstance, num2);
			}
		}
		_ = DebugLog;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
		buffer[1] = ("CatapultUnit", CatapultUnit);
		buffer[2] = ("IsSuperCatapult", IsSuperCatapult);
		instance.Info((ELogModule)85, (ELogAuthor)6, "StartCatapult", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void StopCatapult(string reason = "ManualStop")
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		RiseFinishedCallback = null;
		LogCatapultEnd(reason);
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterCatapultComponent.StopCatapult]"
		});
		CatapultUnit.GetSpeed(RunTime, TmpVector);
		MoveComp.SetForceSpeed((IVector)(object)TmpVector);
	}

	private void OnMovementModeChanged(int entityId, EMovementMode previousMovementMode, EMovementMode newMovementMode, byte previousCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if ((int)previousMovementMode == 6 && previousCustomMode == 6 && ((int)newMovementMode != 6 || newCustomMode != 6))
		{
			LogCatapultEnd("MovementModeChanged", newMovementMode, newCustomMode);
		}
	}

	private void LogCatapultEnd(string reason, Nullable newMovementMode = null, byte? newCustomMode = null)
	{
		if (IsCatapulting)
		{
			IsCatapulting = false;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			ref(string, object) reference = ref buffer[1];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[2] = ("RunTime", RunTime);
			buffer[3] = ("CatapultUnit", CatapultUnit);
			buffer[4] = ("IsSuperCatapult", IsSuperCatapult);
			buffer[5] = ("NewMovementMode", newMovementMode);
			buffer[6] = ("NewCustomMode", newCustomMode);
			instance.Info((ELogModule)85, (ELogAuthor)6, "EndCatapult", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		DebugLog = debugLog;
		DebugDraw = debugDraw;
	}

	public bool IsTrajectoryClear(RangeComponent? landingRange = null)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
		float timeLength = CatapultUnit.TimeLength;
		if (capsuleComponent == null || !((UnrealObject)capsuleComponent).IsValid() || !((UPrimitiveComponent)capsuleComponent).K2_IsQueryCollisionEnabled() || timeLength <= 0f)
		{
			return false;
		}
		float scaledCapsuleRadius = capsuleComponent.GetScaledCapsuleRadius();
		float scaledCapsuleHalfHeight = capsuleComponent.GetScaledCapsuleHalfHeight();
		if (scaledCapsuleRadius <= 0f || scaledCapsuleHalfHeight < scaledCapsuleRadius)
		{
			return false;
		}
		UTraceCapsuleElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceCapsuleElement>(KuroTraceTypeQuery.IkGround, (UObject)(object)ActorComp.Actor, true, true);
		((UTraceBaseElement)traceTypeElement).SetDrawDebugTrace((EDrawDebugTrace)(DebugDraw ? 2 : 0));
		traceTypeElement.Radius = scaledCapsuleRadius;
		traceTypeElement.HalfHeight = scaledCapsuleHalfHeight;
		((UTraceBaseElement)traceTypeElement).ActorsToIgnore.Add((AActor)(object)ActorComp.Actor);
		int traceCount = 0;
		float startTime = 0f;
		float risingTime = CatapultUnit.RisingTime;
		float num = timeLength - risingTime;
		for (int i = 0; i < 5; i++)
		{
			float num2;
			if (i < 2)
			{
				num2 = risingTime * (float)(i + 1) / 2f;
			}
			else
			{
				num2 = ((i == 4) ? timeLength : (risingTime + num * (float)i / 4f));
			}
			if (!CheckTrajectoryInterval(capsuleComponent, traceTypeElement, startTime, num2, i == 4, landingRange, ref traceCount))
			{
				return false;
			}
			startTime = num2;
		}
		return true;
	}

	private bool CheckTrajectoryInterval(UCapsuleComponent capsule, UTraceCapsuleElement trace, float startTime, float endTime, bool isLastInterval, RangeComponent? landingRange, ref int traceCount)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (traceCount >= 10)
		{
			return false;
		}
		CatapultUnit.GetLocation(startTime, TempHit);
		CatapultUnit.GetLocation(endTime, TempOffset);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)trace, (IVector)(object)TempHit);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)trace, (IVector)(object)TempOffset);
		traceCount++;
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsule, (UTraceBaseElement)(object)trace, "AnimalCliffJump", "AnimalCliffJump"))
		{
			return true;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)trace).HitResult;
		if (hitResult.bStartPenetrating)
		{
			return false;
		}
		float num = startTime + (endTime - startTime) * 0.5f;
		CatapultUnit.GetLocation(num, TrajectoryMidpoint);
		FVectorDouble val = TrajectoryMidpoint.ToUeVector(false);
		FVectorDouble val2 = TempHit.ToUeVector(false);
		FVectorDouble val3 = TempOffset.ToUeVector(false);
		FVectorDouble val4 = (ref val2) + (ref val3);
		FVectorDouble val5 = (ref val4) / 2.0;
		FVectorDouble val6 = (ref val) - (ref val5);
		if (val6.SizeSquared() <= 225.0)
		{
			bool result = false;
			if (isLastInterval && landingRange != null)
			{
				TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)TempHit);
				result = AiRangeHelper.SimpleRangeContains(landingRange, (IVector)(object)TempHit);
			}
			return result;
		}
		if (CheckTrajectoryInterval(capsule, trace, startTime, num, isLastInterval: false, landingRange, ref traceCount))
		{
			return CheckTrajectoryInterval(capsule, trace, num, endTime, isLastInterval, landingRange, ref traceCount);
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterCatapultComponent characterCatapultComponent = (CharacterCatapultComponent)(object)componentTemplate;
		if (characterCatapultComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterCatapultComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		RunTime = characterCatapultComponent.RunTime;
		if (characterCatapultComponent.CatapultUnit == null)
		{
			CatapultUnit = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CatapultUnit), "CatapultUnit"))
		{
			return false;
		}
		LockRotator = characterCatapultComponent.LockRotator;
		IsSuperCatapult = characterCatapultComponent.IsSuperCatapult;
		OverrideVelocityDuringCatapult = characterCatapultComponent.OverrideVelocityDuringCatapult;
		IsCatapulting = characterCatapultComponent.IsCatapulting;
		if (characterCatapultComponent.RiseFinishedCallback == null)
		{
			RiseFinishedCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RiseFinishedCallback), "RiseFinishedCallback"))
		{
			return false;
		}
		if (characterCatapultComponent.TempOffset != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempOffset), "TempOffset"))
		{
			return false;
		}
		if (characterCatapultComponent.TempHit != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempHit), "TempHit"))
		{
			return false;
		}
		if (characterCatapultComponent.TrajectoryMidpoint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TrajectoryMidpoint), "TrajectoryMidpoint"))
		{
			return false;
		}
		DebugLog = characterCatapultComponent.DebugLog;
		DebugDraw = characterCatapultComponent.DebugDraw;
		return true;
	}
}
