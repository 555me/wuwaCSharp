using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimMathLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAnimMathLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimMathLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimMathLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimMathLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static FQuat Slerp(in FQuat From, in FQuat To, float Slerp)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = From;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = To;
		return __Slerp_Internal(in reference, in reference2, Slerp);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Quat_FindBetween(in FVector V1, in FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator LookRotation_UpFirst(in FVector Forward, in FVector Up);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator LookRotation_ForwardFirst(in FVector Forward, in FVector Up);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat LookQuat_UpFirst(in FVector Forward, in FVector Up);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat LookQuat_ForwardFirst(in FVector Forward, in FVector Up);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat FindBetween(in FVector V1, in FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Slerp_Internal(in FQuat From, in FQuat To, float Slerp);

	static UKuroAnimMathLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimMathLibrary");
	}

	protected UKuroAnimMathLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
