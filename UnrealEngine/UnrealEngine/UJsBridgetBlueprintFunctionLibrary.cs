using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.JsBridgetBlueprintFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UJsBridgetBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CSharpCallJavascript_FunctionParams
	{
		[FieldOffset(0)]
		public uint EventId;

		[FieldOffset(4)]
		public int TargetId;

		[FieldOffset(8)]
		public byte ParameterCount;

		[FieldOffset(16)]
		public ulong ParameterBufferPtr;
	}

	public new const string __ObjectPath = "/Script/Sharphereal.JsBridgetBlueprintFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __CSharpCallJavascript_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UJsBridgetBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UJsBridgetBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void CSharpCallJavascript(uint EventId, int TargetId, byte ParameterCount, ulong ParameterBufferPtr)
	{
		__CSharpCallJavascript_FunctionParams* ptr = (__CSharpCallJavascript_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CSharpCallJavascript_NativeFunctionPtr, ptr);
		ptr->EventId = EventId;
		ptr->TargetId = TargetId;
		ptr->ParameterCount = ParameterCount;
		ptr->ParameterBufferPtr = ParameterBufferPtr;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CSharpCallJavascript_NativeFunctionPtr, ptr);
	}

	static UJsBridgetBlueprintFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.JsBridgetBlueprintFunctionLibrary");
	}

	protected UJsBridgetBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
