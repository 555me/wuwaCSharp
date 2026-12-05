using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DamageId")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKSC_DamageId : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DamageId";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DamageId()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DamageId(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateDamageAmplify(int DamageId, float Amplify)
	{
		__UpdateDamageAmplify_Internal(NativePtr, DamageId, Amplify);
	}

	public void ClearDamageData()
	{
		__ClearDamageData_Internal(NativePtr);
	}

	public void AddDamageData(int DamageId, in FKSCDamage? Data)
	{
		__AddDamageData_Internal(NativePtr, DamageId, (Data ?? new FKSCDamage()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateDamageAmplify_Internal(nint @this, int DamageId, float Amplify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDamageData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDamageData_Internal(nint @this, int DamageId, nint Data);

	static UKSC_DamageId()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DamageId");
	}

	protected UKSC_DamageId(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
