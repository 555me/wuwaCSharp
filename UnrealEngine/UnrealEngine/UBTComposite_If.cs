using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.BTComposite_If")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public abstract class UBTComposite_If : UBTCompositeNode, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PerformConditionCheckAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PerformConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;

		[FieldOffset(8)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroAI.BTComposite_If";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual bool PerformConditionCheckAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		return __PerformConditionCheckAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? OwnerController, APawn? ControlledPawn)
	{
		return __PerformConditionCheckAI_Implementation_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool PerformConditionCheck(AActor? OwnerActor)
	{
		return __PerformConditionCheck_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool PerformConditionCheck_Implementation(AActor? OwnerActor)
	{
		return __PerformConditionCheck_Implementation_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheckAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheckAI_Implementation_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheck_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheck_Implementation_Internal(nint @this, nint OwnerActor);

	static UBTComposite_If()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAI.BTComposite_If");
	}

	protected UBTComposite_If()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTComposite_If(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
