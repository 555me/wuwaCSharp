#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.KuroHitResult")]
[UnrealStructLayout(584, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 584)]
public class UKuroHitResult : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.KuroHitResult";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bBlockingHit;

	internal static int __PropertyOffset_bStartPenetrating;

	internal static int __PropertyOffset_Actors;

	private TArray<TWeakObjectPtr<AActor>>? _Actors;

	internal static int __PropertyOffset_Components;

	private TArray<TWeakObjectPtr<UPrimitiveComponent>>? _Components;

	internal static int __PropertyOffset_PhysMaterials;

	private TArray<TWeakObjectPtr<UPhysicalMaterial>>? _PhysMaterials;

	internal static int __PropertyOffset_BoneNameArray;

	private TArray<string>? _BoneNameArray;

	internal static int __PropertyOffset_ElementIndexArray;

	private TArray<byte>? _ElementIndexArray;

	internal static int __PropertyOffset_FaceIndexArray;

	private TArray<int>? _FaceIndexArray;

	internal static int __PropertyOffset_ItemArray;

	private TArray<int>? _ItemArray;

	internal static int __PropertyOffset_DistanceArray;

	private TArray<float>? _DistanceArray;

	internal static int __PropertyOffset_PenetrationDepthArray;

	private TArray<float>? _PenetrationDepthArray;

	internal static int __PropertyOffset_TimeArray;

	private TArray<float>? _TimeArray;

	internal static int __PropertyOffset_ImpactNormalX_Array;

	private TArray<float>? _ImpactNormalX_Array;

	internal static int __PropertyOffset_ImpactNormalY_Array;

	private TArray<float>? _ImpactNormalY_Array;

	internal static int __PropertyOffset_ImpactNormalZ_Array;

	private TArray<float>? _ImpactNormalZ_Array;

	internal static int __PropertyOffset_ImpactPointX_Array;

	private TArray<float>? _ImpactPointX_Array;

	internal static int __PropertyOffset_ImpactPointY_Array;

	private TArray<float>? _ImpactPointY_Array;

	internal static int __PropertyOffset_ImpactPointZ_Array;

	private TArray<float>? _ImpactPointZ_Array;

	internal static int __PropertyOffset_LocationX_Array;

	private TArray<float>? _LocationX_Array;

	internal static int __PropertyOffset_LocationY_Array;

	private TArray<float>? _LocationY_Array;

	internal static int __PropertyOffset_LocationZ_Array;

	private TArray<float>? _LocationZ_Array;

	internal static int __PropertyOffset_NormalX_Array;

	private TArray<float>? _NormalX_Array;

	internal static int __PropertyOffset_NormalY_Array;

	private TArray<float>? _NormalY_Array;

	internal static int __PropertyOffset_NormalZ_Array;

	private TArray<float>? _NormalZ_Array;

	public unsafe bool bBlockingHit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBlockingHit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBlockingHit) = value;
		}
	}

	public unsafe bool bStartPenetrating
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStartPenetrating);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStartPenetrating) = value;
		}
	}

	public TArray<TWeakObjectPtr<AActor>> Actors
	{
		get
		{
			FastCheckIsValid();
			return _Actors ?? (_Actors = new TArray<TWeakObjectPtr<AActor>>(NativePtr + __PropertyOffset_Actors, this));
		}
		set
		{
			Actors.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UPrimitiveComponent>> Components
	{
		get
		{
			FastCheckIsValid();
			return _Components ?? (_Components = new TArray<TWeakObjectPtr<UPrimitiveComponent>>(NativePtr + __PropertyOffset_Components, this));
		}
		set
		{
			Components.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UPhysicalMaterial>> PhysMaterials
	{
		get
		{
			FastCheckIsValid();
			return _PhysMaterials ?? (_PhysMaterials = new TArray<TWeakObjectPtr<UPhysicalMaterial>>(NativePtr + __PropertyOffset_PhysMaterials, this));
		}
		set
		{
			PhysMaterials.CopyAssign(value);
		}
	}

	public TArray<string> BoneNameArray
	{
		get
		{
			FastCheckIsValid();
			return _BoneNameArray ?? (_BoneNameArray = new TArray<string>(NativePtr + __PropertyOffset_BoneNameArray, this));
		}
		set
		{
			BoneNameArray.CopyAssign(value);
		}
	}

	public TArray<byte> ElementIndexArray
	{
		get
		{
			FastCheckIsValid();
			return _ElementIndexArray ?? (_ElementIndexArray = new TArray<byte>(NativePtr + __PropertyOffset_ElementIndexArray, this));
		}
		set
		{
			ElementIndexArray.CopyAssign(value);
		}
	}

	public TArray<int> FaceIndexArray
	{
		get
		{
			FastCheckIsValid();
			return _FaceIndexArray ?? (_FaceIndexArray = new TArray<int>(NativePtr + __PropertyOffset_FaceIndexArray, this));
		}
		set
		{
			FaceIndexArray.CopyAssign(value);
		}
	}

	public TArray<int> ItemArray
	{
		get
		{
			FastCheckIsValid();
			return _ItemArray ?? (_ItemArray = new TArray<int>(NativePtr + __PropertyOffset_ItemArray, this));
		}
		set
		{
			ItemArray.CopyAssign(value);
		}
	}

	public TArray<float> DistanceArray
	{
		get
		{
			FastCheckIsValid();
			return _DistanceArray ?? (_DistanceArray = new TArray<float>(NativePtr + __PropertyOffset_DistanceArray, this));
		}
		set
		{
			DistanceArray.CopyAssign(value);
		}
	}

	public TArray<float> PenetrationDepthArray
	{
		get
		{
			FastCheckIsValid();
			return _PenetrationDepthArray ?? (_PenetrationDepthArray = new TArray<float>(NativePtr + __PropertyOffset_PenetrationDepthArray, this));
		}
		set
		{
			PenetrationDepthArray.CopyAssign(value);
		}
	}

	public TArray<float> TimeArray
	{
		get
		{
			FastCheckIsValid();
			return _TimeArray ?? (_TimeArray = new TArray<float>(NativePtr + __PropertyOffset_TimeArray, this));
		}
		set
		{
			TimeArray.CopyAssign(value);
		}
	}

	public TArray<float> ImpactNormalX_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactNormalX_Array ?? (_ImpactNormalX_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactNormalX_Array, this));
		}
		set
		{
			ImpactNormalX_Array.CopyAssign(value);
		}
	}

	public TArray<float> ImpactNormalY_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactNormalY_Array ?? (_ImpactNormalY_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactNormalY_Array, this));
		}
		set
		{
			ImpactNormalY_Array.CopyAssign(value);
		}
	}

	public TArray<float> ImpactNormalZ_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactNormalZ_Array ?? (_ImpactNormalZ_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactNormalZ_Array, this));
		}
		set
		{
			ImpactNormalZ_Array.CopyAssign(value);
		}
	}

	public TArray<float> ImpactPointX_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactPointX_Array ?? (_ImpactPointX_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactPointX_Array, this));
		}
		set
		{
			ImpactPointX_Array.CopyAssign(value);
		}
	}

	public TArray<float> ImpactPointY_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactPointY_Array ?? (_ImpactPointY_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactPointY_Array, this));
		}
		set
		{
			ImpactPointY_Array.CopyAssign(value);
		}
	}

	public TArray<float> ImpactPointZ_Array
	{
		get
		{
			FastCheckIsValid();
			return _ImpactPointZ_Array ?? (_ImpactPointZ_Array = new TArray<float>(NativePtr + __PropertyOffset_ImpactPointZ_Array, this));
		}
		set
		{
			ImpactPointZ_Array.CopyAssign(value);
		}
	}

	public TArray<float> LocationX_Array
	{
		get
		{
			FastCheckIsValid();
			return _LocationX_Array ?? (_LocationX_Array = new TArray<float>(NativePtr + __PropertyOffset_LocationX_Array, this));
		}
		set
		{
			LocationX_Array.CopyAssign(value);
		}
	}

	public TArray<float> LocationY_Array
	{
		get
		{
			FastCheckIsValid();
			return _LocationY_Array ?? (_LocationY_Array = new TArray<float>(NativePtr + __PropertyOffset_LocationY_Array, this));
		}
		set
		{
			LocationY_Array.CopyAssign(value);
		}
	}

	public TArray<float> LocationZ_Array
	{
		get
		{
			FastCheckIsValid();
			return _LocationZ_Array ?? (_LocationZ_Array = new TArray<float>(NativePtr + __PropertyOffset_LocationZ_Array, this));
		}
		set
		{
			LocationZ_Array.CopyAssign(value);
		}
	}

	public TArray<float> NormalX_Array
	{
		get
		{
			FastCheckIsValid();
			return _NormalX_Array ?? (_NormalX_Array = new TArray<float>(NativePtr + __PropertyOffset_NormalX_Array, this));
		}
		set
		{
			NormalX_Array.CopyAssign(value);
		}
	}

	public TArray<float> NormalY_Array
	{
		get
		{
			FastCheckIsValid();
			return _NormalY_Array ?? (_NormalY_Array = new TArray<float>(NativePtr + __PropertyOffset_NormalY_Array, this));
		}
		set
		{
			NormalY_Array.CopyAssign(value);
		}
	}

	public TArray<float> NormalZ_Array
	{
		get
		{
			FastCheckIsValid();
			return _NormalZ_Array ?? (_NormalZ_Array = new TArray<float>(NativePtr + __PropertyOffset_NormalZ_Array, this));
		}
		set
		{
			NormalZ_Array.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroHitResult()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroHitResult(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int GetHitCount()
	{
		return __GetHitCount_Internal(NativePtr);
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHitCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	static UKuroHitResult()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.KuroHitResult");
	}

	protected UKuroHitResult(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
