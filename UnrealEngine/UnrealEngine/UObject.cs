using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.Object")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UObject : UnrealUObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ExecuteUbergraph_FunctionParams
	{
		[FieldOffset(0)]
		public int EntryPoint;
	}

	public const string __ObjectPath = "/Script/CoreUObject.Object";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual void ExecuteUbergraph(int EntryPoint)
	{
		__ExecuteUbergraph_Internal(NativePtr, EntryPoint);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecuteUbergraph_Internal(nint @this, int EntryPoint);

	static UObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CoreUObject.Object");
	}

	protected UObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
