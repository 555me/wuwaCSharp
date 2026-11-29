using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroRecordEffect")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class AKuroRecordEffect : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroRecordEffect";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroRecordEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroRecordEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void Play()
	{
		__Play_Internal(NativePtr);
	}

	public virtual void OnStop()
	{
		__OnStop_Internal(NativePtr);
	}

	public virtual void OnPlay()
	{
		__OnPlay_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPlay_Internal(nint @this);

	static AKuroRecordEffect()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroRecordEffect");
	}

	protected AKuroRecordEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
