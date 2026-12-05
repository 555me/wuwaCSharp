using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroControlTodTime")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class AKuroControlTodTime : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __DoUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroControlTodTime";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroControlTodTime()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroControlTodTime(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void DoUpdate(float DeltaTime)
	{
		__DoUpdate_Internal(NativePtr, DeltaTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DoUpdate_Internal(nint @this, float DeltaTime);

	static AKuroControlTodTime()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroControlTodTime");
	}

	protected AKuroControlTodTime(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
