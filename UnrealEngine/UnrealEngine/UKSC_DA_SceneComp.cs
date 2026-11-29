using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_SceneComp")]
[UnrealStructLayout(224, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class UKSC_DA_SceneComp : UKSC_DA_CompBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_SceneComp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NeighborDist;

	internal static int __PropertyOffset_MaxNeighborsNum;

	internal static int __PropertyOffset_ColliderRadius;

	internal static int __PropertyOffset_Mass;

	internal static int __PropertyOffset_bEnableCapsuleComponent;

	internal static int __PropertyOffset_bIgnoreUpdateOverlap;

	internal static int __PropertyOffset_OverrideNeighborCenter;

	internal static int __PropertyOffset_CheckWorldObstacles;

	public unsafe float NeighborDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NeighborDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NeighborDist) = value;
		}
	}

	public unsafe int MaxNeighborsNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxNeighborsNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxNeighborsNum) = value;
		}
	}

	public unsafe float ColliderRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ColliderRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ColliderRadius) = value;
		}
	}

	public unsafe float Mass
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Mass);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Mass) = value;
		}
	}

	public unsafe bool bEnableCapsuleComponent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCapsuleComponent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCapsuleComponent) = value;
		}
	}

	public unsafe bool bIgnoreUpdateOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreUpdateOverlap) = value;
		}
	}

	public unsafe bool OverrideNeighborCenter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_OverrideNeighborCenter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_OverrideNeighborCenter) = value;
		}
	}

	public unsafe bool CheckWorldObstacles
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CheckWorldObstacles);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CheckWorldObstacles) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_SceneComp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_SceneComp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_SceneComp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_SceneComp");
	}

	protected UKSC_DA_SceneComp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
