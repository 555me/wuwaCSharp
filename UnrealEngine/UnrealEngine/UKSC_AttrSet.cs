#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_AttrSet")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class UKSC_AttrSet : UKSC_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_AttrSet";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Owner_;

	internal static int __PropertyOffset_SourceAttrs_;

	private TMap<EKSC_AttrType, int>? _SourceAttrs_;

	internal static int __PropertyOffset_Attrs_;

	private TMap<EKSC_AttrType, int>? _Attrs_;

	internal static int __PropertyOffset_MoveReduceAttrs;

	private TMap<UObject, int>? _MoveReduceAttrs;

	internal static int __PropertyOffset_CurMoveReduceObject;

	internal static int __PropertyOffset_AttrsLockLowerBound;

	private TMap<EKSC_AttrType, int>? _AttrsLockLowerBound;

	internal static int __PropertyOffset_AttrsLockUpperBound;

	private TMap<EKSC_AttrType, int>? _AttrsLockUpperBound;

	internal static int __PropertyOffset_LockedAttrValues_;

	private TMap<EKSC_AttrType, int>? _LockedAttrValues_;

	public unsafe UKSC_SkillComp? Owner_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_SkillComp>((void**)(NativePtr + __PropertyOffset_Owner_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Owner_), value);
		}
	}

	public TMap<EKSC_AttrType, int> SourceAttrs_
	{
		get
		{
			FastCheckIsValid();
			return _SourceAttrs_ ?? (_SourceAttrs_ = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_SourceAttrs_, this));
		}
		set
		{
			SourceAttrs_.CopyAssign(value);
		}
	}

	public TMap<EKSC_AttrType, int> Attrs_
	{
		get
		{
			FastCheckIsValid();
			return _Attrs_ ?? (_Attrs_ = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_Attrs_, this));
		}
		set
		{
			Attrs_.CopyAssign(value);
		}
	}

	public TMap<UObject, int> MoveReduceAttrs
	{
		get
		{
			FastCheckIsValid();
			return _MoveReduceAttrs ?? (_MoveReduceAttrs = new TMap<UObject, int>(NativePtr + __PropertyOffset_MoveReduceAttrs, this));
		}
		set
		{
			MoveReduceAttrs.CopyAssign(value);
		}
	}

	public unsafe UObject? CurMoveReduceObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_CurMoveReduceObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CurMoveReduceObject), value);
		}
	}

	public TMap<EKSC_AttrType, int> AttrsLockLowerBound
	{
		get
		{
			FastCheckIsValid();
			return _AttrsLockLowerBound ?? (_AttrsLockLowerBound = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_AttrsLockLowerBound, this));
		}
		set
		{
			AttrsLockLowerBound.CopyAssign(value);
		}
	}

	public TMap<EKSC_AttrType, int> AttrsLockUpperBound
	{
		get
		{
			FastCheckIsValid();
			return _AttrsLockUpperBound ?? (_AttrsLockUpperBound = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_AttrsLockUpperBound, this));
		}
		set
		{
			AttrsLockUpperBound.CopyAssign(value);
		}
	}

	public TMap<EKSC_AttrType, int> LockedAttrValues_
	{
		get
		{
			FastCheckIsValid();
			return _LockedAttrValues_ ?? (_LockedAttrValues_ = new TMap<EKSC_AttrType, int>(NativePtr + __PropertyOffset_LockedAttrValues_, this));
		}
		set
		{
			LockedAttrValues_.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_AttrSet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_AttrSet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnlockAttrValue(EKSC_AttrType Id)
	{
		__UnlockAttrValue_Internal(NativePtr, Id);
	}

	public void RemoveUpperBoundLocker(EKSC_AttrType Id, int HandleId)
	{
		__RemoveUpperBoundLocker_Internal(NativePtr, Id, HandleId);
	}

	public void RemoveLowerBoundLocker(EKSC_AttrType Id, int HandleId)
	{
		__RemoveLowerBoundLocker_Internal(NativePtr, Id, HandleId);
	}

	public void RemoveAttrListen(EKSC_AttrType Id, in FOnKSCAttrChange? InDelegate)
	{
		__RemoveAttrListen_Internal(NativePtr, Id, InDelegate?.NativePtr ?? 0);
	}

	public void RemoveAllAttrListen(in FOnKSCAllAttrChange? InDelegate)
	{
		__RemoveAllAttrListen_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public void LockAttrValue(EKSC_AttrType Id, int Value)
	{
		__LockAttrValue_Internal(NativePtr, Id, Value);
	}

	public bool IsAttrValueLocked(EKSC_AttrType Id)
	{
		return __IsAttrValueLocked_Internal(NativePtr, Id);
	}

	public unsafe bool GetLockedAttrValue(EKSC_AttrType Id, ref int Value)
	{
		fixed (int* ptr = &Value)
		{
			void* ptr2 = ptr;
			return __GetLockedAttrValue_Internal(NativePtr, Id, ref Value);
		}
	}

	public void ClearAllLockedAttrValues()
	{
		__ClearAllLockedAttrValues_Internal(NativePtr);
	}

	public void AssignAttrListen(EKSC_AttrType Id, in FOnKSCAttrChange? InDelegate)
	{
		__AssignAttrListen_Internal(NativePtr, Id, InDelegate?.NativePtr ?? 0);
	}

	public void AssignAllAttrListen(in FOnKSCAllAttrChange? InDelegate)
	{
		__AssignAllAttrListen_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	public int AddUpperBoundLocker(EKSC_AttrType Id, int Value)
	{
		return __AddUpperBoundLocker_Internal(NativePtr, Id, Value);
	}

	public int AddLowerBoundLocker(EKSC_AttrType Id, int Value)
	{
		return __AddLowerBoundLocker_Internal(NativePtr, Id, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlockAttrValue_Internal(nint @this, EKSC_AttrType Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveUpperBoundLocker_Internal(nint @this, EKSC_AttrType Id, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveLowerBoundLocker_Internal(nint @this, EKSC_AttrType Id, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAttrListen_Internal(nint @this, EKSC_AttrType Id, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllAttrListen_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LockAttrValue_Internal(nint @this, EKSC_AttrType Id, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAttrValueLocked_Internal(nint @this, EKSC_AttrType Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLockedAttrValue_Internal(nint @this, EKSC_AttrType Id, ref int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllLockedAttrValues_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignAttrListen_Internal(nint @this, EKSC_AttrType Id, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignAllAttrListen_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddUpperBoundLocker_Internal(nint @this, EKSC_AttrType Id, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddLowerBoundLocker_Internal(nint @this, EKSC_AttrType Id, int Value);

	static UKSC_AttrSet()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_AttrSet");
	}

	protected UKSC_AttrSet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
