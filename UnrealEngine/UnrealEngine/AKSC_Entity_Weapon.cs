using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Entity_Weapon")]
[UnrealStructLayout(1576, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1576)]
public class AKSC_Entity_Weapon : AKSC_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Entity_Weapon";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Entity_Weapon()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Entity_Weapon(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSummonerEntity(AKSC_Entity? Entity)
	{
		__SetSummonerEntity_Internal(NativePtr, Entity?.NativePtr ?? IntPtr.Zero);
	}

	public void OnSummonerAttrChange(EKSC_AttrType AttrType, int OldValue, int NewValue)
	{
		__OnSummonerAttrChange_Internal(NativePtr, AttrType, OldValue, NewValue);
	}

	public void AddInheritSourceItem(EKSC_AttrType SelfAttrType, EKSC_AttrType SummonerAttrType)
	{
		__AddInheritSourceItem_Internal(NativePtr, SelfAttrType, SummonerAttrType);
	}

	public void AddInheritScaleItem(EKSC_AttrType AttrType, float Radio)
	{
		__AddInheritScaleItem_Internal(NativePtr, AttrType, Radio);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSummonerEntity_Internal(nint @this, nint Entity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnSummonerAttrChange_Internal(nint @this, EKSC_AttrType AttrType, int OldValue, int NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInheritSourceItem_Internal(nint @this, EKSC_AttrType SelfAttrType, EKSC_AttrType SummonerAttrType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInheritScaleItem_Internal(nint @this, EKSC_AttrType AttrType, float Radio);

	static AKSC_Entity_Weapon()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Entity_Weapon");
	}

	protected AKSC_Entity_Weapon(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
