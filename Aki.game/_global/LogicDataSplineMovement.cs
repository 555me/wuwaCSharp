using System;
using AkiClient.Game.Aki.Data.PathLine.PathLine_Bullet;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSplineMovement.LogicDataSplineMovement_C")]
public class LogicDataSplineMovement : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSplineMovement.LogicDataSplineMovement_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Duration;

	private static int __PropertyOffset_EffectOnReach;

	private TSoftObjectPtr<UEffectModelBase>? _EffectOnReach;

	private static int __PropertyOffset_IsDestroyReach;

	private static int __PropertyOffset_IsForwardTangent;

	private static int __PropertyOffset_IsSummonOnReach;

	private static int __PropertyOffset_Rotate;

	private static int __PropertyOffset_Length;

	private static int __PropertyOffset_Height;

	private static int __PropertyOffset_MaxSpeed;

	private static int __PropertyOffset_MinSpeed;

	private static int __PropertyOffset_SelfHeight;

	private static int __PropertyOffset_SelfLength;

	private static int __PropertyOffset_SelfRotate;

	private static int __PropertyOffset_SplineTrace;

	private TSoftClassPtr<BP_BasePathLineBullet_C>? _SplineTrace;

	private static int __PropertyOffset_UseTargetLocation;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> EffectOnReach
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectOnReach ?? (_EffectOnReach = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOnReach, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_EffectOnReach, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsDestroyReach
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDestroyReach);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDestroyReach) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsForwardTangent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForwardTangent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForwardTangent) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsSummonOnReach
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSummonOnReach);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSummonOnReach) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Rotate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Rotate) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Length
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Length);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Length) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Height
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Height);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Height) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SelfHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SelfLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfLength) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SelfRotate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfRotate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SelfRotate) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftClassPtr<BP_BasePathLineBullet_C> SplineTrace
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SplineTrace ?? (_SplineTrace = new TSoftClassPtr<BP_BasePathLineBullet_C>(((UnrealObject)this).NativePtr + __PropertyOffset_SplineTrace, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_SplineTrace, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseTargetLocation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTargetLocation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseTargetLocation) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSplineMovement.LogicDataSplineMovement_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataSplineMovement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataSplineMovement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataSplineMovement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
