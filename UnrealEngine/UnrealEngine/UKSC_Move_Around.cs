using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Move_Around")]
[UnrealStructLayout(552, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 552)]
public class UKSC_Move_Around : UKSC_Move, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Move_Around";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_Move_Around()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Move_Around(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetIndexInfo(int InTotalCount, int InAroundIndex)
	{
		__SetIndexInfo_Internal(NativePtr, InTotalCount, InAroundIndex);
	}

	public void SetBasis(in FVector? InBasisX = null, in FVector? InBasisY = null, in FVector? InBasisZ = null)
	{
		__SetBasis_Internal(NativePtr, InBasisX ?? new FVector(1f, 0f, 0f), InBasisY ?? new FVector(0f, 1f, 0f), InBasisZ ?? new FVector(0f, 0f, 1f));
	}

	public void SetAroundTarget(AKSC_Entity? InTargetEntity)
	{
		__SetAroundTarget_Internal(NativePtr, InTargetEntity?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIndexInfo_Internal(nint @this, int InTotalCount, int InAroundIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBasis_Internal(nint @this, in FVector InBasisX, in FVector InBasisY, in FVector InBasisZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAroundTarget_Internal(nint @this, nint InTargetEntity);

	static UKSC_Move_Around()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Move_Around");
	}

	protected UKSC_Move_Around(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
