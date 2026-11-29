using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SnowCoverInteraction.BluePrints;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent_NPC.BP_SnowTrailComponent_NPC_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SnowTrailComponent_NPC_C : UKuroBPActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __UpdateDeltaTime_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __RegisterTrailComp_FunctionParams
	{
		[FieldOffset(0)]
		public float Radius;

		[FieldOffset(4)]
		public float Depth;

		[FieldOffset(8)]
		public float Hardness;

		[FieldOffset(12)]
		public float TrailRotation;

		[FieldOffset(16)]
		public FVector TrailLocation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent_NPC.BP_SnowTrailComponent_NPC_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UseActorPos;

	internal static int __PropertyOffset_UseSimplePrint;

	internal static int __PropertyOffset_NFrame;

	internal static int __PropertyOffset_Hardness;

	internal static int __PropertyOffset_RayLength;

	internal static int __PropertyOffset_TrailRadius;

	internal static int __PropertyOffset_DistanceTraveld2D;

	internal static int __PropertyOffset_LastUpdateLocation;

	internal static int __PropertyOffset_LastCheckLocation;

	internal static int __PropertyOffset_BoneNameList;

	private TArray<FName>? _BoneNameList;

	internal static int __PropertyOffset_BoneTransOffset;

	internal static int __PropertyOffset_SelfEnable;

	internal static int __PropertyOffset_FrameConter;

	internal static int __PropertyOffset_SkeletalMesh;

	private static nint __UpdateDeltaTime_NativeFunctionPtr;

	private static nint __SnowCollisionActor_NativeFunctionPtr;

	private static nint __SnowCollisionBone_NativeFunctionPtr;

	private static nint __RegisterTrailComp_NativeFunctionPtr;

	private static nint __FindTrailManager_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe bool UseActorPos
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseActorPos);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseActorPos) = value;
		}
	}

	public unsafe bool UseSimplePrint
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimplePrint);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimplePrint) = value;
		}
	}

	public unsafe int NFrame
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NFrame);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NFrame) = value;
		}
	}

	public unsafe float Hardness
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hardness);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hardness) = value;
		}
	}

	public unsafe float RayLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayLength) = value;
		}
	}

	public unsafe float TrailRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrailRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TrailRadius) = value;
		}
	}

	public unsafe float DistanceTraveld2D
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceTraveld2D);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceTraveld2D) = value;
		}
	}

	public unsafe FVector LastUpdateLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastUpdateLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastUpdateLocation), value);
		}
	}

	public unsafe FVector LastCheckLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastCheckLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastCheckLocation), value);
		}
	}

	public TArray<FName> BoneNameList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BoneNameList ?? (_BoneNameList = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_BoneNameList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(BoneNameList, value);
		}
	}

	public unsafe FVector BoneTransOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneTransOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneTransOffset), value);
		}
	}

	public unsafe bool SelfEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfEnable) = value;
		}
	}

	public unsafe int FrameConter
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameConter);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrameConter) = value;
		}
	}

	public unsafe USkeletalMeshComponent? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent_NPC.BP_SnowTrailComponent_NPC_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SnowTrailComponent_NPC_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SnowTrailComponent_NPC_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateDeltaTime(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateDeltaTime_FunctionParams* ptr = (__UpdateDeltaTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateDeltaTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDeltaTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SnowCollisionActor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SnowCollisionActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SnowCollisionBone()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SnowCollisionBone_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RegisterTrailComp(float Radius, float Depth, float Hardness, float TrailRotation, FVector TrailLocation)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__RegisterTrailComp_FunctionParams* ptr = (__RegisterTrailComp_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RegisterTrailComp_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Radius = Radius;
		ptr->Depth = Depth;
		ptr->Hardness = Hardness;
		ptr->TrailRotation = TrailRotation;
		Unsafe.Write(&ptr->TrailLocation, TrailLocation);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RegisterTrailComp_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void FindTrailManager()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FindTrailManager_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_SnowTrailComponent_NPC_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
