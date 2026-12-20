using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Common;

[UnrealObjectPath("/Game/Aki/Character/NPC/Common/BP_BaseNPC.BP_BaseNPC_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BaseNPC_C : __TsBaseCharacter_InheritProxy, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __检查是否玩家攻击_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsAttack;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __通知AIC攻击结果_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsAttack;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __执行攻击处理_FunctionParams
	{
		[FieldOffset(0)]
		public bool Success;
	}

	[StructLayout(LayoutKind.Explicit, Size = 160)]
	protected ref struct __执行冲撞处理_FunctionParams
	{
		[FieldOffset(0)]
		public bool Success;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __通知AIC冲撞结果_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsImpact;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __设置硬直_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 184)]
	protected ref struct __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams
	{
		[FieldOffset(0)]
		public nint OverlappedComponent;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public int OtherBodyIndex;

		[FieldOffset(28)]
		public bool bFromSweep;

		[FieldOffset(32)]
		public byte SweepResult;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/NPC/Common/BP_BaseNPC.BP_BaseNPC_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HitCollision;

	internal static int __PropertyOffset_NavigationInvoker_0;

	internal static int __PropertyOffset_IsBeingImpacted;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_Strength;

	internal static int __PropertyOffset_IsBeingAttacked;

	internal static int __PropertyOffset_CanPlayerImpact;

	internal static int __PropertyOffset_CanPlayerAttack;

	internal static int __PropertyOffset_CanLookAtPlayer;

	internal static int __PropertyOffset_BornEffect;

	private FSoftObjectPath? _BornEffect;

	internal static int __PropertyOffset_CombineFaceMesh;

	internal static int __PropertyOffset_CanUpdateTextureFace;

	internal static int __PropertyOffset_IsEnableIK;

	internal static int __PropertyOffset_Npc_Asset;

	private static nint __检查是否玩家攻击_NativeFunctionPtr;

	private static nint __通知AIC攻击结果_NativeFunctionPtr;

	private static nint __执行攻击处理_NativeFunctionPtr;

	private static nint __执行冲撞处理_NativeFunctionPtr;

	private static nint __通知AIC冲撞结果_NativeFunctionPtr;

	private static nint __设置硬直_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __initAI_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr;

	private static nint __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr;

	public unsafe UBoxComponent? HitCollision
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCollision));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_HitCollision), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNavigationInvokerComponent? NavigationInvoker_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationInvokerComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationInvoker_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationInvoker_0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsBeingImpacted
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingImpacted);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingImpacted) = value;
		}
	}

	public unsafe float Direction
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction) = value;
		}
	}

	public unsafe float Strength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Strength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Strength) = value;
		}
	}

	public unsafe bool IsBeingAttacked
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingAttacked);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingAttacked) = value;
		}
	}

	public unsafe bool CanPlayerImpact
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanPlayerImpact);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanPlayerImpact) = value;
		}
	}

	public unsafe bool CanPlayerAttack
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanPlayerAttack);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanPlayerAttack) = value;
		}
	}

	public unsafe bool CanLookAtPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanLookAtPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanLookAtPlayer) = value;
		}
	}

	public FSoftObjectPath BornEffect
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _BornEffect;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_BornEffect, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_BornEffect = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BornEffect, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe USkeletalMeshComponent? CombineFaceMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CombineFaceMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CombineFaceMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool CanUpdateTextureFace
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanUpdateTextureFace);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanUpdateTextureFace) = value;
		}
	}

	public unsafe bool IsEnableIK
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnableIK);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnableIK) = value;
		}
	}

	public TSoftObjectPtr<UKuroNpcCombineAsset> Npc_Asset
	{
		get
		{
			return new TSoftObjectPtr<UKuroNpcCombineAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_Npc_Asset, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Npc_Asset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/Common/BP_BaseNPC.BP_BaseNPC_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BaseNPC_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BaseNPC_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 检查是否玩家攻击(ref bool IsAttack)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__检查是否玩家攻击_FunctionParams* ptr = (__检查是否玩家攻击_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__检查是否玩家攻击_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsAttack = IsAttack;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __检查是否玩家攻击_NativeFunctionPtr, (void*)ptr);
		IsAttack = ptr->IsAttack;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通知AIC攻击结果(bool IsAttack)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通知AIC攻击结果_FunctionParams* ptr = (__通知AIC攻击结果_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通知AIC攻击结果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsAttack = IsAttack;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通知AIC攻击结果_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 执行攻击处理(ref bool Success)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__执行攻击处理_FunctionParams* ptr = (__执行攻击处理_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行攻击处理_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Success = Success;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __执行攻击处理_NativeFunctionPtr, (void*)ptr);
		Success = ptr->Success;
	}

	[SkipLocalsInit]
	public unsafe virtual void 执行冲撞处理(ref bool Success)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__执行冲撞处理_FunctionParams* ptr = (__执行冲撞处理_FunctionParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__执行冲撞处理_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Success = Success;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __执行冲撞处理_NativeFunctionPtr, (void*)ptr);
		Success = ptr->Success;
	}

	[SkipLocalsInit]
	public unsafe virtual void 通知AIC冲撞结果(bool IsImpact)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__通知AIC冲撞结果_FunctionParams* ptr = (__通知AIC冲撞结果_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__通知AIC冲撞结果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsImpact = IsImpact;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __通知AIC冲撞结果_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置硬直(bool Value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__设置硬直_FunctionParams* ptr = (__设置硬直_FunctionParams*)(((long)stackalloc byte[18] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__设置硬直_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Value = Value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置硬直_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void initAI()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __initAI_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_1_ComponentEndOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature(UPrimitiveComponent? OverlappedComponent, AActor? OtherActor, UPrimitiveComponent? OtherComp, int OtherBodyIndex, bool bFromSweep, in FHitResult? SweepResult)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams* ptr = (__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_FunctionParams*)(((long)stackalloc byte[199] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OverlappedComponent = ((OverlappedComponent != null) ? ((UnrealObject)OverlappedComponent).NativePtr : IntPtr.Zero);
		ptr->OtherActor = ((OtherActor != null) ? ((UnrealObject)OtherActor).NativePtr : IntPtr.Zero);
		ptr->OtherComp = ((OtherComp != null) ? ((UnrealObject)OtherComp).NativePtr : IntPtr.Zero);
		ptr->OtherBodyIndex = OtherBodyIndex;
		ptr->bFromSweep = bFromSweep;
		if ((UnrealScriptStructProxy)(object)SweepResult != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->SweepResult), ((UnrealObject)SweepResult).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BndEvt__BP_BaseNPC_HitCollision_K2Node_ComponentBoundEvent_0_ComponentBeginOverlapSignature__DelegateSignature_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_BaseNPC_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
