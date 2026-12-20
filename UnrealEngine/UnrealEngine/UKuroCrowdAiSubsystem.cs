using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiSubsystem")]
[UnrealStructLayout(1408, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1408)]
public class UKuroCrowdAiSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GroupSplitRadius;

	internal static int __PropertyOffset_GroupNavigationInterval;

	internal static int __PropertyOffset_PauseSeekMinDist;

	internal static int __PropertyOffset_PauseSeekMaxTime;

	internal static int __PropertyOffset_PauseSeekMaxSpeed;

	internal static int __PropertyOffset_bEnableFollowLimitation;

	internal static int __PropertyOffset_FanWingEdgesAngle;

	internal static int __PropertyOffset_FanWingEdgesLen;

	internal static int __PropertyOffset_FanBottomEdgeHalfLen;

	internal static int __PropertyOffset_FanBottomEdgeDistToWatchingBoid;

	internal static int __PropertyOffset_BornDelayMaxTime;

	internal static int __PropertyOffset_DestroyDelayMaxTime;

	internal static int __PropertyOffset_bEnableTeleport;

	internal static int __PropertyOffset_TeleportMinPlanarDist;

	internal static int __PropertyOffset_TeleportMinVerticalDist;

	internal static int __PropertyOffset_PauseTeleportMaxPlanarSpeed;

	internal static int __PropertyOffset_TeleportMinTime;

	internal static int __PropertyOffset_TeleportMaxTime;

	internal static int __PropertyOffset_TeleportTargetMaxRadius;

	internal static int __PropertyOffset_TeleportTargetMinRadius;

	internal static int __PropertyOffset_TeleportTryCount;

	internal static int __PropertyOffset_bStickToGround;

	public unsafe float GroupSplitRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroupSplitRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroupSplitRadius) = value;
		}
	}

	public unsafe float GroupNavigationInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroupNavigationInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroupNavigationInterval) = value;
		}
	}

	public unsafe float PauseSeekMinDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PauseSeekMinDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PauseSeekMinDist) = value;
		}
	}

	public unsafe float PauseSeekMaxTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PauseSeekMaxTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PauseSeekMaxTime) = value;
		}
	}

	public unsafe float PauseSeekMaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PauseSeekMaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PauseSeekMaxSpeed) = value;
		}
	}

	public unsafe bool bEnableFollowLimitation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableFollowLimitation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableFollowLimitation) = value;
		}
	}

	public unsafe float FanWingEdgesAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FanWingEdgesAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FanWingEdgesAngle) = value;
		}
	}

	public unsafe float FanWingEdgesLen
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FanWingEdgesLen);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FanWingEdgesLen) = value;
		}
	}

	public unsafe float FanBottomEdgeHalfLen
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FanBottomEdgeHalfLen);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FanBottomEdgeHalfLen) = value;
		}
	}

	public unsafe float FanBottomEdgeDistToWatchingBoid
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FanBottomEdgeDistToWatchingBoid);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FanBottomEdgeDistToWatchingBoid) = value;
		}
	}

	public unsafe float BornDelayMaxTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BornDelayMaxTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BornDelayMaxTime) = value;
		}
	}

	public unsafe float DestroyDelayMaxTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DestroyDelayMaxTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DestroyDelayMaxTime) = value;
		}
	}

	public unsafe bool bEnableTeleport
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableTeleport);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableTeleport) = value;
		}
	}

	public unsafe float TeleportMinPlanarDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportMinPlanarDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportMinPlanarDist) = value;
		}
	}

	public unsafe float TeleportMinVerticalDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportMinVerticalDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportMinVerticalDist) = value;
		}
	}

	public unsafe float PauseTeleportMaxPlanarSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PauseTeleportMaxPlanarSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PauseTeleportMaxPlanarSpeed) = value;
		}
	}

	public unsafe float TeleportMinTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportMinTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportMinTime) = value;
		}
	}

	public unsafe float TeleportMaxTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportMaxTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportMaxTime) = value;
		}
	}

	public unsafe float TeleportTargetMaxRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportTargetMaxRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportTargetMaxRadius) = value;
		}
	}

	public unsafe float TeleportTargetMinRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportTargetMinRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportTargetMinRadius) = value;
		}
	}

	public unsafe int TeleportTryCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TeleportTryCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TeleportTryCount) = value;
		}
	}

	public unsafe bool bStickToGround
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStickToGround);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStickToGround) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCrowdAiSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCrowdAiSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool WasBoidControlledByCrowdAi(int BoidId)
	{
		return __WasBoidControlledByCrowdAi_Internal(NativePtr, BoidId);
	}

	public void UpdateDebugNavMeshEdges(in FBox Range)
	{
		__UpdateDebugNavMeshEdges_Internal(NativePtr, in Range);
	}

	public int SetWatchingBoidAndJoinGroup(int BoidId, int WatchingBoidId)
	{
		return __SetWatchingBoidAndJoinGroup_Internal(NativePtr, BoidId, WatchingBoidId);
	}

	public unsafe bool SetBoidTransform(int BoidId, in FTransform NewTransform, bool bTeleport = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		return __SetBoidTransform_Internal(NativePtr, BoidId, in reference, bTeleport);
	}

	public bool SetBoidScale(int BoidId, in FVector NewScale)
	{
		return __SetBoidScale_Internal(NativePtr, BoidId, in NewScale);
	}

	public bool SetBoidControlledByCrowdAi(int BoidId, bool Enable)
	{
		return __SetBoidControlledByCrowdAi_Internal(NativePtr, BoidId, Enable);
	}

	public bool SetBoidAppearanceInfo(int BoidId, ref TArray<float>? CustomDataArray)
	{
		return __SetBoidAppearanceInfo_Internal(NativePtr, BoidId, (CustomDataArray ?? new TArray<float>()).NativePtr);
	}

	public bool RemoveBoid(int BoidId, bool bForce = false)
	{
		return __RemoveBoid_Internal(NativePtr, BoidId, bForce);
	}

	public FVector QueryUsablePositionForBoid(in FVector QueryPosition, float QueryRadius, float BoidRadius, int MaxTryCount = 8)
	{
		return __QueryUsablePositionForBoid_Internal(NativePtr, in QueryPosition, QueryRadius, BoidRadius, MaxTryCount);
	}

	public void NotifyBoidsMoveTo(in FVector NewLocation)
	{
		__NotifyBoidsMoveTo_Internal(NativePtr, in NewLocation);
	}

	public void NotifyBoidsAround()
	{
		__NotifyBoidsAround_Internal(NativePtr);
	}

	public FVector GetBoidVelocity(int BoidId)
	{
		return __GetBoidVelocity_Internal(NativePtr, BoidId);
	}

	public FTransform GetBoidTransform(int BoidId)
	{
		return __GetBoidTransform_Internal(NativePtr, BoidId);
	}

	public FVector GetBoidLastVelocity(int BoidId)
	{
		return __GetBoidLastVelocity_Internal(NativePtr, BoidId);
	}

	public FTransform GetBoidLastTransform(int BoidId)
	{
		return __GetBoidLastTransform_Internal(NativePtr, BoidId);
	}

	public int GetBoidGroupId(int BoidId)
	{
		return __GetBoidGroupId_Internal(NativePtr, BoidId);
	}

	public void GetAllGroupIds(ref TArray<int>? OutGroupIds)
	{
		__GetAllGroupIds_Internal(NativePtr, (OutGroupIds ?? new TArray<int>()).NativePtr);
	}

	public void EnableDebugMode(bool Enable)
	{
		__EnableDebugMode_Internal(NativePtr, Enable);
	}

	public void EnableBoidIdlePerform(int BoidId, bool bEnable)
	{
		__EnableBoidIdlePerform_Internal(NativePtr, BoidId, bEnable);
	}

	public bool ChangeGroupWatchingBoid(int GroupId, int BoidId)
	{
		return __ChangeGroupWatchingBoid_Internal(NativePtr, GroupId, BoidId);
	}

	public bool BoidStopAnimation(int BoidId, int AnimIndex, bool bImmediately = true)
	{
		return __BoidStopAnimation_Internal(NativePtr, BoidId, AnimIndex, bImmediately);
	}

	public bool BoidPlayAnimation(int BoidId, int AnimIndex, float PlayRate = 1f, float StartPos = 0f, bool bIsLoop = false)
	{
		return __BoidPlayAnimation_Internal(NativePtr, BoidId, AnimIndex, PlayRate, StartPos, bIsLoop);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasBoidControlledByCrowdAi_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateDebugNavMeshEdges_Internal(nint @this, in FBox Range);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SetWatchingBoidAndJoinGroup_Internal(nint @this, int BoidId, int WatchingBoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoidTransform_Internal(nint @this, int BoidId, in FTransform NewTransform, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoidScale_Internal(nint @this, int BoidId, in FVector NewScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoidControlledByCrowdAi_Internal(nint @this, int BoidId, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoidAppearanceInfo_Internal(nint @this, int BoidId, nint CustomDataArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveBoid_Internal(nint @this, int BoidId, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __QueryUsablePositionForBoid_Internal(nint @this, in FVector QueryPosition, float QueryRadius, float BoidRadius, int MaxTryCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyBoidsMoveTo_Internal(nint @this, in FVector NewLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NotifyBoidsAround_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetBoidVelocity_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetBoidTransform_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetBoidLastVelocity_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetBoidLastTransform_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetBoidGroupId_Internal(nint @this, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllGroupIds_Internal(nint @this, nint OutGroupIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableDebugMode_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableBoidIdlePerform_Internal(nint @this, int BoidId, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ChangeGroupWatchingBoid_Internal(nint @this, int GroupId, int BoidId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoidStopAnimation_Internal(nint @this, int BoidId, int AnimIndex, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoidPlayAnimation_Internal(nint @this, int BoidId, int AnimIndex, float PlayRate, float StartPos, bool bIsLoop);

	static UKuroCrowdAiSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiSubsystem");
	}

	protected UKuroCrowdAiSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
