using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight.Bullet;

[UnrealObjectPath("/Game/Aki/Core/Fight/Bullet/BulletCommonDataAsset.BulletCommonDataAsset_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BulletCommonDataAsset_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/Bullet/BulletCommonDataAsset.BulletCommonDataAsset_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TakeAim;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _TakeAim;

	internal static int __PropertyOffset_Obstacles;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _Obstacles;

	internal static int __PropertyOffset_HitPoint;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _HitPoint;

	internal static int __PropertyOffset_FastMoveTraceBullet_Type1;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Type1;

	internal static int __PropertyOffset_FastMoveTraceBullet_Type2;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Type2;

	internal static int __PropertyOffset_FastMoveTraceBullet_Type3;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Type3;

	internal static int __PropertyOffset_FastMoveTraceBullet_Type1_Special;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Type1_Special;

	internal static int __PropertyOffset_FastMoveTraceBullet_Type2_Special;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Type2_Special;

	internal static int __PropertyOffset_FastMoveTraceBullet_Only_Bullet;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _FastMoveTraceBullet_Only_Bullet;

	internal static int __PropertyOffset_OnHitMaterialDelay;

	internal static int __PropertyOffset_OnHitMaterialDuration;

	internal static int __PropertyOffset_OnHitMaterialCd;

	public TArray<TEnumAsByte<EObjectTypeQuery>> TakeAim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TakeAim ?? (_TakeAim = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_TakeAim, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(TakeAim, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> Obstacles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Obstacles ?? (_Obstacles = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_Obstacles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(Obstacles, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> HitPoint
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _HitPoint ?? (_HitPoint = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_HitPoint, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(HitPoint, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Type1
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Type1 ?? (_FastMoveTraceBullet_Type1 = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Type1, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Type1, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Type2
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Type2 ?? (_FastMoveTraceBullet_Type2 = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Type2, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Type2, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Type3
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Type3 ?? (_FastMoveTraceBullet_Type3 = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Type3, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Type3, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Type1_Special
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Type1_Special ?? (_FastMoveTraceBullet_Type1_Special = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Type1_Special, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Type1_Special, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Type2_Special
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Type2_Special ?? (_FastMoveTraceBullet_Type2_Special = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Type2_Special, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Type2_Special, value);
		}
	}

	public TArray<TEnumAsByte<EObjectTypeQuery>> FastMoveTraceBullet_Only_Bullet
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FastMoveTraceBullet_Only_Bullet ?? (_FastMoveTraceBullet_Only_Bullet = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_FastMoveTraceBullet_Only_Bullet, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(FastMoveTraceBullet_Only_Bullet, value);
		}
	}

	public unsafe float OnHitMaterialDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialDelay) = value;
		}
	}

	public unsafe float OnHitMaterialDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialDuration) = value;
		}
	}

	public unsafe float OnHitMaterialCd
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialCd);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnHitMaterialCd) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/Fight/Bullet/BulletCommonDataAsset.BulletCommonDataAsset_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BulletCommonDataAsset_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BulletCommonDataAsset_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BulletCommonDataAsset_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
