using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollActor.BP_DollActor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DollActor_C : AKuroBPActor, IUnrealUObject, IUnrealObject, IBPI_DollActor_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetSimulatePhysics_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TogglePlayIdleAnim_FunctionParams
	{
		[FieldOffset(0)]
		public bool toggle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 288)]
	protected ref struct __EnableRagdoll_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __SetPermanentEffect_FunctionParams
	{
		[FieldOffset(0)]
		public bool Visibility;

		[FieldOffset(8)]
		public FString Reason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PlayGrabEffectByLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __SetVisible_FunctionParams
	{
		[FieldOffset(0)]
		public bool ToggleVisibility;

		[FieldOffset(1)]
		public bool TogglePhysics;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PlayGrabEffect_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEndless;

		[FieldOffset(8)]
		public FVectorDouble Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetPhysicsParameters_FunctionParams
	{
		[FieldOffset(0)]
		public float AngularDamping;

		[FieldOffset(4)]
		public float LineraDamping;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TogglePlayShow_FunctionParams
	{
		[FieldOffset(0)]
		public bool Toggle;

		[FieldOffset(4)]
		public float PlayRate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TogglePlayGrabAnim_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;

		[FieldOffset(4)]
		public float Rate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __PlayGrabEffectByTransform_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEndless;

		[FieldOffset(16)]
		public FTransformDouble Transform;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollActor.BP_DollActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnBeginPlay__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_PermanentEffect1;

	internal static int __PropertyOffset_PermanentEffect;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_GrabEffect;

	internal static int __PropertyOffset_GrabEndlessEffect;

	internal static int __PropertyOffset_SpawnEffect;

	internal static int __PropertyOffset_MainDoll;

	internal static int __PropertyOffset_DollIdleAnim;

	internal static int __PropertyOffset_DollGrabAnim;

	internal static int __PropertyOffset_OnBeginPlay;

	private OnBeginPlay? _OnBeginPlay;

	private static nint __SetSimulatePhysics_NativeFunctionPtr;

	private static nint __PlayGrabAnim_NativeFunctionPtr;

	private static nint __TogglePlayIdleAnim_NativeFunctionPtr;

	private static nint __EnableRagdoll_NativeFunctionPtr;

	private static nint __SetPermanentEffect_NativeFunctionPtr;

	private static nint __PlayGrabEffectByLocation_NativeFunctionPtr;

	private static nint __PlayTimeEffect_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __SetVisible_NativeFunctionPtr;

	private static nint __PlayGrabEffect_NativeFunctionPtr;

	private static nint __PlaySpawnEffect_NativeFunctionPtr;

	private static nint __SetPhysicsParameters_NativeFunctionPtr;

	private static nint __ResetPhysics_NativeFunctionPtr;

	private static nint __TogglePlayShow_NativeFunctionPtr;

	private static nint __TogglePlayGrabAnim_NativeFunctionPtr;

	private static nint __PlayGrabEffectByTransform_NativeFunctionPtr;

	public unsafe UChildActorComponent? PermanentEffect1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PermanentEffect1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PermanentEffect1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UChildActorComponent? PermanentEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PermanentEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PermanentEffect), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public TSoftObjectPtr<EffectModelGroup> GrabEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_GrabEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GrabEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> GrabEndlessEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_GrabEndlessEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GrabEndlessEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<EffectModelGroup> SpawnEffect
	{
		get
		{
			return new TSoftObjectPtr<EffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe bool MainDoll
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDoll);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MainDoll) = value;
		}
	}

	public unsafe UAnimSequence? DollIdleAnim
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DollIdleAnim));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DollIdleAnim), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAnimSequence? DollGrabAnim
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequence>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DollGrabAnim));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DollGrabAnim), (IUnrealUObject)(object)value);
		}
	}

	public OnBeginPlay OnBeginPlay
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnBeginPlay ?? (_OnBeginPlay = new OnBeginPlay(((UnrealObject)this).NativePtr + __PropertyOffset_OnBeginPlay, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnBeginPlay, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollActor.BP_DollActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DollActor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DollActor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetSimulatePhysics(bool Enable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetSimulatePhysics_FunctionParams* ptr = (__SetSimulatePhysics_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetSimulatePhysics_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetSimulatePhysics_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayGrabAnim()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayGrabAnim_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TogglePlayIdleAnim(bool toggle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TogglePlayIdleAnim_FunctionParams* ptr = (__TogglePlayIdleAnim_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TogglePlayIdleAnim_NativeFunctionPtr), (void*)ptr, 1);
		ptr->toggle = toggle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TogglePlayIdleAnim_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnableRagdoll(bool Enable)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__EnableRagdoll_FunctionParams* ptr = (__EnableRagdoll_FunctionParams*)(((long)stackalloc byte[303] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EnableRagdoll_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnableRagdoll_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPermanentEffect(bool Visibility, string Reason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		__SetPermanentEffect_FunctionParams* ptr = (__SetPermanentEffect_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPermanentEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Visibility = Visibility;
		FString.CopyFrom((void*)(&ptr->Reason), Reason);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPermanentEffect_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPermanentEffect_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayGrabEffectByLocation(FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffectByLocation_FunctionParams* ptr = (__PlayGrabEffectByLocation_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayGrabEffectByLocation_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayGrabEffectByLocation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayTimeEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayTimeEffect_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void SetVisible(bool ToggleVisibility, bool TogglePhysics)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetVisible_FunctionParams* ptr = (__SetVisible_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetVisible_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ToggleVisibility = ToggleVisibility;
		ptr->TogglePhysics = TogglePhysics;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetVisible_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayGrabEffect(bool IsEndless, FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffect_FunctionParams* ptr = (__PlayGrabEffect_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayGrabEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEndless = IsEndless;
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayGrabEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlaySpawnEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlaySpawnEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPhysicsParameters(float AngularDamping, float LineraDamping)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPhysicsParameters_FunctionParams* ptr = (__SetPhysicsParameters_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPhysicsParameters_NativeFunctionPtr), (void*)ptr, 1);
		ptr->AngularDamping = AngularDamping;
		ptr->LineraDamping = LineraDamping;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPhysicsParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ResetPhysics()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ResetPhysics_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TogglePlayShow(bool Toggle, float PlayRate)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TogglePlayShow_FunctionParams* ptr = (__TogglePlayShow_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TogglePlayShow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Toggle = Toggle;
		ptr->PlayRate = PlayRate;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TogglePlayShow_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TogglePlayGrabAnim(bool Enable, float Rate)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TogglePlayGrabAnim_FunctionParams* ptr = (__TogglePlayGrabAnim_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TogglePlayGrabAnim_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable = Enable;
		ptr->Rate = Rate;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TogglePlayGrabAnim_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayGrabEffectByTransform(bool IsEndless, FTransformDouble Transform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffectByTransform_FunctionParams* ptr = (__PlayGrabEffectByTransform_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayGrabEffectByTransform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEndless = IsEndless;
		Unsafe.Write(&ptr->Transform, Transform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayGrabEffectByTransform_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_DollActor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
