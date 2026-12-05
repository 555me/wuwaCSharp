using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SnowCoverInteraction.BluePrints;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent.BP_SnowTrailComponent_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SnowTrailComponent_C : USceneComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UpdateDeltaTime_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CompareNewPointWeapon_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble V2;

		[FieldOffset(24)]
		public bool Valid;
	}

	[StructLayout(LayoutKind.Explicit, Size = 136)]
	protected ref struct __SnowCollisionEffect_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble AvailablePoint;

		[FieldOffset(24)]
		public float TrailRadius;

		[FieldOffset(28)]
		public float TrailDepth;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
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

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __OnWeaponInteraction_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble OriginPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public int Id;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent.BP_SnowTrailComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UseActorPos;

	internal static int __PropertyOffset_UseEffect;

	internal static int __PropertyOffset_UseSimplePrint;

	internal static int __PropertyOffset_NFrame;

	internal static int __PropertyOffset_Hardness;

	internal static int __PropertyOffset_RayLength;

	internal static int __PropertyOffset_TrailRadius;

	internal static int __PropertyOffset_DistanceTraveld2D;

	internal static int __PropertyOffset_LastUpdateLocation;

	internal static int __PropertyOffset_LastCheckLocation;

	internal static int __PropertyOffset_BoneName;

	internal static int __PropertyOffset_BoneTransOffset;

	internal static int __PropertyOffset_BoneLocation;

	internal static int __PropertyOffset_Config;

	internal static int __PropertyOffset_Height;

	internal static int __PropertyOffset_BulletLastHitTime;

	internal static int __PropertyOffset_BulletHitList;

	private TArray<FVectorDouble>? _BulletHitList;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_BulletMaxConnectDistance;

	internal static int __PropertyOffset_BulletMinConnectDistance;

	internal static int __PropertyOffset_Step;

	internal static int __PropertyOffset_SelfEnable;

	internal static int __PropertyOffset_FrameConter;

	private static nint __UpdateDeltaTime_NativeFunctionPtr;

	private static nint __CompareNewPointWeapon_NativeFunctionPtr;

	private static nint __SnowCollisionEffect_NativeFunctionPtr;

	private static nint __SnowCollisionActor_NativeFunctionPtr;

	private static nint __SnowCollisionBone_NativeFunctionPtr;

	private static nint __RegisterTrailComp_NativeFunctionPtr;

	private static nint __FindTrailManager_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __OnWeaponInteraction_NativeFunctionPtr;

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

	public unsafe bool UseEffect
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseEffect);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseEffect) = value;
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

	public unsafe FName BoneName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName), value);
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

	public unsafe FVector BoneLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneLocation), value);
		}
	}

	public unsafe BP_SceneBattleInteract_C? Config
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_SceneBattleInteract_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Config));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Config), (IUnrealUObject)(object)value);
		}
	}

	public unsafe double Height
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Height);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Height) = value;
		}
	}

	public unsafe float BulletLastHitTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime) = value;
		}
	}

	public TArray<FVectorDouble> BulletHitList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletHitList ?? (_BulletHitList = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletHitList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(BulletHitList, value);
		}
	}

	public unsafe double Distance
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe double BulletMaxConnectDistance
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMaxConnectDistance);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMaxConnectDistance) = value;
		}
	}

	public unsafe double BulletMinConnectDistance
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMinConnectDistance);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMinConnectDistance) = value;
		}
	}

	public unsafe int Step
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Step);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Step) = value;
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

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SnowCoverInteraction/BluePrints/BP_SnowTrailComponent.BP_SnowTrailComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SnowTrailComponent_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SnowTrailComponent_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
		__UpdateDeltaTime_FunctionParams* ptr = (__UpdateDeltaTime_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateDeltaTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDeltaTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CompareNewPointWeapon(FVectorDouble V2, ref bool Valid)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__CompareNewPointWeapon_FunctionParams* ptr = (__CompareNewPointWeapon_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CompareNewPointWeapon_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->V2, V2);
		ptr->Valid = Valid;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CompareNewPointWeapon_NativeFunctionPtr, (void*)ptr);
		Valid = ptr->Valid;
	}

	[SkipLocalsInit]
	public unsafe virtual void SnowCollisionEffect(FVectorDouble AvailablePoint, float TrailRadius, float TrailDepth)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__SnowCollisionEffect_FunctionParams* ptr = (__SnowCollisionEffect_FunctionParams*)(((long)stackalloc byte[151] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SnowCollisionEffect_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->AvailablePoint, AvailablePoint);
		ptr->TrailRadius = TrailRadius;
		ptr->TrailDepth = TrailDepth;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SnowCollisionEffect_NativeFunctionPtr, (void*)ptr);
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
		__RegisterTrailComp_FunctionParams* ptr = (__RegisterTrailComp_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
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

	[SkipLocalsInit]
	public unsafe virtual void OnWeaponInteraction(FVectorDouble OriginPoint, BP_SceneBattleInteract_C? Config, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__OnWeaponInteraction_FunctionParams* ptr = (__OnWeaponInteraction_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnWeaponInteraction_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnWeaponInteraction_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_SnowTrailComponent_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
