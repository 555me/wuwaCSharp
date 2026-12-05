using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiSubsystem")]
[UnrealStructLayout(1408, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1408)]
public class UKuroCrowdAiSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __WasBoidControlledByCrowdAi_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __UpdateDebugNavMeshEdges_FunctionParams
	{
		[FieldOffset(0)]
		public FBox Range;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetWatchingBoidAndJoinGroup_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public int WatchingBoidId;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetBoidTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(16)]
		public FTransform NewTransform;

		[FieldOffset(64)]
		public bool bTeleport;

		[FieldOffset(65)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __SetBoidScale_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public FVector NewScale;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetBoidControlledByCrowdAi_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public bool Enable;

		[FieldOffset(5)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetBoidAppearanceInfo_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(8)]
		public byte CustomDataArray;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RemoveBoid_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public bool bForce;

		[FieldOffset(5)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 36)]
	protected ref struct __QueryUsablePositionForBoid_FunctionParams
	{
		[FieldOffset(0)]
		public FVector QueryPosition;

		[FieldOffset(12)]
		public float QueryRadius;

		[FieldOffset(16)]
		public float BoidRadius;

		[FieldOffset(20)]
		public int MaxTryCount;

		[FieldOffset(24)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __NotifyBoidsMoveTo_FunctionParams
	{
		[FieldOffset(0)]
		public FVector NewLocation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetBoidVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetBoidTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(16)]
		public FTransform __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetBoidLastVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public FVector __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetBoidLastTransform_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(16)]
		public FTransform __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetBoidGroupId_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllGroupIds_FunctionParams
	{
		[FieldOffset(0)]
		public byte OutGroupIds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __EnableDebugMode_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EnableBoidIdlePerform_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public bool bEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __ChangeGroupWatchingBoid_FunctionParams
	{
		[FieldOffset(0)]
		public int GroupId;

		[FieldOffset(4)]
		public int BoidId;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __BoidStopAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public int AnimIndex;

		[FieldOffset(8)]
		public bool bImmediately;

		[FieldOffset(9)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __BoidPlayAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public int BoidId;

		[FieldOffset(4)]
		public int AnimIndex;

		[FieldOffset(8)]
		public float PlayRate;

		[FieldOffset(12)]
		public float StartPos;

		[FieldOffset(16)]
		public bool bIsLoop;

		[FieldOffset(17)]
		public bool __Result;
	}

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

	private static nint __WasBoidControlledByCrowdAi_NativeFunctionPtr;

	private static nint __UpdateDebugNavMeshEdges_NativeFunctionPtr;

	private static nint __SetWatchingBoidAndJoinGroup_NativeFunctionPtr;

	private static nint __SetBoidTransform_NativeFunctionPtr;

	private static nint __SetBoidScale_NativeFunctionPtr;

	private static nint __SetBoidControlledByCrowdAi_NativeFunctionPtr;

	private static nint __SetBoidAppearanceInfo_NativeFunctionPtr;

	private static nint __RemoveBoid_NativeFunctionPtr;

	private static nint __QueryUsablePositionForBoid_NativeFunctionPtr;

	private static nint __NotifyBoidsMoveTo_NativeFunctionPtr;

	private static nint __NotifyBoidsAround_NativeFunctionPtr;

	private static nint __GetBoidVelocity_NativeFunctionPtr;

	private static nint __GetBoidTransform_NativeFunctionPtr;

	private static nint __GetBoidLastVelocity_NativeFunctionPtr;

	private static nint __GetBoidLastTransform_NativeFunctionPtr;

	private static nint __GetBoidGroupId_NativeFunctionPtr;

	private static nint __GetAllGroupIds_NativeFunctionPtr;

	private static nint __EnableDebugMode_NativeFunctionPtr;

	private static nint __EnableBoidIdlePerform_NativeFunctionPtr;

	private static nint __ChangeGroupWatchingBoid_NativeFunctionPtr;

	private static nint __BoidStopAnimation_NativeFunctionPtr;

	private static nint __BoidPlayAnimation_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe bool WasBoidControlledByCrowdAi(int BoidId)
	{
		__WasBoidControlledByCrowdAi_FunctionParams* ptr = (__WasBoidControlledByCrowdAi_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__WasBoidControlledByCrowdAi_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __WasBoidControlledByCrowdAi_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void UpdateDebugNavMeshEdges(in FBox Range)
	{
		__UpdateDebugNavMeshEdges_FunctionParams* ptr = (__UpdateDebugNavMeshEdges_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateDebugNavMeshEdges_NativeFunctionPtr, ptr);
		ptr->Range = Range;
		UnrealReflectionUtils.CallUFunction(NativePtr, __UpdateDebugNavMeshEdges_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int SetWatchingBoidAndJoinGroup(int BoidId, int WatchingBoidId)
	{
		__SetWatchingBoidAndJoinGroup_FunctionParams* ptr = (__SetWatchingBoidAndJoinGroup_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetWatchingBoidAndJoinGroup_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->WatchingBoidId = WatchingBoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetWatchingBoidAndJoinGroup_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SetBoidTransform(int BoidId, in FTransform NewTransform, bool bTeleport = false)
	{
		__SetBoidTransform_FunctionParams* ptr = (__SetBoidTransform_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBoidTransform_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->NewTransform = NewTransform;
		ptr->bTeleport = bTeleport;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetBoidTransform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SetBoidScale(int BoidId, in FVector NewScale)
	{
		__SetBoidScale_FunctionParams* ptr = (__SetBoidScale_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBoidScale_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->NewScale = NewScale;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetBoidScale_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SetBoidControlledByCrowdAi(int BoidId, bool Enable)
	{
		__SetBoidControlledByCrowdAi_FunctionParams* ptr = (__SetBoidControlledByCrowdAi_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBoidControlledByCrowdAi_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetBoidControlledByCrowdAi_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SetBoidAppearanceInfo(int BoidId, ref TArray<float>? CustomDataArray)
	{
		__SetBoidAppearanceInfo_FunctionParams* ptr = (__SetBoidAppearanceInfo_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBoidAppearanceInfo_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		TArray<float>? obj = CustomDataArray;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->CustomDataArray));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetBoidAppearanceInfo_NativeFunctionPtr, ptr);
		CustomDataArray?.MoveAssign((nint)(&ptr->CustomDataArray));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SetBoidAppearanceInfo_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe bool RemoveBoid(int BoidId, bool bForce = false)
	{
		__RemoveBoid_FunctionParams* ptr = (__RemoveBoid_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveBoid_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->bForce = bForce;
		UnrealReflectionUtils.CallUFunction(NativePtr, __RemoveBoid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector QueryUsablePositionForBoid(in FVector QueryPosition, float QueryRadius, float BoidRadius, int MaxTryCount = 8)
	{
		__QueryUsablePositionForBoid_FunctionParams* ptr = (__QueryUsablePositionForBoid_FunctionParams*)(((long)stackalloc byte[51] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__QueryUsablePositionForBoid_NativeFunctionPtr, ptr);
		ptr->QueryPosition = QueryPosition;
		ptr->QueryRadius = QueryRadius;
		ptr->BoidRadius = BoidRadius;
		ptr->MaxTryCount = MaxTryCount;
		UnrealReflectionUtils.CallUFunction(NativePtr, __QueryUsablePositionForBoid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void NotifyBoidsMoveTo(in FVector NewLocation)
	{
		__NotifyBoidsMoveTo_FunctionParams* ptr = (__NotifyBoidsMoveTo_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__NotifyBoidsMoveTo_NativeFunctionPtr, ptr);
		ptr->NewLocation = NewLocation;
		UnrealReflectionUtils.CallUFunction(NativePtr, __NotifyBoidsMoveTo_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void NotifyBoidsAround()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __NotifyBoidsAround_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe FVector GetBoidVelocity(int BoidId)
	{
		__GetBoidVelocity_FunctionParams* ptr = (__GetBoidVelocity_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBoidVelocity_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetBoidVelocity_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FTransform GetBoidTransform(int BoidId)
	{
		__GetBoidTransform_FunctionParams* ptr = (__GetBoidTransform_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBoidTransform_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetBoidTransform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FVector GetBoidLastVelocity(int BoidId)
	{
		__GetBoidLastVelocity_FunctionParams* ptr = (__GetBoidLastVelocity_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBoidLastVelocity_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetBoidLastVelocity_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe FTransform GetBoidLastTransform(int BoidId)
	{
		__GetBoidLastTransform_FunctionParams* ptr = (__GetBoidLastTransform_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBoidLastTransform_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetBoidLastTransform_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetBoidGroupId(int BoidId)
	{
		__GetBoidGroupId_FunctionParams* ptr = (__GetBoidGroupId_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBoidGroupId_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetBoidGroupId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void GetAllGroupIds(ref TArray<int>? OutGroupIds)
	{
		__GetAllGroupIds_FunctionParams* ptr = (__GetAllGroupIds_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllGroupIds_NativeFunctionPtr, ptr);
		TArray<int>? obj = OutGroupIds;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutGroupIds));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllGroupIds_NativeFunctionPtr, ptr);
		OutGroupIds?.MoveAssign((nint)(&ptr->OutGroupIds));
		UnrealReflectionUtils.DestroyStruct(__GetAllGroupIds_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void EnableDebugMode(bool Enable)
	{
		__EnableDebugMode_FunctionParams* ptr = (__EnableDebugMode_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableDebugMode_NativeFunctionPtr, ptr);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __EnableDebugMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void EnableBoidIdlePerform(int BoidId, bool bEnable)
	{
		__EnableBoidIdlePerform_FunctionParams* ptr = (__EnableBoidIdlePerform_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableBoidIdlePerform_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __EnableBoidIdlePerform_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool ChangeGroupWatchingBoid(int GroupId, int BoidId)
	{
		__ChangeGroupWatchingBoid_FunctionParams* ptr = (__ChangeGroupWatchingBoid_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ChangeGroupWatchingBoid_NativeFunctionPtr, ptr);
		ptr->GroupId = GroupId;
		ptr->BoidId = BoidId;
		UnrealReflectionUtils.CallUFunction(NativePtr, __ChangeGroupWatchingBoid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool BoidStopAnimation(int BoidId, int AnimIndex, bool bImmediately = true)
	{
		__BoidStopAnimation_FunctionParams* ptr = (__BoidStopAnimation_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BoidStopAnimation_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->AnimIndex = AnimIndex;
		ptr->bImmediately = bImmediately;
		UnrealReflectionUtils.CallUFunction(NativePtr, __BoidStopAnimation_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool BoidPlayAnimation(int BoidId, int AnimIndex, float PlayRate = 1f, float StartPos = 0f, bool bIsLoop = false)
	{
		__BoidPlayAnimation_FunctionParams* ptr = (__BoidPlayAnimation_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BoidPlayAnimation_NativeFunctionPtr, ptr);
		ptr->BoidId = BoidId;
		ptr->AnimIndex = AnimIndex;
		ptr->PlayRate = PlayRate;
		ptr->StartPos = StartPos;
		ptr->bIsLoop = bIsLoop;
		UnrealReflectionUtils.CallUFunction(NativePtr, __BoidPlayAnimation_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroCrowdAiSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCrowdAi.KuroCrowdAiSubsystem");
	}

	protected UKuroCrowdAiSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
