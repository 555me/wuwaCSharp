using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.BaseGameplayAbility")]
[UnrealStructLayout(968, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 968)]
public class UBaseGameplayAbility : UGameplayAbility, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.BaseGameplayAbility";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StartOnGiven;

	public unsafe bool StartOnGiven
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_StartOnGiven);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_StartOnGiven) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBaseGameplayAbility()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBaseGameplayAbility(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void PreAvatarSet()
	{
		__PreAvatarSet_Internal(NativePtr);
	}

	public float GetCallerMagnitudeByTag(in FGameplayTag Tag)
	{
		return __GetCallerMagnitudeByTag_Internal(NativePtr, in Tag);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreAvatarSet_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCallerMagnitudeByTag_Internal(nint @this, in FGameplayTag Tag);

	static UBaseGameplayAbility()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.BaseGameplayAbility");
	}

	protected UBaseGameplayAbility(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
