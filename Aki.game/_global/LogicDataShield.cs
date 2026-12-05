using System;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShield.LogicDataShield_C")]
public class LogicDataShield : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShield.LogicDataShield_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefenseCanDodgeBullet;

	private static int __PropertyOffset_DefenseCaughtTrigger;

	private static int __PropertyOffset_DefenseBulletIdList;

	private TArray<string>? _DefenseBulletIdList;

	private static int __PropertyOffset_NotDefenseBulletIdList;

	private TArray<string>? _NotDefenseBulletIdList;

	private static int __PropertyOffset_SelfCampType;

	private static int __PropertyOffset_FriendCampType;

	private static int __PropertyOffset_EnemyCampType;

	private static int __PropertyOffset_DefenseAngle;

	private static int __PropertyOffset_AddBuffToSelf;

	private TArray<long>? _AddBuffToSelf;

	private static int __PropertyOffset_AddBuffToEnemy;

	private TArray<long>? _AddBuffToEnemy;

	private static int __PropertyOffset_DecreaseBulletHitCount;

	private static int __PropertyOffset_SelfCalcTypeArray;

	private TArray<int>? _SelfCalcTypeArray;

	private static int __PropertyOffset_FriendCalcTypeArray;

	private TArray<int>? _FriendCalcTypeArray;

	private static int __PropertyOffset_EnemyCalcTypeArray;

	private TArray<int>? _EnemyCalcTypeArray;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DefenseCanDodgeBullet
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseCanDodgeBullet);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseCanDodgeBullet) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DefenseCaughtTrigger
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseCaughtTrigger);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseCaughtTrigger) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> DefenseBulletIdList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DefenseBulletIdList ?? (_DefenseBulletIdList = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseBulletIdList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(DefenseBulletIdList, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> NotDefenseBulletIdList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NotDefenseBulletIdList ?? (_NotDefenseBulletIdList = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_NotDefenseBulletIdList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(NotDefenseBulletIdList, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECampType SelfCampType
	{
		get
		{
			return *(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfCampType);
		}
		set
		{
			*(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfCampType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECampType FriendCampType
	{
		get
		{
			return *(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_FriendCampType);
		}
		set
		{
			*(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_FriendCampType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECampType EnemyCampType
	{
		get
		{
			return *(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnemyCampType);
		}
		set
		{
			*(ECampType*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnemyCampType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int DefenseAngle
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseAngle);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefenseAngle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<long> AddBuffToSelf
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddBuffToSelf ?? (_AddBuffToSelf = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffToSelf, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(AddBuffToSelf, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<long> AddBuffToEnemy
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddBuffToEnemy ?? (_AddBuffToEnemy = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffToEnemy, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(AddBuffToEnemy, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int DecreaseBulletHitCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecreaseBulletHitCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DecreaseBulletHitCount) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> SelfCalcTypeArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SelfCalcTypeArray ?? (_SelfCalcTypeArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SelfCalcTypeArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SelfCalcTypeArray, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> FriendCalcTypeArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FriendCalcTypeArray ?? (_FriendCalcTypeArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_FriendCalcTypeArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(FriendCalcTypeArray, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<int> EnemyCalcTypeArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EnemyCalcTypeArray ?? (_EnemyCalcTypeArray = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_EnemyCalcTypeArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(EnemyCalcTypeArray, value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShield.LogicDataShield_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataShield()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataShield(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataShield(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
