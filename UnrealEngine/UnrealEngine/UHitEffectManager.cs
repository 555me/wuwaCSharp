using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.HitEffectManager")]
[UnrealStructLayout(160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 160)]
public class UHitEffectManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.HitEffectManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaxEffectCountPerPath;

	internal static int __PropertyOffset_MaxEffectCountPerFrame;

	internal static int __PropertyOffset_ExpiredTime;

	public unsafe int MaxEffectCountPerPath
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxEffectCountPerPath);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxEffectCountPerPath) = value;
		}
	}

	public unsafe int MaxEffectCountPerFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxEffectCountPerFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxEffectCountPerFrame) = value;
		}
	}

	public unsafe float ExpiredTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExpiredTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExpiredTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UHitEffectManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UHitEffectManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UHitEffectManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.HitEffectManager");
	}

	protected UHitEffectManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
