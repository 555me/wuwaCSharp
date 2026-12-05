using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectSystemActor")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public class AEffectSystemActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectSystemActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AEffectSystemActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AEffectSystemActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void StopEffect(in FName Reason, bool Immediately = false, bool DestroyActor = false)
	{
		fixed (FName* ptr = &Reason)
		{
			void* ptr2 = ptr;
			__StopEffect_Internal(NativePtr, in Reason, Immediately, DestroyActor);
		}
	}

	public void SetOwnerEntityId(int EntityId)
	{
		__SetOwnerEntityId_Internal(NativePtr, EntityId);
	}

	public float GetTimeScale()
	{
		return __GetTimeScale_Internal(NativePtr);
	}

	public int GetOwnerEntityId()
	{
		return __GetOwnerEntityId_Internal(NativePtr);
	}

	public int GetHandle()
	{
		return __GetHandle_Internal(NativePtr);
	}

	public int GetEffectType()
	{
		return __GetEffectType_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopEffect_Internal(nint @this, in FName Reason, bool Immediately, bool DestroyActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOwnerEntityId_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOwnerEntityId_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHandle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEffectType_Internal(nint @this);

	static AEffectSystemActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectSystemActor");
	}

	protected AEffectSystemActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
