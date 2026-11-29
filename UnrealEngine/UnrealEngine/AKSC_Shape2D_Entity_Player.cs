using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Player")]
[UnrealStructLayout(1656, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1656)]
public class AKSC_Shape2D_Entity_Player : AKSC_Shape2D_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Player";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_IsPlayerAlive;

	public unsafe bool IsPlayerAlive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsPlayerAlive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsPlayerAlive) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Shape2D_Entity_Player()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Shape2D_Entity_Player(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UseSkill(int SkillIndex)
	{
		__UseSkill_Internal(NativePtr, SkillIndex);
	}

	public void SetIsEnable(bool InIsEnable)
	{
		__SetIsEnable_Internal(NativePtr, InIsEnable);
	}

	public unsafe void SetEntityTransformDebug(in FTransform Transform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		__SetEntityTransformDebug_Internal(NativePtr, in reference);
	}

	public void OnLifeChange(EKSC_AttrType AttrType, int Value)
	{
		__OnLifeChange_Internal(NativePtr, AttrType, Value);
	}

	public bool GetIsEnable()
	{
		return __GetIsEnable_Internal(NativePtr);
	}

	public void AssignPlayerStateChange(in FOnPlayerStateChange? InDelegate)
	{
		__AssignPlayerStateChange_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UseSkill_Internal(nint @this, int SkillIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsEnable_Internal(nint @this, bool InIsEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEntityTransformDebug_Internal(nint @this, in FTransform Transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLifeChange_Internal(nint @this, EKSC_AttrType AttrType, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignPlayerStateChange_Internal(nint @this, nint InDelegate);

	static AKSC_Shape2D_Entity_Player()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Player");
	}

	protected AKSC_Shape2D_Entity_Player(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
