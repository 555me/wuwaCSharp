using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetGuidLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetGuidLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.KismetGuidLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetGuidLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetGuidLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void Parse_StringToGuid(string GuidString, ref FGuid OutGuid, ref bool Success)
	{
		FString GuidString2 = FString.AllocTemp(GuidString);
		fixed (FGuid* ptr = &OutGuid)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &Success)
			{
				void* ptr4 = ptr3;
				__Parse_StringToGuid_Internal(in GuidString2, ref OutGuid, ref Success);
				FString.NativeDestruct(&GuidString2);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_GuidGuid(in FGuid A, in FGuid B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FGuid NewGuid();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValid_Guid(in FGuid InGuid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Invalidate_Guid(ref FGuid InGuid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_GuidGuid(in FGuid A, in FGuid B);

	public unsafe static string Conv_GuidToString(in FGuid InGuid)
	{
		return FString.ToStringAndDeleteNativePtr(__Conv_GuidToString_Internal(in InGuid));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Parse_StringToGuid_Internal(in FString GuidString, ref FGuid OutGuid, ref bool Success);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Conv_GuidToString_Internal(in FGuid InGuid);

	static UKismetGuidLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetGuidLibrary");
	}

	protected UKismetGuidLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
