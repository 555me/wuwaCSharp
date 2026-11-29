#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Entity")]
[UnrealStructLayout(1272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1272)]
public class AKSC_Entity : AKSC_BaseActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Entity";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Move_;

	internal static int __PropertyOffset_SkillComp_;

	internal static int __PropertyOffset_DaEntity_;

	internal static int __PropertyOffset_SocketOffsets;

	private TMap<FName, FVector>? _SocketOffsets;

	internal static int __PropertyOffset_EntityId_;

	internal static int __PropertyOffset_IsKscEnable;

	internal static int __PropertyOffset_RenderActor_;

	public unsafe UKSC_Move? Move_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_Move>((void**)(NativePtr + __PropertyOffset_Move_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Move_), value);
		}
	}

	public unsafe UKSC_SkillComp? SkillComp_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_SkillComp>((void**)(NativePtr + __PropertyOffset_SkillComp_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkillComp_), value);
		}
	}

	public unsafe UKSC_DA_Entity? DaEntity_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Entity>((void**)(NativePtr + __PropertyOffset_DaEntity_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DaEntity_), value);
		}
	}

	public TMap<FName, FVector> SocketOffsets
	{
		get
		{
			FastCheckIsValid();
			return _SocketOffsets ?? (_SocketOffsets = new TMap<FName, FVector>(NativePtr + __PropertyOffset_SocketOffsets, this));
		}
		set
		{
			SocketOffsets.CopyAssign(value);
		}
	}

	public unsafe int EntityId_
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityId_);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityId_) = value;
		}
	}

	public unsafe bool IsKscEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsKscEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsKscEnable) = value;
		}
	}

	public unsafe AActor? RenderActor_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_RenderActor_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderActor_), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Entity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Entity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateBuffWithStackNumSelf(UKSC_DA_Buff? DaBuff, int StackNum)
	{
		__UpdateBuffWithStackNumSelf_Internal(NativePtr, DaBuff?.NativePtr ?? IntPtr.Zero, StackNum);
	}

	public void TryActiveSKill(int SkillIndex)
	{
		__TryActiveSKill_Internal(NativePtr, SkillIndex);
	}

	public unsafe void SetTransformByWorld(in FTransformDouble D_Transform)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = D_Transform;
		__SetTransformByWorld_Internal(NativePtr, in reference);
	}

	public void SetRenderActor(AActor? RenderActor)
	{
		__SetRenderActor_Internal(NativePtr, RenderActor?.NativePtr ?? IntPtr.Zero);
	}

	public void SetLocationByWorld(in FVectorDouble D_Location)
	{
		__SetLocationByWorld_Internal(NativePtr, in D_Location);
	}

	public void SetIgnoreFactions(in TArray<EKSC_Faction>? Factions)
	{
		__SetIgnoreFactions_Internal(NativePtr, (Factions ?? new TArray<EKSC_Faction>()).NativePtr);
	}

	public void SetFaction(EKSC_Faction Faction)
	{
		__SetFaction_Internal(NativePtr, Faction);
	}

	public bool SetEntityActive(bool InActive)
	{
		return __SetEntityActive_Internal(NativePtr, InActive);
	}

	public void SetAttr(EKSC_AttrType Type, int Value)
	{
		__SetAttr_Internal(NativePtr, Type, Value);
	}

	public void RemoveDaBuffImmediately(UKSC_DA_Buff? DaBuff)
	{
		__RemoveDaBuffImmediately_Internal(NativePtr, DaBuff?.NativePtr ?? IntPtr.Zero);
	}

	public void RemoveBuffSelf(UKSC_DA_Buff? DaBuff)
	{
		__RemoveBuffSelf_Internal(NativePtr, DaBuff?.NativePtr ?? IntPtr.Zero);
	}

	public float GetTimeScale()
	{
		return __GetTimeScale_Internal(NativePtr);
	}

	public UKSC_SkillComp? GetSkillComp()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_SkillComp>(__GetSkillComp_Internal(NativePtr));
	}

	public AActor? GetRenderActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetRenderActor_Internal(NativePtr));
	}

	public UKSC_Move? GetMoveComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_Move>(__GetMoveComponent_Internal(NativePtr));
	}

	public void Dead(int KillBy)
	{
		__Dead_Internal(NativePtr, KillBy);
	}

	public void ApplyBuffSelf(UKSC_DA_Buff? DaBuff)
	{
		__ApplyBuffSelf_Internal(NativePtr, DaBuff?.NativePtr ?? IntPtr.Zero);
	}

	public void ApplyBuffByOther(UKSC_DA_Buff? DaBuff, int EntityId)
	{
		__ApplyBuffByOther_Internal(NativePtr, DaBuff?.NativePtr ?? IntPtr.Zero, EntityId);
	}

	public void AddAttr(EKSC_AttrType Type, int Delta)
	{
		__AddAttr_Internal(NativePtr, Type, Delta);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBuffWithStackNumSelf_Internal(nint @this, nint DaBuff, int StackNum);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TryActiveSKill_Internal(nint @this, int SkillIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransformByWorld_Internal(nint @this, in FTransformDouble D_Transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderActor_Internal(nint @this, nint RenderActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLocationByWorld_Internal(nint @this, in FVectorDouble D_Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreFactions_Internal(nint @this, nint Factions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFaction_Internal(nint @this, EKSC_Faction Faction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetEntityActive_Internal(nint @this, bool InActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAttr_Internal(nint @this, EKSC_AttrType Type, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveDaBuffImmediately_Internal(nint @this, nint DaBuff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveBuffSelf_Internal(nint @this, nint DaBuff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimeScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkillComp_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRenderActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMoveComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Dead_Internal(nint @this, int KillBy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyBuffSelf_Internal(nint @this, nint DaBuff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyBuffByOther_Internal(nint @this, nint DaBuff, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAttr_Internal(nint @this, EKSC_AttrType Type, int Delta);

	static AKSC_Entity()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Entity");
	}

	protected AKSC_Entity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
