using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.AI.AIFunctionCommon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.ControlMonster;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMoveBlueprintFunctionLibrary.TsMoveBlueprintFunctionLibrary_C")]
public class TsMoveBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetActorRotationWithPriority_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator value;

		[FieldOffset(16)]
		public bool sweep;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SetActorLocationWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(40)]
		public FString context;

		[FieldOffset(56)]
		public nint __WorldContext;

		[FieldOffset(64)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SetActorLocationAndRotationWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public FRotator rotation;

		[FieldOffset(44)]
		public bool sweep;

		[FieldOffset(48)]
		public FString context;

		[FieldOffset(64)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetActorRotationWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator rotation;

		[FieldOffset(16)]
		public bool sweep;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __AddActorWorldOffsetWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble offset;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(40)]
		public FString context;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __AddActorWorldOffsetWithContextAndReset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble offset;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(40)]
		public FString context;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __AddActorLocalOffsetWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble offset;

		[FieldOffset(32)]
		public bool sweep;

		[FieldOffset(40)]
		public FString context;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddActorWorldRotationWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator rotation;

		[FieldOffset(16)]
		public bool sweep;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddActorLocalRotationWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator rotation;

		[FieldOffset(16)]
		public bool sweep;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __ActorTeleportToWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble location;

		[FieldOffset(32)]
		public FRotator rotation;

		[FieldOffset(48)]
		public FString context;

		[FieldOffset(64)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetActorLookAtWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble targetPoint;

		[FieldOffset(32)]
		public FString context;

		[FieldOffset(48)]
		public nint __WorldContext;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __ActorKuroMoveAlongFloorWithContext_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FVector velocity;

		[FieldOffset(16)]
		public float deltaSeconds;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetInputDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetInputDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble direct;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetInputRotator_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetInputRotator_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator rotator;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetCharacterHidden_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isHidden;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString reason;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetHiddenMovementMode_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isHidden;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanResponseInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanJumpPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanWalkPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHeightAboveGround_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float detectedHeight;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAcceleration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAimYawRate_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1848)]
	protected ref struct __GetMovementData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SmoothCharacterRotation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator target;

		[FieldOffset(16)]
		public float speed;

		[FieldOffset(24)]
		public FString context;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HasMoveInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HasMoveInputOrTickIntervalAndModelBuffer_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HasRotatorInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsMoving_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsJump_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetGroundedTime_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsFallingIntoWater_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetForceSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble speed;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetAddMove_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint mesh;

		[FieldOffset(16)]
		public FVectorDouble speed;

		[FieldOffset(40)]
		public float timeLength;

		[FieldOffset(48)]
		public nint curve;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StopAddMove_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint mesh;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 200)]
	protected ref struct __FixActorLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble target;

		[FieldOffset(32)]
		public float offset;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StopAllAddMove_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetAddMoveWorld_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint mesh;

		[FieldOffset(16)]
		public FVectorDouble speed;

		[FieldOffset(40)]
		public float timeLength;

		[FieldOffset(48)]
		public nint curve;

		[FieldOffset(56)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetAddMoveWorldSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint mesh;

		[FieldOffset(16)]
		public FVectorDouble speed;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetAddMoveOffset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble offset;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetAddMoveRotation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public FRotator rotation;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEnterWaterState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isEnter;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetClimbState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public AkiClient.Game.Aki.Character.BaseCharacter.SClimbState __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetClimbRadius_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetClimbInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public AkiClient.Game.Aki.Character.BaseCharacter.SClimbInfo __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __KickExitCheck_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanClimbPress_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnEnterClimb_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnExitClimb_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DealClimbUpStart_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __FinishClimbDown_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DealClimbUpFinish_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetClimbState_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte climbState;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEnterClimbType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte enterType;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetExitClimbType_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public byte exitType;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetSwimLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetWaterLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetWaterVolume_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetClimbOnWallAngle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetUseDebugMovementSetting_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool newSelect;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 112)]
	protected ref struct __SetDebugMovementSetting_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte newSetting;

		[FieldOffset(104)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetLockedRotation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool lockedRotation;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetLockedRotation_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetFallingHorizontalMaxSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float speed;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearFallingHorizontalMaxSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __DetectClimbWithDirect_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool bSprintEnter;

		[FieldOffset(8)]
		public FVectorDouble direct;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TurnToTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint target;

		[FieldOffset(16)]
		public float speed;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMonsterMoveDirection_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetRoleBody_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetRacingRightSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetPendulumData_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float addVelocityX;

		[FieldOffset(8)]
		public float addVelocityY;

		[FieldOffset(12)]
		public float addVelocityZ;

		[FieldOffset(16)]
		public float forwardLossPercentage;

		[FieldOffset(20)]
		public float lossPercentage;

		[FieldOffset(24)]
		public float gravity;

		[FieldOffset(28)]
		public float friction;

		[FieldOffset(32)]
		public float deceleration;

		[FieldOffset(36)]
		public float accelerator;

		[FieldOffset(40)]
		public float maxSpeed;

		[FieldOffset(44)]
		public float maxFallingSpeed;

		[FieldOffset(48)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __Reset_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetGrabPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble point;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetGrabPoint_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetHooked_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isHooked;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetHooked_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetSocketName_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString socketName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetRopeForce_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float ropeForce;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetRopeForce_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDistanceRopeToActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float ropeForce;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetDistanceRopeToActor_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetAirControl_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float airControl;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAirControl_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetUpLength_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float length;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCanMoveFromInput_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool canMove;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoMove_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoMoveMonster_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateAnimInfoMoveRoleNpc_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint animLogicParams;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TurnOnAutomaticFlightMode_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint dataAsset;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TurnOffAutomaticFlightMode_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TurnOnCameraDrivenAutoFlightMode_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint dataAsset;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TurnOffCameraDrivenAutoFlightMode_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SimpleSwim_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float deltaSeconds;

		[FieldOffset(8)]
		public float detectedHeight;

		[FieldOffset(16)]
		public FVectorDouble currentSpeed;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __EnterRoll_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public float targetSpeed;

		[FieldOffset(8)]
		public float friction;

		[FieldOffset(12)]
		public float accelOnGround;

		[FieldOffset(16)]
		public float gravity;

		[FieldOffset(20)]
		public float stepUpHeight;

		[FieldOffset(24)]
		public float maxSpeed;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeaveRoll_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnterKite_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __LerpVelocityBlend_FunctionParams
	{
		[FieldOffset(0)]
		public FVeloctiyBlend outVeloctiyBlend;

		[FieldOffset(16)]
		public FVeloctiyBlend to;

		[FieldOffset(32)]
		public float alpha;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public FVeloctiyBlend __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __MoveCharacter_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FVectorDouble targetLocation;

		[FieldOffset(32)]
		public float speed;

		[FieldOffset(36)]
		public int arriveDist;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __StartAssistedWalk_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterAssistedWalkIdle_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnterAssistedWalking_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeftAssistedWalking_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeftStartSwing_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeftLoopSwing_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __LeftEndSwing_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ResetClimbConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnableGoThrough_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int goThroughPriority;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DisableGoThrough_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AnimTurnStart_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AnimTurnFinish_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool isGoingMove;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCustomMovementFlowerFlying_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCustomMovementExtension_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int customMovementMode;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	private const int MIN_ROTATOR_ANGLE = 10;

	private const float MAX_SIMPLE_SWIM_DELTA = 0.15f;

	[StaticVariableRuleIgnore]
	private static Vector tmpVector;

	[StaticVariableRuleIgnore]
	private static Vector tmpVector2;

	[StaticVariableRuleIgnore]
	private static Quat tmpQuat;

	[StaticVariableRuleIgnore]
	private static Rotator tmpRotator;

	private static UTraceLineElement? WaterTraceInternal;

	private static UTraceLineElement? GroundTraceInternal;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMoveBlueprintFunctionLibrary.TsMoveBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static UTraceLineElement WaterTrace
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			if (WaterTraceInternal == null)
			{
				UTraceLineElement val = new UTraceLineElement();
				((UTraceBaseElement)val).bIsSingle = true;
				((UTraceBaseElement)val).bIgnoreSelf = true;
				((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
				TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
				TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
				WaterTraceInternal = val;
			}
			return WaterTraceInternal;
		}
	}

	private static UTraceLineElement GroundTrace
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			if (GroundTraceInternal == null)
			{
				UTraceLineElement val = new UTraceLineElement();
				((UTraceBaseElement)val).bIsSingle = true;
				((UTraceBaseElement)val).bIgnoreSelf = true;
				((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
				TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
				TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
				GroundTraceInternal = val;
			}
			return GroundTraceInternal;
		}
	}

	static TsMoveBlueprintFunctionLibrary()
	{
		tmpVector = Vector.Create();
		tmpVector2 = Vector.Create();
		tmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		tmpRotator = Rotator.Create();
		WaterTraceInternal = null;
		GroundTraceInternal = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SetActorRotationWithPriority(int entityId, FRotator value, bool sweep = false, string context = "unknown")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.SetActorRotationWithPriority(value, "BlueprintAPI." + context, ESetRotationPriority.Movement, clearMeshRotationBuffer: true, sweep) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SetActorLocationWithContext(int entityId, FVectorDouble location, bool sweep = false, string context = "unknown")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.SetActorLocation(location, "BlueprintAPI." + context, sweep) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetActorLocationAndRotationWithContext(int entityId, FVectorDouble location, FRotator rotation, bool sweep = false, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.SetActorLocationAndRotation(location, rotation, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SetActorRotationWithContext(int entityId, FRotator rotation, bool sweep, string context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.SetActorRotation(rotation, "BlueprintAPI." + context, sweep) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddActorWorldOffsetWithContext(int entityId, FVectorDouble offset, bool sweep = true, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.AddActorWorldOffset(offset, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddActorWorldOffsetWithContextAndReset(int entityId, FVectorDouble offset, bool sweep = true, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.AddActorWorldOffsetWithReset(offset, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddActorLocalOffsetWithContext(int entityId, FVectorDouble offset, bool sweep = true, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.AddActorLocalOffset(offset, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddActorWorldRotationWithContext(int entityId, FRotator rotation, bool sweep = false, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.AddActorWorldRotation(rotation, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddActorLocalRotationWithContext(int entityId, FRotator rotation, bool sweep = false, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.AddActorLocalRotation(rotation, "BlueprintAPI." + context, sweep);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ActorTeleportToWithContext(int entityId, FVectorDouble location, FRotator rotation, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId)?.TeleportTo(location, rotation, "BlueprintAPI." + context);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool SetActorLookAtWithContext(int entityId, FVectorDouble targetPoint, string context)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId);
		if (component == null)
		{
			return false;
		}
		tmpVector.FromUeVector(ref targetPoint);
		tmpVector.SubtractionEqual(component.ActorLocationProxy);
		MathUtils.Instance.LookRotationUpFirst(tmpVector, component.MoveComp?.GravityUp ?? Vector.UpVectorProxy, (object)tmpQuat);
		tmpQuat.Rotator(tmpRotator);
		return component.SetActorRotation(tmpRotator.ToUeRotator(), "BlueprintAPI." + context + ".LookAt", sweep: false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ActorKuroMoveAlongFloorWithContext(int entityId, FVector velocity, float deltaSeconds, string context = "unknown")
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.KuroMoveAlongFloor(velocity, deltaSeconds, "BlueprintAPI." + context);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetInputDirect(int entityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.InputDirect ?? Vector.ZeroVectorDouble;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetInputDirect(int entityId, FVectorDouble direct)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.Create((IVector)(object)direct)));
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FRotator GetInputRotator(int entityId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null)
		{
			return Rotator.ZeroRotator;
		}
		return component.InputRotatorProxy.ToUeRotator();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetInputRotator(int entityId, FRotator rotator)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId)?.SetInputRotator((IRotator)(object)rotator);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetCharacterHidden(int entityId, bool isHidden, UObject callObject, string reason)
	{
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "调用SetCharacterHidden失败，因为callObject为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CreatureController.Instance.SetActorVisible(val, !isHidden, !isHidden, !isHidden, reason2, sync: true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetHiddenMovementMode(int entityId, bool isHidden)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetHiddenMovementMode(isHidden);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CanResponseInput(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.CanResponseInput() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CanJumpPress(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.CanJumpPress() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CanWalkPress(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.CanWalkPress() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetHeightAboveGround(int entityId, float detectedHeight = 500f)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.GetHeightAboveGround(Math.Max(500f, detectedHeight)) ?? EntitySystem.Instance.GetComponent<VehicleMoveComponent>(entityId)?.GetHeightAboveGround(Math.Max(500f, detectedHeight)) ?? detectedHeight;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVector GetAcceleration(int entityId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component == null)
		{
			return new FVector();
		}
		return component.Acceleration.ToUeVectorOld();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetAimYawRate(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.AimYawRate ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static SMovementSetting_State GetMovementData(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.MovementData ?? new SMovementSetting_State();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SmoothCharacterRotation(int entityId, FRotator target, float speed, string context)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SmoothCharacterRotation((IRotator)(object)target, speed, Time.Instance.DeltaTimeSeconds, clearMeshRotationBuffer: false, context);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasMoveInput(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.HasMoveInput ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasMoveInputOrTickIntervalAndModelBuffer(int entityId)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && component.HasMoveInput)
		{
			return true;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || val.GetTickInterval() <= 1)
		{
			return false;
		}
		return EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.HasLocationModelBuffer() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasRotatorInput(int entityId)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		return GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(component) > 10f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsMoving(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.IsMoving ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsJump(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.IsJump ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetSpeed(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.Speed ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetGroundedTime(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.GroundedTimeUe ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsFallingIntoWater(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.IsFallingIntoWater ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetForceSpeed(int entityId, FVectorDouble speed)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null)
		{
			component.SetForceSpeed((IVector)(object)speed);
		}
		else
		{
			EntitySystem.Instance.GetComponent<VehicleMoveComponent>(entityId)?.SetForceSpeed((IVector)(object)speed);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAddMove(int entityId, UMeshComponent mesh, FVectorDouble speed, float timeLength, UCurveFloat curve)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetAddMoveWithMesh(mesh, speed, timeLength, curve);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StopAddMove(int entityId, UMeshComponent mesh)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.StopAddMoveWithMesh(mesh);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FHitResult FixActorLocation(int entityId, FVectorDouble target, float offset)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		FHitResult val = new FHitResult();
		if (component != null && ((EntityComponent)component).Valid)
		{
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			commonTempVector.FromUeVector(ref target);
			(bool, Vector) tuple = component.FixActorLocation(offset, showLog: true, commonTempVector, "TsMoveBlueprintFunctionLibrary.FixActorLocation");
			if (tuple.Item1)
			{
				val.bBlockingHit = true;
				val.Location = new FVector_NetQuantize((float)tuple.Item2.X, (float)tuple.Item2.Y, (float)tuple.Item2.Z);
				return val;
			}
		}
		val.bBlockingHit = false;
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StopAllAddMove(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.StopAllAddMove();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAddMoveWorld(int entityId, UMeshComponent mesh, FVectorDouble speed, float timeLength, UCurveFloat curve)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetAddMoveWorldWithMesh(mesh, speed, timeLength, curve);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAddMoveWorldSpeed(int entityId, UMeshComponent mesh, FVectorDouble speed)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetAddMoveWorldSpeedWithMesh(mesh, speed);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAddMoveOffset(int entityId, FVectorDouble offset)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetAddMoveOffset(offset);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAddMoveRotation(int entityId, FRotator rotation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetAddMoveRotation(rotation);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEnterWaterState(int entityId, bool isEnter)
	{
		EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId)?.SetEnterWaterState(isEnter);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AkiClient.Game.Aki.Character.BaseCharacter.SClimbState GetClimbState(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.GetClimbState() ?? default(AkiClient.Game.Aki.Character.BaseCharacter.SClimbState);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetClimbRadius(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.GetClimbRadius() ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static AkiClient.Game.Aki.Character.BaseCharacter.SClimbInfo GetClimbInfo(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.GetClimbInfo() ?? default(AkiClient.Game.Aki.Character.BaseCharacter.SClimbInfo);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void KickExitCheck(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.KickExitCheck();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool CanClimbPress(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.CanClimbPress() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void OnEnterClimb(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.OnEnterClimb();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void OnExitClimb(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.OnExitClimb();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DealClimbUpStart(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.DealClimbUpStart();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void FinishClimbDown(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.FinishClimbDown();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DealClimbUpFinish(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.DealClimbUpFinish();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetClimbState(int entityId, EClimbState climbState)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.SetClimbState(climbState);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetEnterClimbType(int entityId, EEnterClimb enterType)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.SetEnterClimbType(enterType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetExitClimbType(int entityId, EExitClimb exitType)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.SetExitClimbType(exitType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetSwimLocation(int entityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId)?.GetSwimLocation() ?? new FVectorDouble();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetWaterLocation(int entityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId)?.GetWaterLocation() ?? new FVectorDouble();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetWaterVolume(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId)?.GetWaterVolume() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetClimbOnWallAngle(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.GetOnWallAngle() ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetUseDebugMovementSetting(int entityId, bool newSelect)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetUseDebugMovementSetting(newSelect);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDebugMovementSetting(int entityId, SMovementSetting newSetting)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetDebugMovementSetting(newSetting);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetLockedRotation(int entityId, bool lockedRotation)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetLockedRotation(lockedRotation);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetLockedRotation(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.LockedRotation ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetFallingHorizontalMaxSpeed(int entityId, float speed)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.SetFallingHorizontalMaxSpeed(speed);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ClearFallingHorizontalMaxSpeed(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.ClearFallingHorizontalMaxSpeed();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool DetectClimbWithDirect(int entityId, bool bSprintEnter, FVectorDouble direct)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.DetectClimbWithDirect(bSprintEnter, direct) ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TurnToTarget(int entityId, AActor target, float speed)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component != null && target is TsBaseCharacter)
		{
			EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId)?.MontageManager.StopMontage(new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0f
			});
			Vector actorLocationProxy = component.ActorLocationProxy;
			Vector actorLocationProxy2 = ((TsBaseCharacter)(object)target).CharacterActorComponent.ActorLocationProxy;
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			actorLocationProxy2.Subtraction(actorLocationProxy, commonTempVector);
			Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
			BaseMoveComponent component2 = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
			commonTempVector.ToOrientationRotator((IRotator)(object)commonTempRotator);
			component2?.SmoothCharacterRotation((IRotator)(object)commonTempRotator, speed, Time.Instance.DeltaTimeSeconds);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static EMovementDirection GetMonsterMoveDirection(int entityId)
	{
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null)
		{
			return EMovementDirection.停;
		}
		if (component.InputDirectProxy.IsNearlyZero(9.999999747378752E-05))
		{
			return EMovementDirection.停;
		}
		component.ActorQuatProxy.Inverse(tmpQuat);
		tmpQuat.RotateVector(component.InputDirectProxy, tmpVector);
		if (Math.Abs(tmpVector.X) > Math.Abs(tmpVector.Y))
		{
			if (!(tmpVector.X > 0.0))
			{
				return EMovementDirection.后;
			}
			return EMovementDirection.前;
		}
		if (!(tmpVector.Y > 0.0))
		{
			return EMovementDirection.左;
		}
		return EMovementDirection.右;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetRoleBody(int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		CreatureDataComponent creatureData = component.CreatureData;
		if (creatureData != null && (int)creatureData.GetEntityType() == 0)
		{
			RoleInfo value = component.CreatureData.GetRoleConfig().Value;
			return value.RoleBody;
		}
		return "";
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetRacingRightSpeed(int entityId)
	{
		return EntitySystem.Instance.GetComponent<CharacterSplineMoveComponent>(entityId)?.LastRightSpeed ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetPendulumData(int entityId, float addVelocityX, float addVelocityY, float addVelocityZ, float forwardLossPercentage, float lossPercentage, float gravity, float friction, float deceleration, float accelerator, float maxSpeed, float maxFallingSpeed)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SetPendulumData(addVelocityX, addVelocityY, addVelocityZ, forwardLossPercentage, lossPercentage, gravity, friction, deceleration, accelerator, maxSpeed, maxFallingSpeed);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void Reset(int entityId)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.Reset();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetGrabPoint(int entityId, FVectorDouble point)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.GrabPoint = point;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble GetGrabPoint(int entityId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return new FVectorDouble();
		}
		return component.GrabPoint;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetHooked(int entityId, bool isHooked)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.Hooked = isHooked;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool GetHooked(int entityId)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		return component.Hooked;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetSocketName(int entityId, string socketName)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.SocketName = socketName;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetRopeForce(int entityId, float ropeForce)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.RopeForce = ropeForce;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetRopeForce(int entityId)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return 0f;
		}
		return (float)component.RopeForce;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDistanceRopeToActor(int entityId, float ropeForce)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.DistanceRopeToActor = ropeForce;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetDistanceRopeToActor(int entityId)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return 0f;
		}
		return (float)component.DistanceRopeToActor;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetAirControl(int entityId, float airControl)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.AirControl = airControl;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetAirControl(int entityId)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return 0f;
		}
		return component.AirControl;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetUpLength(int entityId, float length)
	{
		CharacterPendulumComponent component = EntitySystem.Instance.GetComponent<CharacterPendulumComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.UpLength = length;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetCanMoveFromInput(int entityId, bool canMove)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.CanMoveFromInput = canMove;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoMove(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				animLogicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
			Rotator inputRotatorProxy = component2.InputRotatorProxy;
			if (!animLogicParamsSetter.InputRotator.Equals(inputRotatorProxy, 0.0001f))
			{
				animLogicParamsSetter.InputRotator.DeepCopy(inputRotatorProxy);
				animLogicParams.InputRotatorRef = inputRotatorProxy.ToUeRotator();
			}
		}
		BaseMoveComponent component3 = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			Vector acceleration = component3.Acceleration;
			if (!animLogicParamsSetter.Acceleration.Equals(acceleration, 9.999999747378752E-05))
			{
				animLogicParamsSetter.Acceleration.DeepCopy(acceleration);
				animLogicParams.AccelerationRef = acceleration.ToUeVectorOld();
			}
			bool isMoving = component3.IsMoving;
			if (animLogicParamsSetter.IsMoving != isMoving)
			{
				animLogicParamsSetter.IsMoving = isMoving;
				animLogicParams.IsMovingRef = isMoving;
			}
			bool hasMoveInput = component3.HasMoveInput;
			if (animLogicParamsSetter.HasMoveInput != hasMoveInput)
			{
				animLogicParamsSetter.HasMoveInput = hasMoveInput;
				animLogicParams.HasMoveInputRef = hasMoveInput;
			}
			float speed = component3.Speed;
			if (animLogicParamsSetter.Speed != speed)
			{
				animLogicParamsSetter.Speed = speed;
				animLogicParams.SpeedRef = speed;
			}
			bool isJump = component3.IsJump;
			if (animLogicParamsSetter.IsJump != isJump)
			{
				animLogicParamsSetter.IsJump = isJump;
				animLogicParams.IsJumpRef = isJump;
			}
			float groundedTimeUe = component3.GroundedTimeUe;
			if (animLogicParamsSetter.GroundedTime != groundedTimeUe)
			{
				animLogicParamsSetter.GroundedTime = groundedTimeUe;
				animLogicParams.GroundedTimeRef = groundedTimeUe;
			}
			bool isFallingIntoWater = component3.IsFallingIntoWater;
			if (animLogicParamsSetter.IsFallingIntoWater != isFallingIntoWater)
			{
				animLogicParamsSetter.IsFallingIntoWater = isFallingIntoWater;
				animLogicParams.IsFallingIntoWaterRef = isFallingIntoWater;
			}
			float jumpUpRate = component3.JumpUpRate;
			if (animLogicParamsSetter.JumpUpRate != jumpUpRate)
			{
				animLogicParamsSetter.JumpUpRate = jumpUpRate;
				animLogicParams.JumpUpRateRef = jumpUpRate;
			}
		}
		CharacterClimbComponent component4 = EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId);
		if (component4 != null && ((EntityComponent)component4).Valid)
		{
			CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbInfo tsClimbInfo = component4.GetTsClimbInfo();
			if (!animLogicParamsSetter.ClimbInfo.Equals(tsClimbInfo))
			{
				animLogicParamsSetter.ClimbInfo.DeepCopy(tsClimbInfo);
				animLogicParams.ClimbInfoRef = component4.GetClimbInfo();
			}
			CSharpScript.Game.NewWorld.Character.Common.Component.Move.SClimbState tsClimbState = component4.GetTsClimbState();
			if (!animLogicParamsSetter.ClimbState.Equals(tsClimbState))
			{
				animLogicParamsSetter.ClimbState.DeepCopy(tsClimbState);
				animLogicParams.ClimbStateRef = component4.GetClimbState();
			}
			float climbRadius = component4.GetClimbRadius();
			if (animLogicParamsSetter.ClimbRadius != climbRadius)
			{
				animLogicParamsSetter.ClimbRadius = climbRadius;
				animLogicParams.ClimbRadiusRef = climbRadius;
			}
			float onWallAngle = component4.GetOnWallAngle();
			if (animLogicParamsSetter.ClimbOnWallAngle != onWallAngle)
			{
				animLogicParamsSetter.ClimbOnWallAngle = onWallAngle;
				animLogicParams.ClimbOnWallAngleRef = onWallAngle;
			}
		}
		CharacterSwimComponent component5 = EntitySystem.Instance.GetComponent<CharacterSwimComponent>(entityId);
		if (component5 != null && ((EntityComponent)component5).Valid)
		{
			float sprintSwimOffset = component5.SprintSwimOffset;
			if (animLogicParamsSetter.SprintSwimOffset != sprintSwimOffset)
			{
				animLogicParamsSetter.SprintSwimOffset = sprintSwimOffset;
				animLogicParams.SprintSwimOffsetRef = sprintSwimOffset;
			}
			float sprintSwimOffsetLerpSpeed = component5.SprintSwimOffsetLerpSpeed;
			if (animLogicParamsSetter.SprintSwimOffsetLerpSpeed != sprintSwimOffsetLerpSpeed)
			{
				animLogicParamsSetter.SprintSwimOffsetLerpSpeed = sprintSwimOffsetLerpSpeed;
				animLogicParams.SprintSwimOffsetLerpSpeedRef = sprintSwimOffsetLerpSpeed;
			}
		}
		CharacterSlideComponent component6 = EntitySystem.Instance.GetComponent<CharacterSlideComponent>(entityId);
		if (component6 != null && ((EntityComponent)component6).Valid)
		{
			Vector slideForward = component6.SlideForward;
			if (!animLogicParamsSetter.SlideForward.Equals(slideForward, 9.999999747378752E-05))
			{
				animLogicParamsSetter.SlideForward.DeepCopy(slideForward);
				animLogicParams.SlideForwardRef = slideForward.ToUeVectorOld();
			}
			bool slideSwitchThisFrame = component6.SlideSwitchThisFrame;
			if (animLogicParamsSetter.SlideSwitchThisFrame != slideSwitchThisFrame)
			{
				animLogicParamsSetter.SlideSwitchThisFrame = slideSwitchThisFrame;
				animLogicParams.SlideSwitchThisFrameRef = slideSwitchThisFrame;
			}
			bool standMode = component6.StandMode;
			if (animLogicParamsSetter.SlideStandMode != standMode)
			{
				animLogicParamsSetter.SlideStandMode = standMode;
				animLogicParams.SlideStandModeRef = standMode;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoMoveMonster(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				animLogicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
		}
		BaseMoveComponent component3 = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			bool isMoving = component3.IsMoving;
			if (animLogicParamsSetter.IsMoving != isMoving)
			{
				animLogicParamsSetter.IsMoving = isMoving;
				animLogicParams.IsMovingRef = isMoving;
			}
			bool hasMoveInput = component3.HasMoveInput;
			if (animLogicParamsSetter.HasMoveInput != hasMoveInput)
			{
				animLogicParamsSetter.HasMoveInput = hasMoveInput;
				animLogicParams.HasMoveInputRef = hasMoveInput;
			}
		}
		Rotator extraBlendSpaceFacingRotation = component.GetExtraBlendSpaceFacingRotation();
		if (!animLogicParamsSetter.ExtraFaceBSRotator.Equals(extraBlendSpaceFacingRotation, 0.0001f))
		{
			animLogicParamsSetter.ExtraFaceBSRotator.DeepCopy(extraBlendSpaceFacingRotation);
			animLogicParams.ExtraFaceBSRotator = extraBlendSpaceFacingRotation.ToUeRotator();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void UpdateAnimInfoMoveRoleNpc(int entityId, BP_ABPLogicParams_C animLogicParams)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		AnimLogicParamsSetter animLogicParamsSetter = component.AnimLogicParamsSetter;
		CharacterActorComponent component2 = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			Vector inputDirectProxy = component2.InputDirectProxy;
			if (!animLogicParamsSetter.InputDirect.Equals(inputDirectProxy, 9.999999747378752E-05))
			{
				animLogicParamsSetter.InputDirect.DeepCopy(inputDirectProxy);
				animLogicParams.InputDirectRef = inputDirectProxy.ToUeVectorOld();
			}
		}
		BaseMoveComponent component3 = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component3 != null && ((EntityComponent)component3).Valid)
		{
			Vector acceleration = component3.Acceleration;
			if (!animLogicParamsSetter.Acceleration.Equals(acceleration, 9.999999747378752E-05))
			{
				animLogicParamsSetter.Acceleration.DeepCopy(acceleration);
				animLogicParams.AccelerationRef = acceleration.ToUeVectorOld();
			}
			bool isMoving = component3.IsMoving;
			if (animLogicParamsSetter.IsMoving != isMoving)
			{
				animLogicParamsSetter.IsMoving = isMoving;
				animLogicParams.IsMovingRef = isMoving;
			}
			bool hasMoveInput = component3.HasMoveInput;
			if (animLogicParamsSetter.HasMoveInput != hasMoveInput)
			{
				animLogicParamsSetter.HasMoveInput = hasMoveInput;
				animLogicParams.HasMoveInputRef = hasMoveInput;
			}
			float speed = component3.Speed;
			if (animLogicParamsSetter.Speed != speed)
			{
				animLogicParamsSetter.Speed = speed;
				animLogicParams.SpeedRef = speed;
			}
			bool isRegionMoveMode = component3.IsRegionMoveMode;
			if (animLogicParamsSetter.IsRegionMoveMode != isRegionMoveMode)
			{
				animLogicParamsSetter.IsRegionMoveMode = isRegionMoveMode;
				animLogicParams.IsRegionMoveModeRef = isRegionMoveMode;
			}
		}
		CharacterDriveVehicleComponent component4 = EntitySystem.Instance.GetComponent<CharacterDriveVehicleComponent>(entityId);
		if (component4 != null && ((EntityComponent)component4).Valid)
		{
			bool isDriver = component4.IsDriver;
			if (animLogicParamsSetter.IsDriver != isDriver)
			{
				animLogicParamsSetter.IsDriver = isDriver;
				animLogicParams.IsDriver = isDriver;
			}
			bool isOnVehicle = component4.IsOnVehicle;
			if (animLogicParamsSetter.IsOnVehicle != isOnVehicle)
			{
				animLogicParamsSetter.IsOnVehicle = isOnVehicle;
				animLogicParams.IsOnVehicle = isOnVehicle;
			}
			bool isOnVehicleWithOther = component4.IsOnVehicleWithOther;
			if (animLogicParamsSetter.IsOnVehicleWithOther != isOnVehicleWithOther)
			{
				animLogicParamsSetter.IsOnVehicleWithOther = isOnVehicleWithOther;
				animLogicParams.IsOnVehicleWithOther = isOnVehicleWithOther;
			}
			int vehicleTypeInt = (int)component4.VehicleTypeInt;
			if (animLogicParamsSetter.VehicleType != vehicleTypeInt)
			{
				animLogicParamsSetter.VehicleType = vehicleTypeInt;
				animLogicParams.VehicleType = vehicleTypeInt;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TurnOnAutomaticFlightMode(int entityId, ICM_AutomaticFlight_DataBase_C dataAsset)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.TurnOnAutomaticFlightMode(dataAsset);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TurnOffAutomaticFlightMode(int entityId)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.TurnOffAutomaticFlightMode();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TurnOnCameraDrivenAutoFlightMode(int entityId, BP_CameraDrivenAutoFlightData_C dataAsset)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.TurnOnCameraDrivenAutoFlightMode(dataAsset);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TurnOffCameraDrivenAutoFlightMode(int entityId)
	{
		CharacterInputComponent component = EntitySystem.Instance.GetComponent<CharacterInputComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.TurnOffCameraDrivenAutoFlightMode();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVectorDouble SimpleSwim(int entityId, float deltaSeconds, float detectedHeight, FVectorDouble currentSpeed)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return Vector.ZeroVectorDouble;
		}
		float num = MathUtils.Instance.Clamp(deltaSeconds, 0f, 0.15f);
		UTraceLineElement waterTrace = WaterTrace;
		((UTraceBaseElement)waterTrace).WorldContextObject = (UObject)(object)component.Actor;
		component.ActorUpProxy.Multiply((double)detectedHeight, tmpVector);
		tmpVector.AdditionEqual(component.ActorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)waterTrace, (IVector)(object)tmpVector);
		component.ActorUpProxy.Multiply((double)(0f - component.ScaledHalfHeight), tmpVector);
		tmpVector.AdditionEqual(component.ActorLocationProxy);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)waterTrace, (IVector)(object)tmpVector);
		float num2 = 0f;
		if (TraceElementCommon.Instance.LineTrace(waterTrace, "SimpleSwim"))
		{
			UTraceLineElement groundTrace = GroundTrace;
			((UTraceBaseElement)groundTrace).WorldContextObject = (UObject)(object)component.Actor;
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)waterTrace).HitResult, 0, (IVector)(object)tmpVector);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)groundTrace, (IVector)(object)tmpVector);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)groundTrace, (IVector)(object)component.ActorLocationProxy);
			if (!TraceElementCommon.Instance.LineTrace(groundTrace, "SimpleSwim_Ground"))
			{
				tmpVector.SubtractionEqual(component.ActorLocationProxy);
				num2 = (float)MathUtils.Instance.Clamp(tmpVector.DotProduct(component.ActorUpProxy) / (double)component.ScaledHalfHeight * 0.5 + 0.5, 0.0, 1.0);
			}
		}
		else
		{
			UTraceLineElement groundTrace2 = GroundTrace;
			((UTraceBaseElement)groundTrace2).WorldContextObject = (UObject)(object)component.Actor;
			component.ActorUpProxy.Multiply((double)(0f - component.ScaledHalfHeight - 2f), tmpVector);
			tmpVector.AdditionEqual(component.ActorLocationProxy);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)groundTrace2, (IVector)(object)component.ActorLocationProxy);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)groundTrace2, (IVector)(object)tmpVector);
			if (TraceElementCommon.Instance.LineTrace(groundTrace2, "SimpleSwim_Ground"))
			{
				return Vector.ZeroVectorDouble;
			}
		}
		BaseMoveComponent component2 = ((EntityComponent)component).Entity.GetComponent<BaseMoveComponent>();
		tmpVector.FromUeVector(ref currentSpeed);
		double znInGravityForActor;
		double num3 = (znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(component, tmpVector));
		znInGravityForActor = ((component2 == null || !((EntityComponent)component2).Valid) ? (znInGravityForActor + (double)(1960f * num) * (1.0 - (double)num2 * 1.4)) : (znInGravityForActor + (double)(((UMovementComponent)component2.CharacterMovement).GetGravityZ() * num) * (1.0 - (double)num2 * 1.4)));
		znInGravityForActor *= (double)(float)Math.Pow(0.05999999865889549, num);
		double num4 = (num3 + znInGravityForActor) / 2.0 * (double)num;
		num4 = MathUtils.Instance.Clamp(num4, (double)((num2 - 1f) * 2f * component.ScaledHalfHeight), (double)(num2 * 2f * component.ScaledHalfHeight));
		tmpVector.Reset();
		GravityUtils.Instance.AddZnInGravityForActor(component, tmpVector, num4);
		if (component2 != null && ((EntityComponent)component2).Valid)
		{
			component2.MoveCharacter(tmpVector, num, "SimpleSwim");
		}
		else
		{
			component.AddActorWorldOffset(tmpVector.ToUeVector(false), "SimpleSwim");
		}
		tmpVector2.Reset();
		GravityUtils.Instance.AddZnInGravityForActor(component, tmpVector2, znInGravityForActor);
		return tmpVector2.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterRoll(int entityId, float targetSpeed, float friction, float accelOnGround, float gravity, float stepUpHeight, float maxSpeed)
	{
		EntitySystem.Instance.GetComponent<CharacterRollComponent>(entityId)?.EnterRoll(targetSpeed, friction, accelOnGround, gravity, stepUpHeight, maxSpeed);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeaveRoll(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterRollComponent>(entityId)?.LeaveRoll();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool EnterKite(int entityId)
	{
		CharacterKiteComponent component = EntitySystem.Instance.GetComponent<CharacterKiteComponent>(entityId);
		BaseSceneInteractComponent component2 = EntitySystem.Instance.GetComponent<BaseSceneInteractComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid && component2 != null && ((EntityComponent)component2).Valid)
		{
			return component.EnterKite(component2.GetCurrentTarget());
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static FVeloctiyBlend LerpVelocityBlend(FVeloctiyBlend outVeloctiyBlend, FVeloctiyBlend to, float alpha)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		outVeloctiyBlend.Forward = MathUtils.Instance.Lerp(outVeloctiyBlend.Forward, to.Forward, alpha);
		outVeloctiyBlend.Backward = MathUtils.Instance.Lerp(outVeloctiyBlend.Backward, to.Backward, alpha);
		outVeloctiyBlend.Left = MathUtils.Instance.Lerp(outVeloctiyBlend.Left, to.Left, alpha);
		outVeloctiyBlend.Right = MathUtils.Instance.Lerp(outVeloctiyBlend.Right, to.Right, alpha);
		float num = 1f / (outVeloctiyBlend.Forward + outVeloctiyBlend.Backward + outVeloctiyBlend.Left + outVeloctiyBlend.Right);
		if (num < 1f)
		{
			outVeloctiyBlend.Forward *= num;
			outVeloctiyBlend.Backward *= num;
			outVeloctiyBlend.Left *= num;
			outVeloctiyBlend.Right *= num;
		}
		return outVeloctiyBlend;
	}

	private static void MoveCharacterDetectFloor(CharacterActorComponent actor, Vector loc)
	{
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actor.Owner;
		actorTrace.Radius = actor.ScaledRadius;
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		tmpVector.DeepCopy(loc);
		tmpVector.AdditionEqual(actor.ActorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpVector);
		GravityUtils.Instance.AddZnInGravityForActor(actor, tmpVector, 0f - actor.ScaledHalfHeight);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpVector);
		string text = "MoveCharacterDetectFloor";
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)actor.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, text, text))
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)loc);
			GravityUtils.Instance.AddZnInGravityForActor(actor, loc, actor.ScaledHalfHeight);
			loc.SubtractionEqual(actor.ActorLocationProxy);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool MoveCharacter(int entityId, FVectorDouble targetLocation, float speed, int arriveDist)
	{
		CharacterMoveComponent component = EntitySystem.Instance.GetComponent<CharacterMoveComponent>(entityId);
		if (component?.ActorComp == null)
		{
			return true;
		}
		MathUtils.Instance.CommonTempVector.DeepCopy(ref targetLocation);
		MathUtils.Instance.CommonTempVector.SubtractionEqual(component.ActorComp.ActorLocationProxy);
		float num = speed * Time.Instance.DeltaTimeSeconds;
		double num2 = Math.Max(0.0, MathUtils.Instance.CommonTempVector.Size() - (double)arriveDist);
		MathUtils.Instance.CommonTempVector.Normalize(9.99999993922529E-09);
		if (num2 > (double)num)
		{
			MathUtils.Instance.CommonTempVector.MultiplyEqual((double)num);
			MoveCharacterDetectFloor(component.ActorComp, MathUtils.Instance.CommonTempVector);
			component?.MoveCharacter(MathUtils.Instance.CommonTempVector, Time.Instance.DeltaTimeSeconds, "TsMoveBlueprintFunctionLibrary.MoveCharacter");
			return false;
		}
		if (num2 > 0.0)
		{
			MathUtils.Instance.CommonTempVector.MultiplyEqual(num2);
			MoveCharacterDetectFloor(component.ActorComp, MathUtils.Instance.CommonTempVector);
			component?.MoveCharacter(MathUtils.Instance.CommonTempVector, Time.Instance.DeltaTimeSeconds, "TsMoveBlueprintFunctionLibrary.MoveCharacter");
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void StartAssistedWalk(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.MoveController.StartAssistedWalk();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterAssistedWalkIdle(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.MoveController.EnterAssistedWalkIdle();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnterAssistedWalking(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.MoveController.EnterAssistedWalking();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeftAssistedWalking(int entityId)
	{
		EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId)?.MoveController.LeftAssistedWalking();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeftStartSwing(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterSwingComponent>(entityId)?.LeftStartSwing();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeftLoopSwing(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterSwingComponent>(entityId)?.LeftLoopSwing();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void LeftEndSwing(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterSwingComponent>(entityId)?.LeftEndSwing();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void ResetClimbConfig(int entityId, string key)
	{
		EntitySystem.Instance.GetComponent<CharacterClimbComponent>(entityId)?.ResetClimbObjectConfig(key);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		WaterTraceInternal = null;
		GroundTraceInternal = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void EnableGoThrough(int entityId, int goThroughPriority)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && component.CharacterMovement != null)
		{
			component.CharacterMovement.GoThroughLower = true;
			if (goThroughPriority >= 0)
			{
				component.CharacterMovement.GoThroughPriority = goThroughPriority;
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void DisableGoThrough(int entityId)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && component.CharacterMovement != null)
		{
			component.CharacterMovement.GoThroughLower = false;
			component.ResetHitPriorityAndGoThrough();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AnimTurnStart(int entityId)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.StartCacheRootMotionRotationSpeedBlend();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AnimTurnFinish(int entityId, bool isGoingMove)
	{
		BaseMoveComponent component = EntitySystem.Instance.GetComponent<BaseMoveComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			_ = (component.RootMotionAfterTickId != -1) | isGoingMove;
			component.FinishCacheRootMotionRotationSpeedBlend(isGoingMove);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UKuroCustomMovementFlowerFlying? GetCustomMovementFlowerFlying(int entityId)
	{
		CharacterFlowerFlyingComponent component = EntitySystem.Instance.GetComponent<CharacterFlowerFlyingComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		return component.FlowerFlyingExtension;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UKuroCustomMovementExtension? GetCustomMovementExtension(int entityId, int customMovementMode)
	{
		CharacterMoveComponent component = EntitySystem.Instance.GetComponent<CharacterMoveComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid || component.CharacterMovement == null)
		{
			return null;
		}
		return component.CharacterMovement.KuroGetCustomMovementExtension((byte)customMovementMode);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsMoveBlueprintFunctionLibrary.TsMoveBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsMoveBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsMoveBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsMoveBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SetActorRotationWithPriority_Implementation(__SetActorRotationWithPriority_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		__Params->__Result = SetActorRotationWithPriority(__Params->entityId, __Params->value, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_SetActorLocationWithContext_Implementation(__SetActorLocationWithContext_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		__Params->__Result = SetActorLocationWithContext(__Params->entityId, __Params->location, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_SetActorLocationAndRotationWithContext_Implementation(__SetActorLocationAndRotationWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		SetActorLocationAndRotationWithContext(__Params->entityId, __Params->location, __Params->rotation, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_SetActorRotationWithContext_Implementation(__SetActorRotationWithContext_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		__Params->__Result = SetActorRotationWithContext(__Params->entityId, __Params->rotation, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_AddActorWorldOffsetWithContext_Implementation(__AddActorWorldOffsetWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		AddActorWorldOffsetWithContext(__Params->entityId, __Params->offset, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_AddActorWorldOffsetWithContextAndReset_Implementation(__AddActorWorldOffsetWithContextAndReset_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		AddActorWorldOffsetWithContextAndReset(__Params->entityId, __Params->offset, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_AddActorLocalOffsetWithContext_Implementation(__AddActorLocalOffsetWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		AddActorLocalOffsetWithContext(__Params->entityId, __Params->offset, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_AddActorWorldRotationWithContext_Implementation(__AddActorWorldRotationWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		AddActorWorldRotationWithContext(__Params->entityId, __Params->rotation, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_AddActorLocalRotationWithContext_Implementation(__AddActorLocalRotationWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		AddActorLocalRotationWithContext(__Params->entityId, __Params->rotation, __Params->sweep, context);
	}

	protected unsafe static void __CPPCALL_ActorTeleportToWithContext_Implementation(__ActorTeleportToWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		ActorTeleportToWithContext(__Params->entityId, __Params->location, __Params->rotation, context);
	}

	protected unsafe static void __CPPCALL_SetActorLookAtWithContext_Implementation(__SetActorLookAtWithContext_FunctionParams* __Params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		__Params->__Result = SetActorLookAtWithContext(__Params->entityId, __Params->targetPoint, context);
	}

	protected unsafe static void __CPPCALL_ActorKuroMoveAlongFloorWithContext_Implementation(__ActorKuroMoveAlongFloorWithContext_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		ActorKuroMoveAlongFloorWithContext(__Params->entityId, __Params->velocity, __Params->deltaSeconds, context);
	}

	protected unsafe static void __CPPCALL_GetInputDirect_Implementation(__GetInputDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetInputDirect(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SetInputDirect_Implementation(__SetInputDirect_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetInputDirect(__Params->entityId, __Params->direct);
	}

	protected unsafe static void __CPPCALL_GetInputRotator_Implementation(__GetInputRotator_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetInputRotator(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SetInputRotator_Implementation(__SetInputRotator_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetInputRotator(__Params->entityId, __Params->rotator);
	}

	protected unsafe static void __CPPCALL_SetCharacterHidden_Implementation(__SetCharacterHidden_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string reason = FString.ToString((void*)(&__Params->reason));
		SetCharacterHidden(__Params->entityId, __Params->isHidden, orCreateUObjectByNativePointer, reason);
	}

	protected unsafe static void __CPPCALL_SetHiddenMovementMode_Implementation(__SetHiddenMovementMode_FunctionParams* __Params)
	{
		SetHiddenMovementMode(__Params->entityId, __Params->isHidden);
	}

	protected unsafe static void __CPPCALL_CanResponseInput_Implementation(__CanResponseInput_FunctionParams* __Params)
	{
		__Params->__Result = CanResponseInput(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CanJumpPress_Implementation(__CanJumpPress_FunctionParams* __Params)
	{
		__Params->__Result = CanJumpPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CanWalkPress_Implementation(__CanWalkPress_FunctionParams* __Params)
	{
		__Params->__Result = CanWalkPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetHeightAboveGround_Implementation(__GetHeightAboveGround_FunctionParams* __Params)
	{
		__Params->__Result = GetHeightAboveGround(__Params->entityId, __Params->detectedHeight);
	}

	protected unsafe static void __CPPCALL_GetAcceleration_Implementation(__GetAcceleration_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetAcceleration(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetAimYawRate_Implementation(__GetAimYawRate_FunctionParams* __Params)
	{
		__Params->__Result = GetAimYawRate(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetMovementData_Implementation(__GetMovementData_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = SMovementSetting_State.StaticStruct();
		byte* num = &__Params->__Result;
		SMovementSetting_State movementData = GetMovementData(__Params->entityId);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (movementData != null) ? ((UnrealObject)movementData).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_SmoothCharacterRotation_Implementation(__SmoothCharacterRotation_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		string context = FString.ToString((void*)(&__Params->context));
		SmoothCharacterRotation(__Params->entityId, __Params->target, __Params->speed, context);
	}

	protected unsafe static void __CPPCALL_HasMoveInput_Implementation(__HasMoveInput_FunctionParams* __Params)
	{
		__Params->__Result = HasMoveInput(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_HasMoveInputOrTickIntervalAndModelBuffer_Implementation(__HasMoveInputOrTickIntervalAndModelBuffer_FunctionParams* __Params)
	{
		__Params->__Result = HasMoveInputOrTickIntervalAndModelBuffer(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_HasRotatorInput_Implementation(__HasRotatorInput_FunctionParams* __Params)
	{
		__Params->__Result = HasRotatorInput(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsMoving_Implementation(__IsMoving_FunctionParams* __Params)
	{
		__Params->__Result = IsMoving(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsJump_Implementation(__IsJump_FunctionParams* __Params)
	{
		__Params->__Result = IsJump(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetSpeed_Implementation(__GetSpeed_FunctionParams* __Params)
	{
		__Params->__Result = GetSpeed(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetGroundedTime_Implementation(__GetGroundedTime_FunctionParams* __Params)
	{
		__Params->__Result = GetGroundedTime(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_IsFallingIntoWater_Implementation(__IsFallingIntoWater_FunctionParams* __Params)
	{
		__Params->__Result = IsFallingIntoWater(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetForceSpeed_Implementation(__SetForceSpeed_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetForceSpeed(__Params->entityId, __Params->speed);
	}

	protected unsafe static void __CPPCALL_SetAddMove_Implementation(__SetAddMove_FunctionParams* __Params)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->mesh);
		UCurveFloat orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(__Params->curve);
		SetAddMove(__Params->entityId, orCreateUObjectByNativePointer, __Params->speed, __Params->timeLength, orCreateUObjectByNativePointer2);
	}

	protected unsafe static void __CPPCALL_StopAddMove_Implementation(__StopAddMove_FunctionParams* __Params)
	{
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->mesh);
		StopAddMove(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_FixActorLocation_Implementation(__FixActorLocation_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = FHitResult.StaticStruct();
		byte* num = &__Params->__Result;
		FHitResult val2 = FixActorLocation(__Params->entityId, __Params->target, __Params->offset);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (val2 != null) ? ((UnrealObject)val2).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_StopAllAddMove_Implementation(__StopAllAddMove_FunctionParams* __Params)
	{
		StopAllAddMove(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetAddMoveWorld_Implementation(__SetAddMoveWorld_FunctionParams* __Params)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->mesh);
		UCurveFloat orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(__Params->curve);
		SetAddMoveWorld(__Params->entityId, orCreateUObjectByNativePointer, __Params->speed, __Params->timeLength, orCreateUObjectByNativePointer2);
	}

	protected unsafe static void __CPPCALL_SetAddMoveWorldSpeed_Implementation(__SetAddMoveWorldSpeed_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->mesh);
		SetAddMoveWorldSpeed(__Params->entityId, orCreateUObjectByNativePointer, __Params->speed);
	}

	protected unsafe static void __CPPCALL_SetAddMoveOffset_Implementation(__SetAddMoveOffset_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetAddMoveOffset(__Params->entityId, __Params->offset);
	}

	protected unsafe static void __CPPCALL_SetAddMoveRotation_Implementation(__SetAddMoveRotation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetAddMoveRotation(__Params->entityId, __Params->rotation);
	}

	protected unsafe static void __CPPCALL_SetEnterWaterState_Implementation(__SetEnterWaterState_FunctionParams* __Params)
	{
		SetEnterWaterState(__Params->entityId, __Params->isEnter);
	}

	protected unsafe static void __CPPCALL_GetClimbState_Implementation(__GetClimbState_FunctionParams* __Params)
	{
		Unsafe.Write(&__Params->__Result, GetClimbState(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetClimbRadius_Implementation(__GetClimbRadius_FunctionParams* __Params)
	{
		__Params->__Result = GetClimbRadius(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetClimbInfo_Implementation(__GetClimbInfo_FunctionParams* __Params)
	{
		Unsafe.Write(&__Params->__Result, GetClimbInfo(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_KickExitCheck_Implementation(__KickExitCheck_FunctionParams* __Params)
	{
		KickExitCheck(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_CanClimbPress_Implementation(__CanClimbPress_FunctionParams* __Params)
	{
		__Params->__Result = CanClimbPress(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_OnEnterClimb_Implementation(__OnEnterClimb_FunctionParams* __Params)
	{
		OnEnterClimb(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_OnExitClimb_Implementation(__OnExitClimb_FunctionParams* __Params)
	{
		OnExitClimb(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DealClimbUpStart_Implementation(__DealClimbUpStart_FunctionParams* __Params)
	{
		DealClimbUpStart(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_FinishClimbDown_Implementation(__FinishClimbDown_FunctionParams* __Params)
	{
		FinishClimbDown(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DealClimbUpFinish_Implementation(__DealClimbUpFinish_FunctionParams* __Params)
	{
		DealClimbUpFinish(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetClimbState_Implementation(__SetClimbState_FunctionParams* __Params)
	{
		EClimbState climbState = (EClimbState)__Params->climbState;
		SetClimbState(__Params->entityId, climbState);
	}

	protected unsafe static void __CPPCALL_SetEnterClimbType_Implementation(__SetEnterClimbType_FunctionParams* __Params)
	{
		EEnterClimb enterType = (EEnterClimb)__Params->enterType;
		SetEnterClimbType(__Params->entityId, enterType);
	}

	protected unsafe static void __CPPCALL_SetExitClimbType_Implementation(__SetExitClimbType_FunctionParams* __Params)
	{
		EExitClimb exitType = (EExitClimb)__Params->exitType;
		SetExitClimbType(__Params->entityId, exitType);
	}

	protected unsafe static void __CPPCALL_GetSwimLocation_Implementation(__GetSwimLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetSwimLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetWaterLocation_Implementation(__GetWaterLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetWaterLocation(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetWaterVolume_Implementation(__GetWaterVolume_FunctionParams* __Params)
	{
		__Params->__Result = GetWaterVolume(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetClimbOnWallAngle_Implementation(__GetClimbOnWallAngle_FunctionParams* __Params)
	{
		__Params->__Result = GetClimbOnWallAngle(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetUseDebugMovementSetting_Implementation(__SetUseDebugMovementSetting_FunctionParams* __Params)
	{
		SetUseDebugMovementSetting(__Params->entityId, __Params->newSelect);
	}

	protected unsafe static void __CPPCALL_SetDebugMovementSetting_Implementation(__SetDebugMovementSetting_FunctionParams* __Params)
	{
		SMovementSetting newSetting = new SMovementSetting((nint)(&__Params->newSetting), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		SetDebugMovementSetting(__Params->entityId, newSetting);
	}

	protected unsafe static void __CPPCALL_SetLockedRotation_Implementation(__SetLockedRotation_FunctionParams* __Params)
	{
		SetLockedRotation(__Params->entityId, __Params->lockedRotation);
	}

	protected unsafe static void __CPPCALL_GetLockedRotation_Implementation(__GetLockedRotation_FunctionParams* __Params)
	{
		__Params->__Result = GetLockedRotation(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetFallingHorizontalMaxSpeed_Implementation(__SetFallingHorizontalMaxSpeed_FunctionParams* __Params)
	{
		SetFallingHorizontalMaxSpeed(__Params->entityId, __Params->speed);
	}

	protected unsafe static void __CPPCALL_ClearFallingHorizontalMaxSpeed_Implementation(__ClearFallingHorizontalMaxSpeed_FunctionParams* __Params)
	{
		ClearFallingHorizontalMaxSpeed(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_DetectClimbWithDirect_Implementation(__DetectClimbWithDirect_FunctionParams* __Params)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = DetectClimbWithDirect(__Params->entityId, __Params->bSprintEnter, __Params->direct);
	}

	protected unsafe static void __CPPCALL_TurnToTarget_Implementation(__TurnToTarget_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->target);
		TurnToTarget(__Params->entityId, orCreateUObjectByNativePointer, __Params->speed);
	}

	protected unsafe static void __CPPCALL_GetMonsterMoveDirection_Implementation(__GetMonsterMoveDirection_FunctionParams* __Params)
	{
		__Params->__Result = (byte)GetMonsterMoveDirection(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetRoleBody_Implementation(__GetRoleBody_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetRoleBody(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetRacingRightSpeed_Implementation(__GetRacingRightSpeed_FunctionParams* __Params)
	{
		__Params->__Result = GetRacingRightSpeed(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetPendulumData_Implementation(__SetPendulumData_FunctionParams* __Params)
	{
		SetPendulumData(__Params->entityId, __Params->addVelocityX, __Params->addVelocityY, __Params->addVelocityZ, __Params->forwardLossPercentage, __Params->lossPercentage, __Params->gravity, __Params->friction, __Params->deceleration, __Params->accelerator, __Params->maxSpeed, __Params->maxFallingSpeed);
	}

	protected unsafe static void __CPPCALL_Reset_Implementation(__Reset_FunctionParams* __Params)
	{
		Reset(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetGrabPoint_Implementation(__SetGrabPoint_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetGrabPoint(__Params->entityId, __Params->point);
	}

	protected unsafe static void __CPPCALL_GetGrabPoint_Implementation(__GetGrabPoint_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetGrabPoint(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_SetHooked_Implementation(__SetHooked_FunctionParams* __Params)
	{
		SetHooked(__Params->entityId, __Params->isHooked);
	}

	protected unsafe static void __CPPCALL_GetHooked_Implementation(__GetHooked_FunctionParams* __Params)
	{
		__Params->__Result = GetHooked(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetSocketName_Implementation(__SetSocketName_FunctionParams* __Params)
	{
		string socketName = FString.ToString((void*)(&__Params->socketName));
		SetSocketName(__Params->entityId, socketName);
	}

	protected unsafe static void __CPPCALL_SetRopeForce_Implementation(__SetRopeForce_FunctionParams* __Params)
	{
		SetRopeForce(__Params->entityId, __Params->ropeForce);
	}

	protected unsafe static void __CPPCALL_GetRopeForce_Implementation(__GetRopeForce_FunctionParams* __Params)
	{
		__Params->__Result = GetRopeForce(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetDistanceRopeToActor_Implementation(__SetDistanceRopeToActor_FunctionParams* __Params)
	{
		SetDistanceRopeToActor(__Params->entityId, __Params->ropeForce);
	}

	protected unsafe static void __CPPCALL_GetDistanceRopeToActor_Implementation(__GetDistanceRopeToActor_FunctionParams* __Params)
	{
		__Params->__Result = GetDistanceRopeToActor(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetAirControl_Implementation(__SetAirControl_FunctionParams* __Params)
	{
		SetAirControl(__Params->entityId, __Params->airControl);
	}

	protected unsafe static void __CPPCALL_GetAirControl_Implementation(__GetAirControl_FunctionParams* __Params)
	{
		__Params->__Result = GetAirControl(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetUpLength_Implementation(__SetUpLength_FunctionParams* __Params)
	{
		SetUpLength(__Params->entityId, __Params->length);
	}

	protected unsafe static void __CPPCALL_SetCanMoveFromInput_Implementation(__SetCanMoveFromInput_FunctionParams* __Params)
	{
		SetCanMoveFromInput(__Params->entityId, __Params->canMove);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoMove_Implementation(__UpdateAnimInfoMove_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoMove(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoMoveMonster_Implementation(__UpdateAnimInfoMoveMonster_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoMoveMonster(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_UpdateAnimInfoMoveRoleNpc_Implementation(__UpdateAnimInfoMoveRoleNpc_FunctionParams* __Params)
	{
		BP_ABPLogicParams_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ABPLogicParams_C>(__Params->animLogicParams);
		UpdateAnimInfoMoveRoleNpc(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_TurnOnAutomaticFlightMode_Implementation(__TurnOnAutomaticFlightMode_FunctionParams* __Params)
	{
		ICM_AutomaticFlight_DataBase_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ICM_AutomaticFlight_DataBase_C>(__Params->dataAsset);
		TurnOnAutomaticFlightMode(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_TurnOffAutomaticFlightMode_Implementation(__TurnOffAutomaticFlightMode_FunctionParams* __Params)
	{
		TurnOffAutomaticFlightMode(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_TurnOnCameraDrivenAutoFlightMode_Implementation(__TurnOnCameraDrivenAutoFlightMode_FunctionParams* __Params)
	{
		BP_CameraDrivenAutoFlightData_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_CameraDrivenAutoFlightData_C>(__Params->dataAsset);
		TurnOnCameraDrivenAutoFlightMode(__Params->entityId, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_TurnOffCameraDrivenAutoFlightMode_Implementation(__TurnOffCameraDrivenAutoFlightMode_FunctionParams* __Params)
	{
		TurnOffCameraDrivenAutoFlightMode(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SimpleSwim_Implementation(__SimpleSwim_FunctionParams* __Params)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, SimpleSwim(__Params->entityId, __Params->deltaSeconds, __Params->detectedHeight, __Params->currentSpeed));
	}

	protected unsafe static void __CPPCALL_EnterRoll_Implementation(__EnterRoll_FunctionParams* __Params)
	{
		EnterRoll(__Params->entityId, __Params->targetSpeed, __Params->friction, __Params->accelOnGround, __Params->gravity, __Params->stepUpHeight, __Params->maxSpeed);
	}

	protected unsafe static void __CPPCALL_LeaveRoll_Implementation(__LeaveRoll_FunctionParams* __Params)
	{
		LeaveRoll(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnterKite_Implementation(__EnterKite_FunctionParams* __Params)
	{
		__Params->__Result = EnterKite(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LerpVelocityBlend_Implementation(__LerpVelocityBlend_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, LerpVelocityBlend(__Params->outVeloctiyBlend, __Params->to, __Params->alpha));
	}

	protected unsafe static void __CPPCALL_MoveCharacter_Implementation(__MoveCharacter_FunctionParams* __Params)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = MoveCharacter(__Params->entityId, __Params->targetLocation, __Params->speed, __Params->arriveDist);
	}

	protected unsafe static void __CPPCALL_StartAssistedWalk_Implementation(__StartAssistedWalk_FunctionParams* __Params)
	{
		StartAssistedWalk(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnterAssistedWalkIdle_Implementation(__EnterAssistedWalkIdle_FunctionParams* __Params)
	{
		EnterAssistedWalkIdle(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_EnterAssistedWalking_Implementation(__EnterAssistedWalking_FunctionParams* __Params)
	{
		EnterAssistedWalking(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LeftAssistedWalking_Implementation(__LeftAssistedWalking_FunctionParams* __Params)
	{
		LeftAssistedWalking(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LeftStartSwing_Implementation(__LeftStartSwing_FunctionParams* __Params)
	{
		LeftStartSwing(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LeftLoopSwing_Implementation(__LeftLoopSwing_FunctionParams* __Params)
	{
		LeftLoopSwing(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_LeftEndSwing_Implementation(__LeftEndSwing_FunctionParams* __Params)
	{
		LeftEndSwing(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_ResetClimbConfig_Implementation(__ResetClimbConfig_FunctionParams* __Params)
	{
		string key = FString.ToString((void*)(&__Params->key));
		ResetClimbConfig(__Params->entityId, key);
	}

	protected unsafe static void __CPPCALL_EnableGoThrough_Implementation(__EnableGoThrough_FunctionParams* __Params)
	{
		EnableGoThrough(__Params->entityId, __Params->goThroughPriority);
	}

	protected unsafe static void __CPPCALL_DisableGoThrough_Implementation(__DisableGoThrough_FunctionParams* __Params)
	{
		DisableGoThrough(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_AnimTurnStart_Implementation(__AnimTurnStart_FunctionParams* __Params)
	{
		AnimTurnStart(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_AnimTurnFinish_Implementation(__AnimTurnFinish_FunctionParams* __Params)
	{
		AnimTurnFinish(__Params->entityId, __Params->isGoingMove);
	}

	protected unsafe static void __CPPCALL_GetCustomMovementFlowerFlying_Implementation(__GetCustomMovementFlowerFlying_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UKuroCustomMovementFlowerFlying? customMovementFlowerFlying = GetCustomMovementFlowerFlying(__Params->entityId);
		*num = ((customMovementFlowerFlying != null) ? ((UnrealObject)customMovementFlowerFlying).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetCustomMovementExtension_Implementation(__GetCustomMovementExtension_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UKuroCustomMovementExtension? customMovementExtension = GetCustomMovementExtension(__Params->entityId, __Params->customMovementMode);
		*num = ((customMovementExtension != null) ? ((UnrealObject)customMovementExtension).NativePtr : 0);
	}
}
