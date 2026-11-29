#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimInstance")]
[UnrealStructLayout(2608, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2608)]
public class UKuroAnimInstance : UAnimInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TurnLimitForBoneRotateAnimNode;

	internal static int __PropertyOffset_LookUpLimitForBoneRotateAnimNode;

	internal static int __PropertyOffset_bRollBackToOriginForBoneRotateAnimNode;

	internal static int __PropertyOffset_bStopForBoneRotateAnimNode;

	internal static int __PropertyOffset_TurnAngleForBoneRotateAnimNode;

	internal static int __PropertyOffset_LookUpAngleForBoneRotateAnimNode;

	internal static int __PropertyOffset_TurnOffsetForBoneRotateAnimNode;

	internal static int __PropertyOffset_LookUpOffsetForBoneRotateAnimNode;

	internal static int __PropertyOffset_ExtraRibbonAnims;

	private TMap<FName, UAnimSequence>? _ExtraRibbonAnims;

	internal static int __PropertyOffset_bExtraFollowFreeze;

	internal static int __PropertyOffset_bRequestSaveExtraFollowSnapshot;

	internal static int __PropertyOffset_ExtraFollowFrozenWorldTransform;

	internal static int __PropertyOffset_bExtraFollowLockWorldTransform;

	public unsafe FVector2D TurnLimitForBoneRotateAnimNode
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_TurnLimitForBoneRotateAnimNode);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_TurnLimitForBoneRotateAnimNode) = value;
		}
	}

	public unsafe FVector2D LookUpLimitForBoneRotateAnimNode
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_LookUpLimitForBoneRotateAnimNode);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_LookUpLimitForBoneRotateAnimNode) = value;
		}
	}

	public unsafe bool bRollBackToOriginForBoneRotateAnimNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRollBackToOriginForBoneRotateAnimNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRollBackToOriginForBoneRotateAnimNode) = value;
		}
	}

	public unsafe bool bStopForBoneRotateAnimNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStopForBoneRotateAnimNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStopForBoneRotateAnimNode) = value;
		}
	}

	public unsafe float TurnAngleForBoneRotateAnimNode
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnAngleForBoneRotateAnimNode);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnAngleForBoneRotateAnimNode) = value;
		}
	}

	public unsafe float LookUpAngleForBoneRotateAnimNode
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LookUpAngleForBoneRotateAnimNode);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LookUpAngleForBoneRotateAnimNode) = value;
		}
	}

	public unsafe float TurnOffsetForBoneRotateAnimNode
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnOffsetForBoneRotateAnimNode);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnOffsetForBoneRotateAnimNode) = value;
		}
	}

	public unsafe float LookUpOffsetForBoneRotateAnimNode
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LookUpOffsetForBoneRotateAnimNode);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LookUpOffsetForBoneRotateAnimNode) = value;
		}
	}

	public TMap<FName, UAnimSequence> ExtraRibbonAnims
	{
		get
		{
			FastCheckIsValid();
			return _ExtraRibbonAnims ?? (_ExtraRibbonAnims = new TMap<FName, UAnimSequence>(NativePtr + __PropertyOffset_ExtraRibbonAnims, this));
		}
		set
		{
			ExtraRibbonAnims.CopyAssign(value);
		}
	}

	public unsafe bool bExtraFollowFreeze
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bExtraFollowFreeze);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bExtraFollowFreeze) = value;
		}
	}

	public unsafe bool bRequestSaveExtraFollowSnapshot
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRequestSaveExtraFollowSnapshot);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRequestSaveExtraFollowSnapshot) = value;
		}
	}

	public unsafe FTransform ExtraFollowFrozenWorldTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_ExtraFollowFrozenWorldTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_ExtraFollowFrozenWorldTransform) = value;
		}
	}

	public unsafe bool bExtraFollowLockWorldTransform
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bExtraFollowLockWorldTransform);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bExtraFollowLockWorldTransform) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void UpdateRoleInfo(ref bool StateGround, ref bool StateGroundSprint, ref bool StateGroundWalk, ref bool StateGroundRun, ref bool StateRunStop, ref bool StateSprintStop, ref bool StateWalkStop, ref bool RunStop, ref bool StateClimb, ref bool StateAir, ref bool StateAirGlide, ref bool StateWater, ref bool StateView, ref bool StateAim, ref bool StateFace)
	{
		fixed (bool* ptr = &StateGround)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &StateGroundSprint)
			{
				void* ptr4 = ptr3;
				fixed (bool* ptr5 = &StateGroundWalk)
				{
					void* ptr6 = ptr5;
					fixed (bool* ptr7 = &StateGroundRun)
					{
						void* ptr8 = ptr7;
						fixed (bool* ptr9 = &StateRunStop)
						{
							void* ptr10 = ptr9;
							fixed (bool* ptr11 = &StateSprintStop)
							{
								void* ptr12 = ptr11;
								fixed (bool* ptr13 = &StateWalkStop)
								{
									void* ptr14 = ptr13;
									fixed (bool* ptr15 = &RunStop)
									{
										void* ptr16 = ptr15;
										fixed (bool* ptr17 = &StateClimb)
										{
											void* ptr18 = ptr17;
											fixed (bool* ptr19 = &StateAir)
											{
												void* ptr20 = ptr19;
												fixed (bool* ptr21 = &StateAirGlide)
												{
													void* ptr22 = ptr21;
													fixed (bool* ptr23 = &StateWater)
													{
														void* ptr24 = ptr23;
														fixed (bool* ptr25 = &StateView)
														{
															void* ptr26 = ptr25;
															fixed (bool* ptr27 = &StateAim)
															{
																void* ptr28 = ptr27;
																fixed (bool* ptr29 = &StateFace)
																{
																	void* ptr30 = ptr29;
																	__UpdateRoleInfo_Internal(NativePtr, ref StateGround, ref StateGroundSprint, ref StateGroundWalk, ref StateGroundRun, ref StateRunStop, ref StateSprintStop, ref StateWalkStop, ref RunStop, ref StateClimb, ref StateAir, ref StateAirGlide, ref StateWater, ref StateView, ref StateAim, ref StateFace);
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void UpdateMoveInfoMixed(ref ACharacter? Character, ref float WalkRunMixed, in float DeltaTime, in float Slop, ref UCurveFloat? AngleToStepFrequency, ref UCurveFloat? AngleToStepLength, ref UCurveFloat? WalkCurve, ref UCurveFloat? RunCurve, in float SpeedSize, ref float StepLengthMixed, in float AnimWalkSpeed, in float AnimRunSpeed, in float SprintSpeed, ref float StandRate)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint AngleToStepFrequency2 = AngleToStepFrequency?.NativePtr ?? IntPtr.Zero;
		nint AngleToStepLength2 = AngleToStepLength?.NativePtr ?? IntPtr.Zero;
		nint WalkCurve2 = WalkCurve?.NativePtr ?? IntPtr.Zero;
		nint RunCurve2 = RunCurve?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &WalkRunMixed)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &DeltaTime)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Slop)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &SpeedSize)
					{
						void* ptr8 = ptr7;
						fixed (float* ptr9 = &StepLengthMixed)
						{
							void* ptr10 = ptr9;
							fixed (float* ptr11 = &AnimWalkSpeed)
							{
								void* ptr12 = ptr11;
								fixed (float* ptr13 = &AnimRunSpeed)
								{
									void* ptr14 = ptr13;
									fixed (float* ptr15 = &SprintSpeed)
									{
										void* ptr16 = ptr15;
										fixed (float* ptr17 = &StandRate)
										{
											void* ptr18 = ptr17;
											__UpdateMoveInfoMixed_Internal(NativePtr, ref Character2, ref WalkRunMixed, in DeltaTime, in Slop, ref AngleToStepFrequency2, ref AngleToStepLength2, ref WalkCurve2, ref RunCurve2, in SpeedSize, ref StepLengthMixed, in AnimWalkSpeed, in AnimRunSpeed, in SprintSpeed, ref StandRate);
											Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
											AngleToStepFrequency = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(AngleToStepFrequency2);
											AngleToStepLength = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(AngleToStepLength2);
											WalkCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(WalkCurve2);
											RunCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(RunCurve2);
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void UpdateIKInfoLocalValue(ACharacter? Character, ref FRotator MeshQuatInverse, ref FVector MeshWorldLocation)
	{
		fixed (FRotator* ptr = &MeshQuatInverse)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &MeshWorldLocation)
			{
				void* ptr4 = ptr3;
				__UpdateIKInfoLocalValue_Internal(NativePtr, Character?.NativePtr ?? IntPtr.Zero, ref MeshQuatInverse, ref MeshWorldLocation);
			}
		}
	}

	public unsafe void UpdateIKinfoInOtherState(ref ACharacter? Character, ref FVector OverallOffsetLocation, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref FVector LHandNormalDirection, ref FVector RHandNormalDirection, ref float HipLerpSpeed)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		fixed (FVector* ptr = &OverallOffsetLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &LFootOffsetLocation)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &LFootNormalDirection)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &RFootOffsetLocation)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &RFootNormalDirection)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &LHandNormalDirection)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &RHandNormalDirection)
								{
									void* ptr14 = ptr13;
									fixed (float* ptr15 = &HipLerpSpeed)
									{
										void* ptr16 = ptr15;
										__UpdateIKinfoInOtherState_Internal(NativePtr, ref Character2, ref OverallOffsetLocation, ref LFootOffsetLocation, ref LFootNormalDirection, ref RFootOffsetLocation, ref RFootNormalDirection, ref LHandNormalDirection, ref RHandNormalDirection, ref HipLerpSpeed);
										Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void UpdateIKInfoInGroundState(in bool HasWallForward, in FVector MeshWorldLocation, in bool IsMoving, in float DegMovementSlop, ref bool bUpHill, ref bool bDownHill, ref ACharacter? Character, ref USkeletalMeshComponent? Mesh, in float Speed, in bool HasMoveInput, in float RunWalkMix, ref FVector OverallOffsetLocation, ref float HipLerpSpeed, ref bool bLFootNeedIK, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref FHitResult? LFootHitResult, ref bool bRFootNeedIK, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref FHitResult? RFootHitResult, bool UseCurveFootLocation)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint Mesh2 = Mesh?.NativePtr ?? IntPtr.Zero;
		fixed (bool* ptr = &HasWallForward)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &IsMoving)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &DegMovementSlop)
				{
					void* ptr6 = ptr5;
					fixed (bool* ptr7 = &bUpHill)
					{
						void* ptr8 = ptr7;
						fixed (bool* ptr9 = &bDownHill)
						{
							void* ptr10 = ptr9;
							fixed (float* ptr11 = &Speed)
							{
								void* ptr12 = ptr11;
								fixed (bool* ptr13 = &HasMoveInput)
								{
									void* ptr14 = ptr13;
									fixed (float* ptr15 = &RunWalkMix)
									{
										void* ptr16 = ptr15;
										fixed (FVector* ptr17 = &OverallOffsetLocation)
										{
											void* ptr18 = ptr17;
											fixed (float* ptr19 = &HipLerpSpeed)
											{
												void* ptr20 = ptr19;
												fixed (bool* ptr21 = &bLFootNeedIK)
												{
													void* ptr22 = ptr21;
													fixed (FVector* ptr23 = &LFootOffsetLocation)
													{
														void* ptr24 = ptr23;
														fixed (FVector* ptr25 = &LFootNormalDirection)
														{
															void* ptr26 = ptr25;
															fixed (bool* ptr27 = &bRFootNeedIK)
															{
																void* ptr28 = ptr27;
																fixed (FVector* ptr29 = &RFootOffsetLocation)
																{
																	void* ptr30 = ptr29;
																	fixed (FVector* ptr31 = &RFootNormalDirection)
																	{
																		void* ptr32 = ptr31;
																		__UpdateIKInfoInGroundState_Internal(NativePtr, in HasWallForward, in MeshWorldLocation, in IsMoving, in DegMovementSlop, ref bUpHill, ref bDownHill, ref Character2, ref Mesh2, in Speed, in HasMoveInput, in RunWalkMix, ref OverallOffsetLocation, ref HipLerpSpeed, ref bLFootNeedIK, ref LFootOffsetLocation, ref LFootNormalDirection, (LFootHitResult ?? new FHitResult()).NativePtr, ref bRFootNeedIK, ref RFootOffsetLocation, ref RFootNormalDirection, (RFootHitResult ?? new FHitResult()).NativePtr, UseCurveFootLocation);
																		Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
																		Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(Mesh2);
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void UpdateIKinfoInClimbState(UAnimInstance? AnimInstance, in FVector MeshWorldLocation, in FRotator QuatInverse, ref FVector OverallOffsetLocation, ref float ClimbIK, in float FastClimbDirection, in bool IsFastClimbState, ref ACharacter? Character, ref USkeletalMeshComponent? Mesh, ref float HipLerpSpeed, in float Speed, in bool HasMoveInput, in bool IsClimbExitState, in float ClimbRadius, in FVector LFootOffsetRelativeLocation, ref FVector LFootCachedLocation, ref FVector LFootCachedNormal, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref float LFootPrevFrameAlpha, in FVector RFootOffsetRelativeLocation, ref FVector RFootCachedLocation, ref FVector RFootCachedNormal, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref float RFootPrevFrameAlpha, in FVector LHandOffsetRelativeLocation, ref FVector LHandCachedLocation, ref FVector LHandCachedNormal, ref FVector LHandOffsetLocation, ref FVector LHandNormalDirection, ref float LHandPrevFrameAlpha, in FVector RHandOffsetRelativeLocation, ref FVector RHandCachedLocation, ref FVector RHandCachedNormal, ref FVector RHandOffsetLocation, ref FVector RHandNormalDirection, ref float RHandPrevFrameAlpha)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint Mesh2 = Mesh?.NativePtr ?? IntPtr.Zero;
		fixed (FVector* ptr = &OverallOffsetLocation)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &ClimbIK)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &FastClimbDirection)
				{
					void* ptr6 = ptr5;
					fixed (bool* ptr7 = &IsFastClimbState)
					{
						void* ptr8 = ptr7;
						fixed (float* ptr9 = &HipLerpSpeed)
						{
							void* ptr10 = ptr9;
							fixed (float* ptr11 = &Speed)
							{
								void* ptr12 = ptr11;
								fixed (bool* ptr13 = &HasMoveInput)
								{
									void* ptr14 = ptr13;
									fixed (bool* ptr15 = &IsClimbExitState)
									{
										void* ptr16 = ptr15;
										fixed (float* ptr17 = &ClimbRadius)
										{
											void* ptr18 = ptr17;
											fixed (FVector* ptr19 = &LFootCachedLocation)
											{
												void* ptr20 = ptr19;
												fixed (FVector* ptr21 = &LFootCachedNormal)
												{
													void* ptr22 = ptr21;
													fixed (FVector* ptr23 = &LFootOffsetLocation)
													{
														void* ptr24 = ptr23;
														fixed (FVector* ptr25 = &LFootNormalDirection)
														{
															void* ptr26 = ptr25;
															fixed (float* ptr27 = &LFootPrevFrameAlpha)
															{
																void* ptr28 = ptr27;
																fixed (FVector* ptr29 = &RFootCachedLocation)
																{
																	void* ptr30 = ptr29;
																	fixed (FVector* ptr31 = &RFootCachedNormal)
																	{
																		void* ptr32 = ptr31;
																		fixed (FVector* ptr33 = &RFootOffsetLocation)
																		{
																			void* ptr34 = ptr33;
																			fixed (FVector* ptr35 = &RFootNormalDirection)
																			{
																				void* ptr36 = ptr35;
																				fixed (float* ptr37 = &RFootPrevFrameAlpha)
																				{
																					void* ptr38 = ptr37;
																					fixed (FVector* ptr39 = &LHandCachedLocation)
																					{
																						void* ptr40 = ptr39;
																						fixed (FVector* ptr41 = &LHandCachedNormal)
																						{
																							void* ptr42 = ptr41;
																							fixed (FVector* ptr43 = &LHandOffsetLocation)
																							{
																								void* ptr44 = ptr43;
																								fixed (FVector* ptr45 = &LHandNormalDirection)
																								{
																									void* ptr46 = ptr45;
																									fixed (float* ptr47 = &LHandPrevFrameAlpha)
																									{
																										void* ptr48 = ptr47;
																										fixed (FVector* ptr49 = &RHandCachedLocation)
																										{
																											void* ptr50 = ptr49;
																											fixed (FVector* ptr51 = &RHandCachedNormal)
																											{
																												void* ptr52 = ptr51;
																												fixed (FVector* ptr53 = &RHandOffsetLocation)
																												{
																													void* ptr54 = ptr53;
																													fixed (FVector* ptr55 = &RHandNormalDirection)
																													{
																														void* ptr56 = ptr55;
																														fixed (float* ptr57 = &RHandPrevFrameAlpha)
																														{
																															void* ptr58 = ptr57;
																															__UpdateIKinfoInClimbState_Internal(NativePtr, AnimInstance?.NativePtr ?? IntPtr.Zero, in MeshWorldLocation, in QuatInverse, ref OverallOffsetLocation, ref ClimbIK, in FastClimbDirection, in IsFastClimbState, ref Character2, ref Mesh2, ref HipLerpSpeed, in Speed, in HasMoveInput, in IsClimbExitState, in ClimbRadius, in LFootOffsetRelativeLocation, ref LFootCachedLocation, ref LFootCachedNormal, ref LFootOffsetLocation, ref LFootNormalDirection, ref LFootPrevFrameAlpha, in RFootOffsetRelativeLocation, ref RFootCachedLocation, ref RFootCachedNormal, ref RFootOffsetLocation, ref RFootNormalDirection, ref RFootPrevFrameAlpha, in LHandOffsetRelativeLocation, ref LHandCachedLocation, ref LHandCachedNormal, ref LHandOffsetLocation, ref LHandNormalDirection, ref LHandPrevFrameAlpha, in RHandOffsetRelativeLocation, ref RHandCachedLocation, ref RHandCachedNormal, ref RHandOffsetLocation, ref RHandNormalDirection, ref RHandPrevFrameAlpha);
																															Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
																															Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(Mesh2);
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public void UpdateCharacterVar()
	{
		__UpdateCharacterVar_Internal(NativePtr);
	}

	public void UpdateBooleanVar()
	{
		__UpdateBooleanVar_Internal(NativePtr);
	}

	public void UpdateBindRoleInfo()
	{
		__UpdateBindRoleInfo_Internal(NativePtr);
	}

	public unsafe void UpdateBattleIdle(in float BattleIdleTime, ref bool bBattleIdle)
	{
		fixed (float* ptr = &BattleIdleTime)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &bBattleIdle)
			{
				void* ptr4 = ptr3;
				__UpdateBattleIdle_Internal(NativePtr, in BattleIdleTime, ref bBattleIdle);
			}
		}
	}

	public void UpdateABP(float DeltaSeconds)
	{
		__UpdateABP_Internal(NativePtr, DeltaSeconds);
	}

	public void UnRegisterActorAndResetInstance()
	{
		__UnRegisterActorAndResetInstance_Internal(NativePtr);
	}

	public void UnfreezeExtraFollow()
	{
		__UnfreezeExtraFollow_Internal(NativePtr);
	}

	public void StartABP()
	{
		__StartABP_Internal(NativePtr);
	}

	public unsafe void SetFootOffset(in FVector SkeletionAbsoluteLocation, in FVector IKDirection, in float BenchMarkDepth, in float RotationCorrectedDistance, ref ACharacter? Character, ref USkeletalMeshComponent? Mesh, in bool HasMoveInput, ref bool bNeedIK, ref FVector OffsetLocation, ref FVector NormalDirection, ref FHitResult? OutHitResult)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint Mesh2 = Mesh?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &BenchMarkDepth)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &RotationCorrectedDistance)
			{
				void* ptr4 = ptr3;
				fixed (bool* ptr5 = &HasMoveInput)
				{
					void* ptr6 = ptr5;
					fixed (bool* ptr7 = &bNeedIK)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &OffsetLocation)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &NormalDirection)
							{
								void* ptr12 = ptr11;
								__SetFootOffset_Internal(NativePtr, in SkeletionAbsoluteLocation, in IKDirection, in BenchMarkDepth, in RotationCorrectedDistance, ref Character2, ref Mesh2, in HasMoveInput, ref bNeedIK, ref OffsetLocation, ref NormalDirection, (OutHitResult ?? new FHitResult()).NativePtr);
								Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
								Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(Mesh2);
							}
						}
					}
				}
			}
		}
	}

	public void SetExtraFollowFreeze(bool bFreeze)
	{
		__SetExtraFollowFreeze_Internal(NativePtr, bFreeze);
	}

	public void SetDebugTraceType(EDrawDebugTrace GroundTrace, EDrawDebugTrace ClimbTrace)
	{
		__SetDebugTraceType_Internal(NativePtr, GroundTrace, ClimbTrace);
	}

	public void SetBoneRotateToLocationInfoStopEnd()
	{
		__SetBoneRotateToLocationInfoStopEnd_Internal(NativePtr);
	}

	public void SetBoneRotateToLocationInfoStopBegin()
	{
		__SetBoneRotateToLocationInfoStopBegin_Internal(NativePtr);
	}

	public void SetBoneRotateToLocationInfoRunTick(float TurnAngle, float LookUpAngle)
	{
		__SetBoneRotateToLocationInfoRunTick_Internal(NativePtr, TurnAngle, LookUpAngle);
	}

	public void SetBoneRotateToLocationInfoRunEnd()
	{
		__SetBoneRotateToLocationInfoRunEnd_Internal(NativePtr);
	}

	public void SetBoneRotateToLocationInfoRunBegin(float TurnAngle, float LookUpAngle, FVector2D TurnLimit, FVector2D LookUpLimit, float TurnOffset, float LookUpOffset)
	{
		__SetBoneRotateToLocationInfoRunBegin_Internal(NativePtr, TurnAngle, LookUpAngle, TurnLimit, LookUpLimit, TurnOffset, LookUpOffset);
	}

	public void SaveExtraFollowSnapshot()
	{
		__SaveExtraFollowSnapshot_Internal(NativePtr);
	}

	public void ResigterExtraRibbenOwnerAnimInstance(UAnimInstance? AnimInstance)
	{
		__ResigterExtraRibbenOwnerAnimInstance_Internal(NativePtr, AnimInstance?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterExtraFollowOwnerAnimInstance(UAnimInstance? AnimInstance)
	{
		__RegisterExtraFollowOwnerAnimInstance_Internal(NativePtr, AnimInstance?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterActor(ACharacter? Character)
	{
		__RegisterActor_Internal(NativePtr, Character?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void OnComponentStart()
	{
		__OnComponentStart_Internal(NativePtr);
	}

	public bool IsSyncGroupBetweenMarkersCoarse(FName InSyncGroupName, FName PreviousMarker, FName NextMarker, bool bRespectMarkerOrder = true)
	{
		return __IsSyncGroupBetweenMarkersCoarse_Internal(NativePtr, InSyncGroupName, PreviousMarker, NextMarker, bRespectMarkerOrder);
	}

	public float IsContainExtraRibbonAnims()
	{
		return __IsContainExtraRibbonAnims_Internal(NativePtr);
	}

	public unsafe void IKInfoLerpProcess(in float DeltaTime, in float HipLerpSpeed, in FRotator QuatInverse, in FVector OverallOffsetLocation, ref FVector OverallOffsetLocationBeUsed, ref FVector LFootOffsetRelativeLocation, ref FVector LFootNormalRelativeDirection, in FVector LFootOffsetLocation, in FVector LFootNormalDirection, ref FVector RFootOffsetRelativeLocation, ref FVector RFootNormalRelativeDirection, in FVector RFootOffsetLocation, in FVector RFootNormalDirection, ref FVector LHandOffsetRelativeLocation, ref FVector LHandNormalRelativeDirection, in FVector LHandOffsetLocation, in FVector LHandNormalDirection, ref FVector RHandOffsetRelativeLocation, ref FVector RHandNormalRelativeDirection, in FVector RHandOffsetLocation, in FVector RHandNormalDirection)
	{
		fixed (float* ptr = &DeltaTime)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &HipLerpSpeed)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &OverallOffsetLocationBeUsed)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &LFootOffsetRelativeLocation)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &LFootNormalRelativeDirection)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &RFootOffsetRelativeLocation)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &RFootNormalRelativeDirection)
								{
									void* ptr14 = ptr13;
									fixed (FVector* ptr15 = &LHandOffsetRelativeLocation)
									{
										void* ptr16 = ptr15;
										fixed (FVector* ptr17 = &LHandNormalRelativeDirection)
										{
											void* ptr18 = ptr17;
											fixed (FVector* ptr19 = &RHandOffsetRelativeLocation)
											{
												void* ptr20 = ptr19;
												fixed (FVector* ptr21 = &RHandNormalRelativeDirection)
												{
													void* ptr22 = ptr21;
													__IKInfoLerpProcess_Internal(NativePtr, in DeltaTime, in HipLerpSpeed, in QuatInverse, in OverallOffsetLocation, ref OverallOffsetLocationBeUsed, ref LFootOffsetRelativeLocation, ref LFootNormalRelativeDirection, in LFootOffsetLocation, in LFootNormalDirection, ref RFootOffsetRelativeLocation, ref RFootNormalRelativeDirection, in RFootOffsetLocation, in RFootNormalDirection, ref LHandOffsetRelativeLocation, ref LHandNormalRelativeDirection, in LHandOffsetLocation, in LHandNormalDirection, ref RHandOffsetRelativeLocation, ref RHandNormalRelativeDirection, in RHandOffsetLocation, in RHandNormalDirection);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void GroundIKProcess(in FVector MeshWorldLocation, in float DegMovementSlop, ref ACharacter? Character, ref USkeletalMeshComponent? Mesh, in bool bUpHill, in bool bDownHill, in float Speed, in bool HasMoveInput, ref bool bLFootNeedIK, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref FHitResult? LFootHitResult, ref bool bRFootNeedIK, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref FHitResult? RFootHitResult, bool UseCurveFootLocation)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint Mesh2 = Mesh?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &DegMovementSlop)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &bUpHill)
			{
				void* ptr4 = ptr3;
				fixed (bool* ptr5 = &bDownHill)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &Speed)
					{
						void* ptr8 = ptr7;
						fixed (bool* ptr9 = &HasMoveInput)
						{
							void* ptr10 = ptr9;
							fixed (bool* ptr11 = &bLFootNeedIK)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &LFootOffsetLocation)
								{
									void* ptr14 = ptr13;
									fixed (FVector* ptr15 = &LFootNormalDirection)
									{
										void* ptr16 = ptr15;
										fixed (bool* ptr17 = &bRFootNeedIK)
										{
											void* ptr18 = ptr17;
											fixed (FVector* ptr19 = &RFootOffsetLocation)
											{
												void* ptr20 = ptr19;
												fixed (FVector* ptr21 = &RFootNormalDirection)
												{
													void* ptr22 = ptr21;
													__GroundIKProcess_Internal(NativePtr, in MeshWorldLocation, in DegMovementSlop, ref Character2, ref Mesh2, in bUpHill, in bDownHill, in Speed, in HasMoveInput, ref bLFootNeedIK, ref LFootOffsetLocation, ref LFootNormalDirection, (LFootHitResult ?? new FHitResult()).NativePtr, ref bRFootNeedIK, ref RFootOffsetLocation, ref RFootNormalDirection, (RFootHitResult ?? new FHitResult()).NativePtr, UseCurveFootLocation);
													Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
													Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(Mesh2);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe string GetStateMachineCurrentStatesString()
	{
		return FString.ToStringAndDeleteNativePtr(__GetStateMachineCurrentStatesString_Internal(NativePtr));
	}

	public unsafe string GetDebugAnimNodeString()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDebugAnimNodeString_Internal(NativePtr));
	}

	public unsafe void FreezeExtraFollowAtWorldTransform(in FTransform WorldTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = WorldTransform;
		__FreezeExtraFollowAtWorldTransform_Internal(NativePtr, in reference);
	}

	public unsafe void ClimbIKProcess(UAnimInstance? AnimInstance, in FVector MeshWorldLocation, in FRotator QuatInverse, in bool IsClimbExitState, ref FVector OverallOffsetLocation, ref float ClimbIK, ref ACharacter? Character, ref USkeletalMeshComponent? Mesh, in float ClimbRadius, in FVector LFootOffsetRelativeLocation, ref FVector LFootCachedLocation, ref FVector LFootCachedNormal, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref float LFootPrevFrameAlpha, in FVector RFootOffsetRelativeLocation, ref FVector RFootCachedLocation, ref FVector RFootCachedNormal, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref float RFootPrevFrameAlpha, in FVector LHandOffsetRelativeLocation, ref FVector LHandCachedLocation, ref FVector LHandCachedNormal, ref FVector LHandOffsetLocation, ref FVector LHandNormalDirection, ref float LHandPrevFrameAlpha, in FVector RHandOffsetRelativeLocation, ref FVector RHandCachedLocation, ref FVector RHandCachedNormal, ref FVector RHandOffsetLocation, ref FVector RHandNormalDirection, ref float RHandPrevFrameAlpha)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		nint Mesh2 = Mesh?.NativePtr ?? IntPtr.Zero;
		fixed (bool* ptr = &IsClimbExitState)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &OverallOffsetLocation)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &ClimbIK)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &ClimbRadius)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &LFootCachedLocation)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &LFootCachedNormal)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &LFootOffsetLocation)
								{
									void* ptr14 = ptr13;
									fixed (FVector* ptr15 = &LFootNormalDirection)
									{
										void* ptr16 = ptr15;
										fixed (float* ptr17 = &LFootPrevFrameAlpha)
										{
											void* ptr18 = ptr17;
											fixed (FVector* ptr19 = &RFootCachedLocation)
											{
												void* ptr20 = ptr19;
												fixed (FVector* ptr21 = &RFootCachedNormal)
												{
													void* ptr22 = ptr21;
													fixed (FVector* ptr23 = &RFootOffsetLocation)
													{
														void* ptr24 = ptr23;
														fixed (FVector* ptr25 = &RFootNormalDirection)
														{
															void* ptr26 = ptr25;
															fixed (float* ptr27 = &RFootPrevFrameAlpha)
															{
																void* ptr28 = ptr27;
																fixed (FVector* ptr29 = &LHandCachedLocation)
																{
																	void* ptr30 = ptr29;
																	fixed (FVector* ptr31 = &LHandCachedNormal)
																	{
																		void* ptr32 = ptr31;
																		fixed (FVector* ptr33 = &LHandOffsetLocation)
																		{
																			void* ptr34 = ptr33;
																			fixed (FVector* ptr35 = &LHandNormalDirection)
																			{
																				void* ptr36 = ptr35;
																				fixed (float* ptr37 = &LHandPrevFrameAlpha)
																				{
																					void* ptr38 = ptr37;
																					fixed (FVector* ptr39 = &RHandCachedLocation)
																					{
																						void* ptr40 = ptr39;
																						fixed (FVector* ptr41 = &RHandCachedNormal)
																						{
																							void* ptr42 = ptr41;
																							fixed (FVector* ptr43 = &RHandOffsetLocation)
																							{
																								void* ptr44 = ptr43;
																								fixed (FVector* ptr45 = &RHandNormalDirection)
																								{
																									void* ptr46 = ptr45;
																									fixed (float* ptr47 = &RHandPrevFrameAlpha)
																									{
																										void* ptr48 = ptr47;
																										__ClimbIKProcess_Internal(NativePtr, AnimInstance?.NativePtr ?? IntPtr.Zero, in MeshWorldLocation, in QuatInverse, in IsClimbExitState, ref OverallOffsetLocation, ref ClimbIK, ref Character2, ref Mesh2, in ClimbRadius, in LFootOffsetRelativeLocation, ref LFootCachedLocation, ref LFootCachedNormal, ref LFootOffsetLocation, ref LFootNormalDirection, ref LFootPrevFrameAlpha, in RFootOffsetRelativeLocation, ref RFootCachedLocation, ref RFootCachedNormal, ref RFootOffsetLocation, ref RFootNormalDirection, ref RFootPrevFrameAlpha, in LHandOffsetRelativeLocation, ref LHandCachedLocation, ref LHandCachedNormal, ref LHandOffsetLocation, ref LHandNormalDirection, ref LHandPrevFrameAlpha, in RHandOffsetRelativeLocation, ref RHandCachedLocation, ref RHandCachedNormal, ref RHandOffsetLocation, ref RHandNormalDirection, ref RHandPrevFrameAlpha);
																										Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
																										Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(Mesh2);
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe void CalucateClimbOffset(ref ACharacter? Character, in FVector IKDirection, in FVector OffsetRelativeLocation, in FVector BoneLocation, float OffsetCorrection, float TraceRadius, in FVector MeshWorldLocation, in FRotator QuatInverse, ref FVector CachedLocation, ref FVector CachedNormal, in float IKCurveValue, in float ClimbRadius, ref float PrevFrameAlpha, ref FVector OutOffset, ref FVector OutNormal, ref bool bSuccess)
	{
		nint Character2 = Character?.NativePtr ?? IntPtr.Zero;
		fixed (FVector* ptr = &CachedLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &CachedNormal)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &IKCurveValue)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &ClimbRadius)
					{
						void* ptr8 = ptr7;
						fixed (float* ptr9 = &PrevFrameAlpha)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &OutOffset)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &OutNormal)
								{
									void* ptr14 = ptr13;
									fixed (bool* ptr15 = &bSuccess)
									{
										void* ptr16 = ptr15;
										__CalucateClimbOffset_Internal(NativePtr, ref Character2, in IKDirection, in OffsetRelativeLocation, in BoneLocation, OffsetCorrection, TraceRadius, in MeshWorldLocation, in QuatInverse, ref CachedLocation, ref CachedNormal, in IKCurveValue, in ClimbRadius, ref PrevFrameAlpha, ref OutOffset, ref OutNormal, ref bSuccess);
										Character = BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(Character2);
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe float CalculateWalkRunMixed(in int MoveState)
	{
		fixed (int* ptr = &MoveState)
		{
			void* ptr2 = ptr;
			return __CalculateWalkRunMixed_Internal(NativePtr, in MoveState);
		}
	}

	public unsafe float CalculateStepLengthMixed(ACharacter? Character, ref UCurveFloat? AngleToStepLength, ref UCurveFloat? WalkCurve, ref UCurveFloat? RunCurve, in float Speed, in float Slop)
	{
		nint AngleToStepLength2 = AngleToStepLength?.NativePtr ?? IntPtr.Zero;
		nint WalkCurve2 = WalkCurve?.NativePtr ?? IntPtr.Zero;
		nint RunCurve2 = RunCurve?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &Speed)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Slop)
			{
				void* ptr4 = ptr3;
				float result = __CalculateStepLengthMixed_Internal(NativePtr, Character?.NativePtr ?? IntPtr.Zero, ref AngleToStepLength2, ref WalkCurve2, ref RunCurve2, in Speed, in Slop);
				AngleToStepLength = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(AngleToStepLength2);
				WalkCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(WalkCurve2);
				RunCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(RunCurve2);
				return result;
			}
		}
	}

	public unsafe float CalculateStandRate(ref UCurveFloat? AngleToStepFrequency, in float Slop, in float Speed, in float AnimWalkSpeed, in float AnimRunSpeed, in float SprintSpeed, in float StepLengthMix)
	{
		nint AngleToStepFrequency2 = AngleToStepFrequency?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &Slop)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Speed)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &AnimWalkSpeed)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &AnimRunSpeed)
					{
						void* ptr8 = ptr7;
						fixed (float* ptr9 = &SprintSpeed)
						{
							void* ptr10 = ptr9;
							fixed (float* ptr11 = &StepLengthMix)
							{
								void* ptr12 = ptr11;
								float result = __CalculateStandRate_Internal(NativePtr, ref AngleToStepFrequency2, in Slop, in Speed, in AnimWalkSpeed, in AnimRunSpeed, in SprintSpeed, in StepLengthMix);
								AngleToStepFrequency = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(AngleToStepFrequency2);
								return result;
							}
						}
					}
				}
			}
		}
	}

	public unsafe void CalculateSpeedMixed(in FRotator RoleRotator, in FRotator AdditiveRotator, in FVector Speed, ACharacter? Character, ref UCurveFloat? Curve, in float DeltaTime, ref float CachedPercentFB, ref float CachedPercentLR, ref FVeloctiyBlend VelocityBlend)
	{
		nint Curve2 = Curve?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &DeltaTime)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &CachedPercentFB)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &CachedPercentLR)
				{
					void* ptr6 = ptr5;
					fixed (FVeloctiyBlend* ptr7 = &VelocityBlend)
					{
						void* ptr8 = ptr7;
						__CalculateSpeedMixed_Internal(NativePtr, in RoleRotator, in AdditiveRotator, in Speed, Character?.NativePtr ?? IntPtr.Zero, ref Curve2, in DeltaTime, ref CachedPercentFB, ref CachedPercentLR, ref VelocityBlend);
						Curve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(Curve2);
					}
				}
			}
		}
	}

	public FVector CalculateRelativeAcceleration(in FVector Speed, in FVector Acceleration, in FRotator RoleRotator, ACharacter? Character)
	{
		return __CalculateRelativeAcceleration_Internal(NativePtr, in Speed, in Acceleration, in RoleRotator, Character?.NativePtr ?? IntPtr.Zero);
	}

	public FVector2D CalculateAimMixed(in FVector Speed, in FRotator RoleRotator, ACharacter? Character)
	{
		return __CalculateAimMixed_Internal(NativePtr, in Speed, in RoleRotator, Character?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void BindVarToCharacter(ref FVector VelocityRef, ref FVector ActorForwardVectorRef, ref FRotator ActorRotationRef, ref FRotator ControlRotationRef, ref FVector CurrentAccelerationRef, ref bool bMoveBlockRef)
	{
		fixed (FVector* ptr = &VelocityRef)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &ActorForwardVectorRef)
			{
				void* ptr4 = ptr3;
				fixed (FRotator* ptr5 = &ActorRotationRef)
				{
					void* ptr6 = ptr5;
					fixed (FRotator* ptr7 = &ControlRotationRef)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &CurrentAccelerationRef)
						{
							void* ptr10 = ptr9;
							fixed (bool* ptr11 = &bMoveBlockRef)
							{
								void* ptr12 = ptr11;
								__BindVarToCharacter_Internal(NativePtr, ref VelocityRef, ref ActorForwardVectorRef, ref ActorRotationRef, ref ControlRotationRef, ref CurrentAccelerationRef, ref bMoveBlockRef);
							}
						}
					}
				}
			}
		}
	}

	public void BindEnumToRoleAnimInstance(UObject? Component)
	{
		__BindEnumToRoleAnimInstance_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void BindComponentVarToAnimInstance(UObject? Component, string ComponentVarName, string InstanceVarName)
	{
		FString ComponentVarName2 = FString.AllocTemp(ComponentVarName);
		FString InstanceVarName2 = FString.AllocTemp(InstanceVarName);
		__BindComponentVarToAnimInstance_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, in ComponentVarName2, in InstanceVarName2);
		FString.NativeDestruct(&ComponentVarName2);
		FString.NativeDestruct(&InstanceVarName2);
	}

	public unsafe void BindBooleanVarToTag(ref bool BooleanVarRef, FGameplayTag Tag)
	{
		fixed (bool* ptr = &BooleanVarRef)
		{
			void* ptr2 = ptr;
			__BindBooleanVarToTag_Internal(NativePtr, ref BooleanVarRef, Tag);
		}
	}

	public unsafe void BindBooleanVarToActorTag(ref bool BooleanVarRef, FName Tag)
	{
		fixed (bool* ptr = &BooleanVarRef)
		{
			void* ptr2 = ptr;
			__BindBooleanVarToActorTag_Internal(NativePtr, ref BooleanVarRef, Tag);
		}
	}

	public unsafe float AngleConversion(in float Angle)
	{
		fixed (float* ptr = &Angle)
		{
			void* ptr2 = ptr;
			return __AngleConversion_Internal(NativePtr, in Angle);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateRoleInfo_Internal(nint @this, ref bool StateGround, ref bool StateGroundSprint, ref bool StateGroundWalk, ref bool StateGroundRun, ref bool StateRunStop, ref bool StateSprintStop, ref bool StateWalkStop, ref bool RunStop, ref bool StateClimb, ref bool StateAir, ref bool StateAirGlide, ref bool StateWater, ref bool StateView, ref bool StateAim, ref bool StateFace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateMoveInfoMixed_Internal(nint @this, ref nint Character, ref float WalkRunMixed, in float DeltaTime, in float Slop, ref nint AngleToStepFrequency, ref nint AngleToStepLength, ref nint WalkCurve, ref nint RunCurve, in float SpeedSize, ref float StepLengthMixed, in float AnimWalkSpeed, in float AnimRunSpeed, in float SprintSpeed, ref float StandRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateIKInfoLocalValue_Internal(nint @this, nint Character, ref FRotator MeshQuatInverse, ref FVector MeshWorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateIKinfoInOtherState_Internal(nint @this, ref nint Character, ref FVector OverallOffsetLocation, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref FVector LHandNormalDirection, ref FVector RHandNormalDirection, ref float HipLerpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateIKInfoInGroundState_Internal(nint @this, in bool HasWallForward, in FVector MeshWorldLocation, in bool IsMoving, in float DegMovementSlop, ref bool bUpHill, ref bool bDownHill, ref nint Character, ref nint Mesh, in float Speed, in bool HasMoveInput, in float RunWalkMix, ref FVector OverallOffsetLocation, ref float HipLerpSpeed, ref bool bLFootNeedIK, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, nint LFootHitResult, ref bool bRFootNeedIK, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, nint RFootHitResult, bool UseCurveFootLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateIKinfoInClimbState_Internal(nint @this, nint AnimInstance, in FVector MeshWorldLocation, in FRotator QuatInverse, ref FVector OverallOffsetLocation, ref float ClimbIK, in float FastClimbDirection, in bool IsFastClimbState, ref nint Character, ref nint Mesh, ref float HipLerpSpeed, in float Speed, in bool HasMoveInput, in bool IsClimbExitState, in float ClimbRadius, in FVector LFootOffsetRelativeLocation, ref FVector LFootCachedLocation, ref FVector LFootCachedNormal, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref float LFootPrevFrameAlpha, in FVector RFootOffsetRelativeLocation, ref FVector RFootCachedLocation, ref FVector RFootCachedNormal, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref float RFootPrevFrameAlpha, in FVector LHandOffsetRelativeLocation, ref FVector LHandCachedLocation, ref FVector LHandCachedNormal, ref FVector LHandOffsetLocation, ref FVector LHandNormalDirection, ref float LHandPrevFrameAlpha, in FVector RHandOffsetRelativeLocation, ref FVector RHandCachedLocation, ref FVector RHandCachedNormal, ref FVector RHandOffsetLocation, ref FVector RHandNormalDirection, ref float RHandPrevFrameAlpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCharacterVar_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBooleanVar_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBindRoleInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBattleIdle_Internal(nint @this, in float BattleIdleTime, ref bool bBattleIdle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateABP_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnRegisterActorAndResetInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnfreezeExtraFollow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartABP_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFootOffset_Internal(nint @this, in FVector SkeletionAbsoluteLocation, in FVector IKDirection, in float BenchMarkDepth, in float RotationCorrectedDistance, ref nint Character, ref nint Mesh, in bool HasMoveInput, ref bool bNeedIK, ref FVector OffsetLocation, ref FVector NormalDirection, nint OutHitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExtraFollowFreeze_Internal(nint @this, bool bFreeze);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDebugTraceType_Internal(nint @this, TEnumAsByte<EDrawDebugTrace> GroundTrace, TEnumAsByte<EDrawDebugTrace> ClimbTrace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneRotateToLocationInfoStopEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneRotateToLocationInfoStopBegin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneRotateToLocationInfoRunTick_Internal(nint @this, float TurnAngle, float LookUpAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneRotateToLocationInfoRunEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneRotateToLocationInfoRunBegin_Internal(nint @this, float TurnAngle, float LookUpAngle, FVector2D TurnLimit, FVector2D LookUpLimit, float TurnOffset, float LookUpOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SaveExtraFollowSnapshot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResigterExtraRibbenOwnerAnimInstance_Internal(nint @this, nint AnimInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterExtraFollowOwnerAnimInstance_Internal(nint @this, nint AnimInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterActor_Internal(nint @this, nint Character);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnComponentStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSyncGroupBetweenMarkersCoarse_Internal(nint @this, FName InSyncGroupName, FName PreviousMarker, FName NextMarker, bool bRespectMarkerOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __IsContainExtraRibbonAnims_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IKInfoLerpProcess_Internal(nint @this, in float DeltaTime, in float HipLerpSpeed, in FRotator QuatInverse, in FVector OverallOffsetLocation, ref FVector OverallOffsetLocationBeUsed, ref FVector LFootOffsetRelativeLocation, ref FVector LFootNormalRelativeDirection, in FVector LFootOffsetLocation, in FVector LFootNormalDirection, ref FVector RFootOffsetRelativeLocation, ref FVector RFootNormalRelativeDirection, in FVector RFootOffsetLocation, in FVector RFootNormalDirection, ref FVector LHandOffsetRelativeLocation, ref FVector LHandNormalRelativeDirection, in FVector LHandOffsetLocation, in FVector LHandNormalDirection, ref FVector RHandOffsetRelativeLocation, ref FVector RHandNormalRelativeDirection, in FVector RHandOffsetLocation, in FVector RHandNormalDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GroundIKProcess_Internal(nint @this, in FVector MeshWorldLocation, in float DegMovementSlop, ref nint Character, ref nint Mesh, in bool bUpHill, in bool bDownHill, in float Speed, in bool HasMoveInput, ref bool bLFootNeedIK, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, nint LFootHitResult, ref bool bRFootNeedIK, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, nint RFootHitResult, bool UseCurveFootLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetStateMachineCurrentStatesString_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDebugAnimNodeString_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FreezeExtraFollowAtWorldTransform_Internal(nint @this, in FTransform WorldTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClimbIKProcess_Internal(nint @this, nint AnimInstance, in FVector MeshWorldLocation, in FRotator QuatInverse, in bool IsClimbExitState, ref FVector OverallOffsetLocation, ref float ClimbIK, ref nint Character, ref nint Mesh, in float ClimbRadius, in FVector LFootOffsetRelativeLocation, ref FVector LFootCachedLocation, ref FVector LFootCachedNormal, ref FVector LFootOffsetLocation, ref FVector LFootNormalDirection, ref float LFootPrevFrameAlpha, in FVector RFootOffsetRelativeLocation, ref FVector RFootCachedLocation, ref FVector RFootCachedNormal, ref FVector RFootOffsetLocation, ref FVector RFootNormalDirection, ref float RFootPrevFrameAlpha, in FVector LHandOffsetRelativeLocation, ref FVector LHandCachedLocation, ref FVector LHandCachedNormal, ref FVector LHandOffsetLocation, ref FVector LHandNormalDirection, ref float LHandPrevFrameAlpha, in FVector RHandOffsetRelativeLocation, ref FVector RHandCachedLocation, ref FVector RHandCachedNormal, ref FVector RHandOffsetLocation, ref FVector RHandNormalDirection, ref float RHandPrevFrameAlpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalucateClimbOffset_Internal(nint @this, ref nint Character, in FVector IKDirection, in FVector OffsetRelativeLocation, in FVector BoneLocation, float OffsetCorrection, float TraceRadius, in FVector MeshWorldLocation, in FRotator QuatInverse, ref FVector CachedLocation, ref FVector CachedNormal, in float IKCurveValue, in float ClimbRadius, ref float PrevFrameAlpha, ref FVector OutOffset, ref FVector OutNormal, ref bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __CalculateWalkRunMixed_Internal(nint @this, in int MoveState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __CalculateStepLengthMixed_Internal(nint @this, nint Character, ref nint AngleToStepLength, ref nint WalkCurve, ref nint RunCurve, in float Speed, in float Slop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __CalculateStandRate_Internal(nint @this, ref nint AngleToStepFrequency, in float Slop, in float Speed, in float AnimWalkSpeed, in float AnimRunSpeed, in float SprintSpeed, in float StepLengthMix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalculateSpeedMixed_Internal(nint @this, in FRotator RoleRotator, in FRotator AdditiveRotator, in FVector Speed, nint Character, ref nint Curve, in float DeltaTime, ref float CachedPercentFB, ref float CachedPercentLR, ref FVeloctiyBlend VelocityBlend);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __CalculateRelativeAcceleration_Internal(nint @this, in FVector Speed, in FVector Acceleration, in FRotator RoleRotator, nint Character);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __CalculateAimMixed_Internal(nint @this, in FVector Speed, in FRotator RoleRotator, nint Character);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindVarToCharacter_Internal(nint @this, ref FVector VelocityRef, ref FVector ActorForwardVectorRef, ref FRotator ActorRotationRef, ref FRotator ControlRotationRef, ref FVector CurrentAccelerationRef, ref bool bMoveBlockRef);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindEnumToRoleAnimInstance_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindComponentVarToAnimInstance_Internal(nint @this, nint Component, in FString ComponentVarName, in FString InstanceVarName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindBooleanVarToTag_Internal(nint @this, ref bool BooleanVarRef, FGameplayTag Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindBooleanVarToActorTag_Internal(nint @this, ref bool BooleanVarRef, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __AngleConversion_Internal(nint @this, in float Angle);

	static UKuroAnimInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimInstance");
	}

	protected UKuroAnimInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
